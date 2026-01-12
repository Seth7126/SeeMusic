using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001AF RID: 431
	public class AdditionalLightsShadowCasterPass : ScriptableRenderPass
	{
		// Token: 0x06001BA7 RID: 7079 RVA: 0x00078868 File Offset: 0x00076A68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 743221, RefRangeEnd = 743222, XrefRangeStart = 743083, XrefRangeEnd = 743221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AdditionalLightsShadowCasterPass(RenderPassEvent evt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x000788C8 File Offset: 0x00076AC8
		[CallerCount(0)]
		public unsafe int GetPunctualLightShadowSlicesCount([In] ref LightType lightType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lightType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_GetPunctualLightShadowSlicesCount_Private_Int32_byref_LightType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x0007892C File Offset: 0x00076B2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743222, XrefRangeEnd = 743224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float CalcGuardAngle(float frustumAngleInDegrees, float guardBandSizeInTexels, float sliceResolutionInTexels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frustumAngleInDegrees;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref guardBandSizeInTexels;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sliceResolutionInTexels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_CalcGuardAngle_Internal_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x000789A8 File Offset: 0x00076BA8
		[CallerCount(0)]
		public unsafe int MinimalPunctualLightShadowResolution(bool softShadow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref softShadow;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_MinimalPunctualLightShadowResolution_Private_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x00078A0C File Offset: 0x00076C0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 743230, RefRangeEnd = 743232, XrefRangeStart = 743224, XrefRangeEnd = 743230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetPointLightShadowFrustumFovBiasInDegrees(int shadowSliceResolution, bool shadowFiltering)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref shadowSliceResolution;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowFiltering;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_GetPointLightShadowFrustumFovBiasInDegrees_Internal_Static_Single_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x00078A74 File Offset: 0x00076C74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 743232, RefRangeEnd = 743233, XrefRangeStart = 743232, XrefRangeEnd = 743232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertionSort(Il2CppStructArray<AdditionalLightsShadowCasterPass.ShadowResolutionRequest> array, int startIndex, int lastIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_InsertionSort_Internal_Void_Il2CppStructArray_1_ShadowResolutionRequest_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x00078AF4 File Offset: 0x00076CF4
		[CallerCount(0)]
		public unsafe int EstimateScaleFactorNeededToFitAllShadowsInAtlas([In] ref Il2CppStructArray<AdditionalLightsShadowCasterPass.ShadowResolutionRequest> shadowResolutionRequests, int endIndex, int atlasWidth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(shadowResolutionRequests);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasWidth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_EstimateScaleFactorNeededToFitAllShadowsInAtlas_Private_Int32_byref_Il2CppStructArray_1_ShadowResolutionRequest_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x00078B84 File Offset: 0x00076D84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 743256, RefRangeEnd = 743257, XrefRangeStart = 743233, XrefRangeEnd = 743256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AtlasLayout(int atlasSize, int totalShadowSlicesCount, int estimatedScaleFactor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref atlasSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalShadowSlicesCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref estimatedScaleFactor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_AtlasLayout_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x00078C00 File Offset: 0x00076E00
		[CallerCount(0)]
		public unsafe ulong ResolutionLog2ForHash(int resolution)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resolution;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_ResolutionLog2ForHash_Private_UInt64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x00078C64 File Offset: 0x00076E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743257, XrefRangeEnd = 743278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong ComputeShadowRequestHash(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_ComputeShadowRequestHash_Private_UInt64_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x00078CCC File Offset: 0x00076ECC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743278, XrefRangeEnd = 743439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Setup(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_Setup_Public_Boolean_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x00078D34 File Offset: 0x00076F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743439, XrefRangeEnd = 743449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetupForEmptyRendering(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_SetupForEmptyRendering_Private_Boolean_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x00078D9C File Offset: 0x00076F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743449, XrefRangeEnd = 743453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraTextureDescriptor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x00078E14 File Offset: 0x00077014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743453, XrefRangeEnd = 743454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x00078E8C File Offset: 0x0007708C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743454, XrefRangeEnd = 743460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x00078EF0 File Offset: 0x000770F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 743460, RefRangeEnd = 743463, XrefRangeStart = 743460, XrefRangeEnd = 743460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetShadowLightIndexFromLightIndex(int visibleLightIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref visibleLightIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_GetShadowLightIndexFromLightIndex_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x00078F54 File Offset: 0x00077154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743463, XrefRangeEnd = 743466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_Clear_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x00078F98 File Offset: 0x00077198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743466, XrefRangeEnd = 743505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEmptyAdditionalShadowmapAtlas(ref ScriptableRenderContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &context;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_SetEmptyAdditionalShadowmapAtlas_Private_Void_byref_ScriptableRenderContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x00078FF0 File Offset: 0x000771F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 743567, RefRangeEnd = 743568, XrefRangeStart = 743505, XrefRangeEnd = 743567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderAdditionalShadowmapAtlas(ref ScriptableRenderContext context, ref CullingResults cullResults, ref LightData lightData, ref ShadowData shadowData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cullResults;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(shadowData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_RenderAdditionalShadowmapAtlas_Private_Void_byref_ScriptableRenderContext_byref_CullingResults_byref_LightData_byref_ShadowData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x0007908C File Offset: 0x0007728C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 743610, RefRangeEnd = 743611, XrefRangeStart = 743568, XrefRangeEnd = 743610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupAdditionalLightsShadowReceiverConstants(CommandBuffer cmd, bool softShadows)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref softShadows;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_SetupAdditionalLightsShadowReceiverConstants_Private_Void_CommandBuffer_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x000790F8 File Offset: 0x000772F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 743620, RefRangeEnd = 743624, XrefRangeStart = 743611, XrefRangeEnd = 743620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValidShadowCastingLight(ref LightData lightData, int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_IsValidShadowCastingLight_Private_Boolean_byref_LightData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x00079174 File Offset: 0x00077374
		// Note: this type is marked as 'beforefieldinit'.
		static AdditionalLightsShadowCasterPass()
		{
			Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "AdditionalLightsShadowCasterPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr);
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalShadowsBufferId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalShadowsBufferId");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalShadowsIndicesId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalShadowsIndicesId");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_c_DefaultShadowParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "c_DefaultShadowParams");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsWorldToShadow_SSBO = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalLightsWorldToShadow_SSBO");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalShadowParams_SSBO = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalShadowParams_SSBO");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_UseStructuredBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_UseStructuredBuffer");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_k_ShadowmapBufferBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "k_ShadowmapBufferBits");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsShadowmap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalLightsShadowmap");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsShadowmapTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalLightsShadowmapTexture");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_MaxShadowDistanceSq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_MaxShadowDistanceSq");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_CascadeBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_CascadeBorder");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsShadowSlices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalLightsShadowSlices");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_VisibleLightIndexToAdditionalLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_VisibleLightIndexToAdditionalLightIndex");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightIndexToVisibleLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalLightIndexToVisibleLightIndex");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ShadowSliceToAdditionalLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_ShadowSliceToAdditionalLightIndex");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_GlobalShadowSliceIndexToPerLightShadowSliceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_GlobalShadowSliceIndexToPerLightShadowSliceIndex");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightIndexToShadowParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalLightIndexToShadowParams");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ShadowResolutionRequests = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_ShadowResolutionRequests");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_VisibleLightIndexToCameraSquareDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_VisibleLightIndexToCameraSquareDistance");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_SortedShadowResolutionRequests = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_SortedShadowResolutionRequests");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_UnusedAtlasSquareAreas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_UnusedAtlasSquareAreas");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_CreateEmptyShadowmap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_CreateEmptyShadowmap");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ProfilingSetupSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_ProfilingSetupSampler");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_LightTypeIdentifierInShadowParams_Spot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "LightTypeIdentifierInShadowParams_Spot");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_LightTypeIdentifierInShadowParams_Point = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "LightTypeIdentifierInShadowParams_Point");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_kMinimumPunctualLightHardShadowResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "kMinimumPunctualLightHardShadowResolution");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_kMinimumPunctualLightSoftShadowResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "kMinimumPunctualLightSoftShadowResolution");
			AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ShadowRequestsHashes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "m_ShadowRequestsHashes");
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665717);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_GetPunctualLightShadowSlicesCount_Private_Int32_byref_LightType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665718);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_CalcGuardAngle_Internal_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665719);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_MinimalPunctualLightShadowResolution_Private_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665720);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_GetPointLightShadowFrustumFovBiasInDegrees_Internal_Static_Single_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665721);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_InsertionSort_Internal_Void_Il2CppStructArray_1_ShadowResolutionRequest_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665722);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_EstimateScaleFactorNeededToFitAllShadowsInAtlas_Private_Int32_byref_Il2CppStructArray_1_ShadowResolutionRequest_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665723);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_AtlasLayout_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665724);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_ResolutionLog2ForHash_Private_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665725);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_ComputeShadowRequestHash_Private_UInt64_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665726);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_Setup_Public_Boolean_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665727);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_SetupForEmptyRendering_Private_Boolean_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665728);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665729);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665730);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665731);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_GetShadowLightIndexFromLightIndex_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665732);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_Clear_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665733);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_SetEmptyAdditionalShadowmapAtlas_Private_Void_byref_ScriptableRenderContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665734);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_RenderAdditionalShadowmapAtlas_Private_Void_byref_ScriptableRenderContext_byref_CullingResults_byref_LightData_byref_ShadowData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665735);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_SetupAdditionalLightsShadowReceiverConstants_Private_Void_CommandBuffer_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665736);
			AdditionalLightsShadowCasterPass.NativeMethodInfoPtr_IsValidShadowCastingLight_Private_Boolean_byref_LightData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, 100665737);
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x00003854 File Offset: 0x00001A54
		public AdditionalLightsShadowCasterPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x000795A0 File Offset: 0x000777A0
		// (set) Token: 0x06001BBF RID: 7103 RVA: 0x000795BE File Offset: 0x000777BE
		public unsafe static int m_AdditionalShadowsBufferId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalShadowsBufferId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalShadowsBufferId, (void*)(&value));
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x000795D0 File Offset: 0x000777D0
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x000795EE File Offset: 0x000777EE
		public unsafe static int m_AdditionalShadowsIndicesId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalShadowsIndicesId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalShadowsIndicesId, (void*)(&value));
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x00079600 File Offset: 0x00077800
		// (set) Token: 0x06001BC3 RID: 7107 RVA: 0x0007961E File Offset: 0x0007781E
		public unsafe static Vector4 c_DefaultShadowParams
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_c_DefaultShadowParams, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_c_DefaultShadowParams, (void*)(&value));
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x00079630 File Offset: 0x00077830
		// (set) Token: 0x06001BC5 RID: 7109 RVA: 0x0007964E File Offset: 0x0007784E
		public unsafe static int m_AdditionalLightsWorldToShadow_SSBO
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsWorldToShadow_SSBO, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsWorldToShadow_SSBO, (void*)(&value));
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06001BC6 RID: 7110 RVA: 0x00079660 File Offset: 0x00077860
		// (set) Token: 0x06001BC7 RID: 7111 RVA: 0x0007967E File Offset: 0x0007787E
		public unsafe static int m_AdditionalShadowParams_SSBO
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalShadowParams_SSBO, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalShadowParams_SSBO, (void*)(&value));
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06001BC8 RID: 7112 RVA: 0x00079690 File Offset: 0x00077890
		// (set) Token: 0x06001BC9 RID: 7113 RVA: 0x000796B8 File Offset: 0x000778B8
		public unsafe bool m_UseStructuredBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_UseStructuredBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_UseStructuredBuffer)) = value;
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06001BCA RID: 7114 RVA: 0x000796DC File Offset: 0x000778DC
		// (set) Token: 0x06001BCB RID: 7115 RVA: 0x000796FA File Offset: 0x000778FA
		public unsafe static int k_ShadowmapBufferBits
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_k_ShadowmapBufferBits, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_k_ShadowmapBufferBits, (void*)(&value));
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06001BCC RID: 7116 RVA: 0x0007970C File Offset: 0x0007790C
		// (set) Token: 0x06001BCD RID: 7117 RVA: 0x00079734 File Offset: 0x00077934
		public unsafe RenderTargetHandle m_AdditionalLightsShadowmap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsShadowmap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsShadowmap)) = value;
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06001BCE RID: 7118 RVA: 0x00079758 File Offset: 0x00077958
		// (set) Token: 0x06001BCF RID: 7119 RVA: 0x0007978C File Offset: 0x0007798C
		public unsafe RenderTexture m_AdditionalLightsShadowmapTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsShadowmapTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsShadowmapTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x000797B4 File Offset: 0x000779B4
		// (set) Token: 0x06001BD1 RID: 7121 RVA: 0x000797DC File Offset: 0x000779DC
		public unsafe float m_MaxShadowDistanceSq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_MaxShadowDistanceSq);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_MaxShadowDistanceSq)) = value;
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06001BD2 RID: 7122 RVA: 0x00079800 File Offset: 0x00077A00
		// (set) Token: 0x06001BD3 RID: 7123 RVA: 0x00079828 File Offset: 0x00077A28
		public unsafe float m_CascadeBorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_CascadeBorder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_CascadeBorder)) = value;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x0007984C File Offset: 0x00077A4C
		// (set) Token: 0x06001BD5 RID: 7125 RVA: 0x00079880 File Offset: 0x00077A80
		public unsafe Il2CppStructArray<ShadowSliceData> m_AdditionalLightsShadowSlices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsShadowSlices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ShadowSliceData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightsShadowSlices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x000798A8 File Offset: 0x00077AA8
		// (set) Token: 0x06001BD7 RID: 7127 RVA: 0x000798DC File Offset: 0x00077ADC
		public unsafe Il2CppStructArray<int> m_VisibleLightIndexToAdditionalLightIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_VisibleLightIndexToAdditionalLightIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_VisibleLightIndexToAdditionalLightIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x00079904 File Offset: 0x00077B04
		// (set) Token: 0x06001BD9 RID: 7129 RVA: 0x00079938 File Offset: 0x00077B38
		public unsafe Il2CppStructArray<int> m_AdditionalLightIndexToVisibleLightIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightIndexToVisibleLightIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightIndexToVisibleLightIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x00079960 File Offset: 0x00077B60
		// (set) Token: 0x06001BDB RID: 7131 RVA: 0x00079994 File Offset: 0x00077B94
		public unsafe List<int> m_ShadowSliceToAdditionalLightIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ShadowSliceToAdditionalLightIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ShadowSliceToAdditionalLightIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06001BDC RID: 7132 RVA: 0x000799BC File Offset: 0x00077BBC
		// (set) Token: 0x06001BDD RID: 7133 RVA: 0x000799F0 File Offset: 0x00077BF0
		public unsafe List<int> m_GlobalShadowSliceIndexToPerLightShadowSliceIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_GlobalShadowSliceIndexToPerLightShadowSliceIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_GlobalShadowSliceIndexToPerLightShadowSliceIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06001BDE RID: 7134 RVA: 0x00079A18 File Offset: 0x00077C18
		// (set) Token: 0x06001BDF RID: 7135 RVA: 0x00079A4C File Offset: 0x00077C4C
		public unsafe Il2CppStructArray<Vector4> m_AdditionalLightIndexToShadowParams
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightIndexToShadowParams);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightIndexToShadowParams), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x00079A74 File Offset: 0x00077C74
		// (set) Token: 0x06001BE1 RID: 7137 RVA: 0x00079AA8 File Offset: 0x00077CA8
		public unsafe Il2CppStructArray<Matrix4x4> m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06001BE2 RID: 7138 RVA: 0x00079AD0 File Offset: 0x00077CD0
		// (set) Token: 0x06001BE3 RID: 7139 RVA: 0x00079B04 File Offset: 0x00077D04
		public unsafe List<AdditionalLightsShadowCasterPass.ShadowResolutionRequest> m_ShadowResolutionRequests
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ShadowResolutionRequests);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ShadowResolutionRequests), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06001BE4 RID: 7140 RVA: 0x00079B2C File Offset: 0x00077D2C
		// (set) Token: 0x06001BE5 RID: 7141 RVA: 0x00079B60 File Offset: 0x00077D60
		public unsafe Il2CppStructArray<float> m_VisibleLightIndexToCameraSquareDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_VisibleLightIndexToCameraSquareDistance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_VisibleLightIndexToCameraSquareDistance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x00079B88 File Offset: 0x00077D88
		// (set) Token: 0x06001BE7 RID: 7143 RVA: 0x00079BBC File Offset: 0x00077DBC
		public unsafe Il2CppStructArray<AdditionalLightsShadowCasterPass.ShadowResolutionRequest> m_SortedShadowResolutionRequests
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_SortedShadowResolutionRequests);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_SortedShadowResolutionRequests), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x00079BE4 File Offset: 0x00077DE4
		// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x00079C18 File Offset: 0x00077E18
		public unsafe Il2CppStructArray<int> m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x00079C40 File Offset: 0x00077E40
		// (set) Token: 0x06001BEB RID: 7147 RVA: 0x00079C74 File Offset: 0x00077E74
		public unsafe List<RectInt> m_UnusedAtlasSquareAreas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_UnusedAtlasSquareAreas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RectInt>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_UnusedAtlasSquareAreas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x00079C9C File Offset: 0x00077E9C
		// (set) Token: 0x06001BED RID: 7149 RVA: 0x00079CC4 File Offset: 0x00077EC4
		public unsafe bool m_CreateEmptyShadowmap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_CreateEmptyShadowmap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_CreateEmptyShadowmap)) = value;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06001BEE RID: 7150 RVA: 0x00079CE8 File Offset: 0x00077EE8
		// (set) Token: 0x06001BEF RID: 7151 RVA: 0x00079D1C File Offset: 0x00077F1C
		public unsafe ProfilingSampler m_ProfilingSetupSampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ProfilingSetupSampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ProfilingSetupSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x00079D44 File Offset: 0x00077F44
		// (set) Token: 0x06001BF1 RID: 7153 RVA: 0x00079D62 File Offset: 0x00077F62
		public unsafe static float LightTypeIdentifierInShadowParams_Spot
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_LightTypeIdentifierInShadowParams_Spot, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_LightTypeIdentifierInShadowParams_Spot, (void*)(&value));
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06001BF2 RID: 7154 RVA: 0x00079D74 File Offset: 0x00077F74
		// (set) Token: 0x06001BF3 RID: 7155 RVA: 0x00079D92 File Offset: 0x00077F92
		public unsafe static float LightTypeIdentifierInShadowParams_Point
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_LightTypeIdentifierInShadowParams_Point, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_LightTypeIdentifierInShadowParams_Point, (void*)(&value));
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x00079DA4 File Offset: 0x00077FA4
		// (set) Token: 0x06001BF5 RID: 7157 RVA: 0x00079DC2 File Offset: 0x00077FC2
		public unsafe static int kMinimumPunctualLightHardShadowResolution
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_kMinimumPunctualLightHardShadowResolution, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_kMinimumPunctualLightHardShadowResolution, (void*)(&value));
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x00079DD4 File Offset: 0x00077FD4
		// (set) Token: 0x06001BF7 RID: 7159 RVA: 0x00079DF2 File Offset: 0x00077FF2
		public unsafe static int kMinimumPunctualLightSoftShadowResolution
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_kMinimumPunctualLightSoftShadowResolution, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_kMinimumPunctualLightSoftShadowResolution, (void*)(&value));
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06001BF8 RID: 7160 RVA: 0x00079E04 File Offset: 0x00078004
		// (set) Token: 0x06001BF9 RID: 7161 RVA: 0x00079E38 File Offset: 0x00078038
		public unsafe Dictionary<int, ulong> m_ShadowRequestsHashes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ShadowRequestsHashes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, ulong>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AdditionalLightsShadowCasterPass.NativeFieldInfoPtr_m_ShadowRequestsHashes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001397 RID: 5015
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalShadowsBufferId;

		// Token: 0x04001398 RID: 5016
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalShadowsIndicesId;

		// Token: 0x04001399 RID: 5017
		private static readonly IntPtr NativeFieldInfoPtr_c_DefaultShadowParams;

		// Token: 0x0400139A RID: 5018
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsWorldToShadow_SSBO;

		// Token: 0x0400139B RID: 5019
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalShadowParams_SSBO;

		// Token: 0x0400139C RID: 5020
		private static readonly IntPtr NativeFieldInfoPtr_m_UseStructuredBuffer;

		// Token: 0x0400139D RID: 5021
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowmapBufferBits;

		// Token: 0x0400139E RID: 5022
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowmap;

		// Token: 0x0400139F RID: 5023
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowmapTexture;

		// Token: 0x040013A0 RID: 5024
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxShadowDistanceSq;

		// Token: 0x040013A1 RID: 5025
		private static readonly IntPtr NativeFieldInfoPtr_m_CascadeBorder;

		// Token: 0x040013A2 RID: 5026
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowSlices;

		// Token: 0x040013A3 RID: 5027
		private static readonly IntPtr NativeFieldInfoPtr_m_VisibleLightIndexToAdditionalLightIndex;

		// Token: 0x040013A4 RID: 5028
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightIndexToVisibleLightIndex;

		// Token: 0x040013A5 RID: 5029
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowSliceToAdditionalLightIndex;

		// Token: 0x040013A6 RID: 5030
		private static readonly IntPtr NativeFieldInfoPtr_m_GlobalShadowSliceIndexToPerLightShadowSliceIndex;

		// Token: 0x040013A7 RID: 5031
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightIndexToShadowParams;

		// Token: 0x040013A8 RID: 5032
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightShadowSliceIndexTo_WorldShadowMatrix;

		// Token: 0x040013A9 RID: 5033
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowResolutionRequests;

		// Token: 0x040013AA RID: 5034
		private static readonly IntPtr NativeFieldInfoPtr_m_VisibleLightIndexToCameraSquareDistance;

		// Token: 0x040013AB RID: 5035
		private static readonly IntPtr NativeFieldInfoPtr_m_SortedShadowResolutionRequests;

		// Token: 0x040013AC RID: 5036
		private static readonly IntPtr NativeFieldInfoPtr_m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex;

		// Token: 0x040013AD RID: 5037
		private static readonly IntPtr NativeFieldInfoPtr_m_UnusedAtlasSquareAreas;

		// Token: 0x040013AE RID: 5038
		private static readonly IntPtr NativeFieldInfoPtr_m_CreateEmptyShadowmap;

		// Token: 0x040013AF RID: 5039
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSetupSampler;

		// Token: 0x040013B0 RID: 5040
		private static readonly IntPtr NativeFieldInfoPtr_LightTypeIdentifierInShadowParams_Spot;

		// Token: 0x040013B1 RID: 5041
		private static readonly IntPtr NativeFieldInfoPtr_LightTypeIdentifierInShadowParams_Point;

		// Token: 0x040013B2 RID: 5042
		private static readonly IntPtr NativeFieldInfoPtr_kMinimumPunctualLightHardShadowResolution;

		// Token: 0x040013B3 RID: 5043
		private static readonly IntPtr NativeFieldInfoPtr_kMinimumPunctualLightSoftShadowResolution;

		// Token: 0x040013B4 RID: 5044
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowRequestsHashes;

		// Token: 0x040013B5 RID: 5045
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_0;

		// Token: 0x040013B6 RID: 5046
		private static readonly IntPtr NativeMethodInfoPtr_GetPunctualLightShadowSlicesCount_Private_Int32_byref_LightType_0;

		// Token: 0x040013B7 RID: 5047
		private static readonly IntPtr NativeMethodInfoPtr_CalcGuardAngle_Internal_Static_Single_Single_Single_Single_0;

		// Token: 0x040013B8 RID: 5048
		private static readonly IntPtr NativeMethodInfoPtr_MinimalPunctualLightShadowResolution_Private_Int32_Boolean_0;

		// Token: 0x040013B9 RID: 5049
		private static readonly IntPtr NativeMethodInfoPtr_GetPointLightShadowFrustumFovBiasInDegrees_Internal_Static_Single_Int32_Boolean_0;

		// Token: 0x040013BA RID: 5050
		private static readonly IntPtr NativeMethodInfoPtr_InsertionSort_Internal_Void_Il2CppStructArray_1_ShadowResolutionRequest_Int32_Int32_0;

		// Token: 0x040013BB RID: 5051
		private static readonly IntPtr NativeMethodInfoPtr_EstimateScaleFactorNeededToFitAllShadowsInAtlas_Private_Int32_byref_Il2CppStructArray_1_ShadowResolutionRequest_Int32_Int32_0;

		// Token: 0x040013BC RID: 5052
		private static readonly IntPtr NativeMethodInfoPtr_AtlasLayout_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x040013BD RID: 5053
		private static readonly IntPtr NativeMethodInfoPtr_ResolutionLog2ForHash_Private_UInt64_Int32_0;

		// Token: 0x040013BE RID: 5054
		private static readonly IntPtr NativeMethodInfoPtr_ComputeShadowRequestHash_Private_UInt64_byref_RenderingData_0;

		// Token: 0x040013BF RID: 5055
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Boolean_byref_RenderingData_0;

		// Token: 0x040013C0 RID: 5056
		private static readonly IntPtr NativeMethodInfoPtr_SetupForEmptyRendering_Private_Boolean_byref_RenderingData_0;

		// Token: 0x040013C1 RID: 5057
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Virtual_Void_CommandBuffer_RenderTextureDescriptor_0;

		// Token: 0x040013C2 RID: 5058
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040013C3 RID: 5059
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;

		// Token: 0x040013C4 RID: 5060
		private static readonly IntPtr NativeMethodInfoPtr_GetShadowLightIndexFromLightIndex_Public_Int32_Int32_0;

		// Token: 0x040013C5 RID: 5061
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Private_Void_0;

		// Token: 0x040013C6 RID: 5062
		private static readonly IntPtr NativeMethodInfoPtr_SetEmptyAdditionalShadowmapAtlas_Private_Void_byref_ScriptableRenderContext_0;

		// Token: 0x040013C7 RID: 5063
		private static readonly IntPtr NativeMethodInfoPtr_RenderAdditionalShadowmapAtlas_Private_Void_byref_ScriptableRenderContext_byref_CullingResults_byref_LightData_byref_ShadowData_0;

		// Token: 0x040013C8 RID: 5064
		private static readonly IntPtr NativeMethodInfoPtr_SetupAdditionalLightsShadowReceiverConstants_Private_Void_CommandBuffer_Boolean_0;

		// Token: 0x040013C9 RID: 5065
		private static readonly IntPtr NativeMethodInfoPtr_IsValidShadowCastingLight_Private_Boolean_byref_LightData_Int32_0;

		// Token: 0x020001B0 RID: 432
		public static class AdditionalShadowsConstantBuffer : Object
		{
			// Token: 0x06001BFA RID: 7162 RVA: 0x00079E60 File Offset: 0x00078060
			// Note: this type is marked as 'beforefieldinit'.
			static AdditionalShadowsConstantBuffer()
			{
				Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "AdditionalShadowsConstantBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr);
				AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalLightsWorldToShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr, "_AdditionalLightsWorldToShadow");
				AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr, "_AdditionalShadowParams");
				AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr, "_AdditionalShadowOffset0");
				AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr, "_AdditionalShadowOffset1");
				AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr, "_AdditionalShadowOffset2");
				AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr, "_AdditionalShadowOffset3");
				AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowFadeParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr, "_AdditionalShadowFadeParams");
				AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowmapSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer>.NativeClassPtr, "_AdditionalShadowmapSize");
			}

			// Token: 0x06001BFB RID: 7163 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public AdditionalShadowsConstantBuffer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000A12 RID: 2578
			// (get) Token: 0x06001BFC RID: 7164 RVA: 0x00079F2C File Offset: 0x0007812C
			// (set) Token: 0x06001BFD RID: 7165 RVA: 0x00079F4A File Offset: 0x0007814A
			public unsafe static int _AdditionalLightsWorldToShadow
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalLightsWorldToShadow, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalLightsWorldToShadow, (void*)(&value));
				}
			}

			// Token: 0x17000A13 RID: 2579
			// (get) Token: 0x06001BFE RID: 7166 RVA: 0x00079F5C File Offset: 0x0007815C
			// (set) Token: 0x06001BFF RID: 7167 RVA: 0x00079F7A File Offset: 0x0007817A
			public unsafe static int _AdditionalShadowParams
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowParams, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowParams, (void*)(&value));
				}
			}

			// Token: 0x17000A14 RID: 2580
			// (get) Token: 0x06001C00 RID: 7168 RVA: 0x00079F8C File Offset: 0x0007818C
			// (set) Token: 0x06001C01 RID: 7169 RVA: 0x00079FAA File Offset: 0x000781AA
			public unsafe static int _AdditionalShadowOffset0
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset0, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset0, (void*)(&value));
				}
			}

			// Token: 0x17000A15 RID: 2581
			// (get) Token: 0x06001C02 RID: 7170 RVA: 0x00079FBC File Offset: 0x000781BC
			// (set) Token: 0x06001C03 RID: 7171 RVA: 0x00079FDA File Offset: 0x000781DA
			public unsafe static int _AdditionalShadowOffset1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset1, (void*)(&value));
				}
			}

			// Token: 0x17000A16 RID: 2582
			// (get) Token: 0x06001C04 RID: 7172 RVA: 0x00079FEC File Offset: 0x000781EC
			// (set) Token: 0x06001C05 RID: 7173 RVA: 0x0007A00A File Offset: 0x0007820A
			public unsafe static int _AdditionalShadowOffset2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset2, (void*)(&value));
				}
			}

			// Token: 0x17000A17 RID: 2583
			// (get) Token: 0x06001C06 RID: 7174 RVA: 0x0007A01C File Offset: 0x0007821C
			// (set) Token: 0x06001C07 RID: 7175 RVA: 0x0007A03A File Offset: 0x0007823A
			public unsafe static int _AdditionalShadowOffset3
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset3, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowOffset3, (void*)(&value));
				}
			}

			// Token: 0x17000A18 RID: 2584
			// (get) Token: 0x06001C08 RID: 7176 RVA: 0x0007A04C File Offset: 0x0007824C
			// (set) Token: 0x06001C09 RID: 7177 RVA: 0x0007A06A File Offset: 0x0007826A
			public unsafe static int _AdditionalShadowFadeParams
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowFadeParams, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowFadeParams, (void*)(&value));
				}
			}

			// Token: 0x17000A19 RID: 2585
			// (get) Token: 0x06001C0A RID: 7178 RVA: 0x0007A07C File Offset: 0x0007827C
			// (set) Token: 0x06001C0B RID: 7179 RVA: 0x0007A09A File Offset: 0x0007829A
			public unsafe static int _AdditionalShadowmapSize
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowmapSize, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AdditionalLightsShadowCasterPass.AdditionalShadowsConstantBuffer.NativeFieldInfoPtr__AdditionalShadowmapSize, (void*)(&value));
				}
			}

			// Token: 0x040013CA RID: 5066
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalLightsWorldToShadow;

			// Token: 0x040013CB RID: 5067
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalShadowParams;

			// Token: 0x040013CC RID: 5068
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalShadowOffset0;

			// Token: 0x040013CD RID: 5069
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalShadowOffset1;

			// Token: 0x040013CE RID: 5070
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalShadowOffset2;

			// Token: 0x040013CF RID: 5071
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalShadowOffset3;

			// Token: 0x040013D0 RID: 5072
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalShadowFadeParams;

			// Token: 0x040013D1 RID: 5073
			private static readonly IntPtr NativeFieldInfoPtr__AdditionalShadowmapSize;
		}

		// Token: 0x020001B1 RID: 433
		[StructLayout(2)]
		public struct ShadowResolutionRequest
		{
			// Token: 0x06001C0C RID: 7180 RVA: 0x0007A0AC File Offset: 0x000782AC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 743082, RefRangeEnd = 743083, XrefRangeStart = 743082, XrefRangeEnd = 743082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShadowResolutionRequest(int _visibleLightIndex, int _perLightShadowSliceIndex, int _requestedResolution, bool _softShadow, bool _pointLightShadow)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref _visibleLightIndex;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _perLightShadowSliceIndex;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _requestedResolution;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _softShadow;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _pointLightShadow;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Boolean_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001C0D RID: 7181 RVA: 0x0007A140 File Offset: 0x00078340
			// Note: this type is marked as 'beforefieldinit'.
			static ShadowResolutionRequest()
			{
				Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass>.NativeClassPtr, "ShadowResolutionRequest");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr);
				AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeFieldInfoPtr_visibleLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, "visibleLightIndex");
				AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeFieldInfoPtr_perLightShadowSliceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, "perLightShadowSliceIndex");
				AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeFieldInfoPtr_requestedResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, "requestedResolution");
				AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeFieldInfoPtr_softShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, "softShadow");
				AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeFieldInfoPtr_pointLightShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, "pointLightShadow");
				AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeFieldInfoPtr_offsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, "offsetX");
				AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeFieldInfoPtr_offsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, "offsetY");
				AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeFieldInfoPtr_allocatedResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, "allocatedResolution");
				AdditionalLightsShadowCasterPass.ShadowResolutionRequest.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, 100665739);
			}

			// Token: 0x06001C0E RID: 7182 RVA: 0x0007A21F File Offset: 0x0007841F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AdditionalLightsShadowCasterPass.ShadowResolutionRequest>.NativeClassPtr, ref this));
			}

			// Token: 0x040013D2 RID: 5074
			private static readonly IntPtr NativeFieldInfoPtr_visibleLightIndex;

			// Token: 0x040013D3 RID: 5075
			private static readonly IntPtr NativeFieldInfoPtr_perLightShadowSliceIndex;

			// Token: 0x040013D4 RID: 5076
			private static readonly IntPtr NativeFieldInfoPtr_requestedResolution;

			// Token: 0x040013D5 RID: 5077
			private static readonly IntPtr NativeFieldInfoPtr_softShadow;

			// Token: 0x040013D6 RID: 5078
			private static readonly IntPtr NativeFieldInfoPtr_pointLightShadow;

			// Token: 0x040013D7 RID: 5079
			private static readonly IntPtr NativeFieldInfoPtr_offsetX;

			// Token: 0x040013D8 RID: 5080
			private static readonly IntPtr NativeFieldInfoPtr_offsetY;

			// Token: 0x040013D9 RID: 5081
			private static readonly IntPtr NativeFieldInfoPtr_allocatedResolution;

			// Token: 0x040013DA RID: 5082
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Boolean_Boolean_0;

			// Token: 0x040013DB RID: 5083
			[FieldOffset(0)]
			public int visibleLightIndex;

			// Token: 0x040013DC RID: 5084
			[FieldOffset(4)]
			public int perLightShadowSliceIndex;

			// Token: 0x040013DD RID: 5085
			[FieldOffset(8)]
			public int requestedResolution;

			// Token: 0x040013DE RID: 5086
			[FieldOffset(12)]
			[MarshalAs(4)]
			public bool softShadow;

			// Token: 0x040013DF RID: 5087
			[FieldOffset(13)]
			[MarshalAs(4)]
			public bool pointLightShadow;

			// Token: 0x040013E0 RID: 5088
			[FieldOffset(16)]
			public int offsetX;

			// Token: 0x040013E1 RID: 5089
			[FieldOffset(20)]
			public int offsetY;

			// Token: 0x040013E2 RID: 5090
			[FieldOffset(24)]
			public int allocatedResolution;
		}
	}
}
