using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000045 RID: 69
	public static class RendererLighting : Object
	{
		// Token: 0x060003BB RID: 955 RVA: 0x00014124 File Offset: 0x00012324
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 724184, RefRangeEnd = 724187, XrefRangeStart = 724165, XrefRangeEnd = 724184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetRenderTextureFormat()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_GetRenderTextureFormat_Private_Static_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00014168 File Offset: 0x00012368
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724218, RefRangeEnd = 724219, XrefRangeStart = 724187, XrefRangeEnd = 724218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateNormalMapRenderTexture(this IRenderPass2D pass, RenderingData renderingData, CommandBuffer cmd, float renderScale)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderScale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_CreateNormalMapRenderTexture_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x000141FC File Offset: 0x000123FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724219, XrefRangeEnd = 724231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderTextureDescriptor GetBlendStyleRenderTextureDesc(this IRenderPass2D pass, RenderingData renderingData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_GetBlendStyleRenderTextureDesc_Public_Static_RenderTextureDescriptor_IRenderPass2D_RenderingData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00014274 File Offset: 0x00012474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724231, XrefRangeEnd = 724245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateCameraSortingLayerRenderTexture(this IRenderPass2D pass, RenderingData renderingData, CommandBuffer cmd, Downsampling downsamplingMethod)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref downsamplingMethod;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_CreateCameraSortingLayerRenderTexture_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Downsampling_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00014308 File Offset: 0x00012508
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 724253, RefRangeEnd = 724256, XrefRangeStart = 724245, XrefRangeEnd = 724253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnableBlendStyle(CommandBuffer cmd, int blendStyleIndex, bool enabled)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blendStyleIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_EnableBlendStyle_Public_Static_Void_CommandBuffer_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00014378 File Offset: 0x00012578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724256, XrefRangeEnd = 724262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableAllKeywords(this IRenderPass2D pass, CommandBuffer cmd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_DisableAllKeywords_Public_Static_Void_IRenderPass2D_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000143DC File Offset: 0x000125DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724262, XrefRangeEnd = 724280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseRenderTextures(this IRenderPass2D pass, CommandBuffer cmd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_ReleaseRenderTextures_Public_Static_Void_IRenderPass2D_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00014440 File Offset: 0x00012640
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 724286, RefRangeEnd = 724288, XrefRangeStart = 724280, XrefRangeEnd = 724286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawPointLight(CommandBuffer cmd, Light2D light, Mesh lightMesh, Material material)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(light);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lightMesh);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_DrawPointLight_Public_Static_Void_CommandBuffer_Light2D_Mesh_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x000144D4 File Offset: 0x000126D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724288, XrefRangeEnd = 724289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanCastShadows(Light2D light, int layerToRender)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerToRender;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_CanCastShadows_Private_Static_Boolean_Light2D_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00014540 File Offset: 0x00012740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724289, XrefRangeEnd = 724290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanCastVolumetricShadows(Light2D light, int endLayerValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endLayerValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_CanCastVolumetricShadows_Private_Static_Boolean_Light2D_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000145AC File Offset: 0x000127AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 724295, RefRangeEnd = 724297, XrefRangeStart = 724290, XrefRangeEnd = 724295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldRenderLight(Light2D light, int blendStyleIndex, int layerToRender)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blendStyleIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerToRender;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_ShouldRenderLight_Private_Static_Boolean_Light2D_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001462C File Offset: 0x0001282C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724387, RefRangeEnd = 724388, XrefRangeStart = 724297, XrefRangeEnd = 724387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderLightSet(IRenderPass2D pass, RenderingData renderingData, int blendStyleIndex, CommandBuffer cmd, int layerToRender, RenderTargetIdentifier renderTexture, List<Light2D> lights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blendStyleIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerToRender;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderTexture;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_RenderLightSet_Private_Static_Void_IRenderPass2D_RenderingData_Int32_CommandBuffer_Int32_RenderTargetIdentifier_List_1_Light2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000146FC File Offset: 0x000128FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724467, RefRangeEnd = 724468, XrefRangeStart = 724388, XrefRangeEnd = 724467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderLightVolumes(this IRenderPass2D pass, RenderingData renderingData, CommandBuffer cmd, int layerToRender, int endLayerValue, RenderTargetIdentifier renderTexture, RenderTargetIdentifier depthTexture, RenderBufferStoreAction intermediateStoreAction, RenderBufferStoreAction finalStoreAction, bool requiresRTInit, List<Light2D> lights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerToRender;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endLayerValue;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderTexture;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthTexture;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref intermediateStoreAction;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref finalStoreAction;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiresRTInit;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_RenderLightVolumes_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Int32_Int32_RenderTargetIdentifier_RenderTargetIdentifier_RenderBufferStoreAction_RenderBufferStoreAction_Boolean_List_1_Light2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0001481C File Offset: 0x00012A1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724496, RefRangeEnd = 724497, XrefRangeStart = 724468, XrefRangeEnd = 724496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetShapeLightShaderGlobals(this IRenderPass2D pass, CommandBuffer cmd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_SetShapeLightShaderGlobals_Public_Static_Void_IRenderPass2D_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00014880 File Offset: 0x00012A80
		[CallerCount(0)]
		public unsafe static float GetNormalizedInnerRadius(Light2D light)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_GetNormalizedInnerRadius_Private_Static_Single_Light2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000148D8 File Offset: 0x00012AD8
		[CallerCount(0)]
		public unsafe static float GetNormalizedAngle(float angle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref angle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_GetNormalizedAngle_Private_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001492C File Offset: 0x00012B2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724497, XrefRangeEnd = 724504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetScaledLightInvMatrix(Light2D light, out Matrix4x4 retMatrix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &retMatrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_GetScaledLightInvMatrix_Private_Static_Void_Light2D_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001498C File Offset: 0x00012B8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 724516, RefRangeEnd = 724518, XrefRangeStart = 724504, XrefRangeEnd = 724516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGeneralLightShaderGlobals(IRenderPass2D pass, CommandBuffer cmd, Light2D light)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(light);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_SetGeneralLightShaderGlobals_Private_Static_Void_IRenderPass2D_CommandBuffer_Light2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00014A08 File Offset: 0x00012C08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 724585, RefRangeEnd = 724587, XrefRangeStart = 724518, XrefRangeEnd = 724585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPointLightShaderGlobals(IRenderPass2D pass, CommandBuffer cmd, Light2D light)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(light);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_SetPointLightShaderGlobals_Private_Static_Void_IRenderPass2D_CommandBuffer_Light2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00014A84 File Offset: 0x00012C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724587, XrefRangeEnd = 724604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearDirtyLighting(this IRenderPass2D pass, CommandBuffer cmd, uint blendStylesUsed)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blendStylesUsed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_ClearDirtyLighting_Public_Static_Void_IRenderPass2D_CommandBuffer_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00014AFC File Offset: 0x00012CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724654, RefRangeEnd = 724655, XrefRangeStart = 724604, XrefRangeEnd = 724654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderNormals(this IRenderPass2D pass, ScriptableRenderContext context, RenderingData renderingData, DrawingSettings drawSettings, FilteringSettings filterSettings, RenderTargetIdentifier depthTarget, CommandBuffer cmd, LightStats lightStats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref drawSettings;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filterSettings;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthTarget;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightStats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_RenderNormals_Public_Static_Void_IRenderPass2D_ScriptableRenderContext_RenderingData_DrawingSettings_FilteringSettings_RenderTargetIdentifier_CommandBuffer_LightStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00014BDC File Offset: 0x00012DDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724691, RefRangeEnd = 724692, XrefRangeStart = 724655, XrefRangeEnd = 724691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderLights(this IRenderPass2D pass, RenderingData renderingData, CommandBuffer cmd, int layerToRender, ref LayerBatch layerBatch, ref RenderTextureDescriptor rtDesc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerToRender;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &layerBatch;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rtDesc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_RenderLights_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Int32_byref_LayerBatch_byref_RenderTextureDescriptor_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00014C98 File Offset: 0x00012E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724692, XrefRangeEnd = 724700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetBlendModes(Material material, BlendMode src, BlendMode dst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref src;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_SetBlendModes_Private_Static_Void_Material_BlendMode_BlendMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00014D08 File Offset: 0x00012F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724700, XrefRangeEnd = 724709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetLightMaterialIndex(Light2D light, bool isVolume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVolume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_GetLightMaterialIndex_Private_Static_UInt32_Light2D_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00014D74 File Offset: 0x00012F74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724766, RefRangeEnd = 724767, XrefRangeStart = 724709, XrefRangeEnd = 724766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material CreateLightMaterial(Renderer2DData rendererData, Light2D light, bool isVolume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(light);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVolume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_CreateLightMaterial_Private_Static_Material_Renderer2DData_Light2D_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00014E00 File Offset: 0x00013000
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 724789, RefRangeEnd = 724791, XrefRangeStart = 724767, XrefRangeEnd = 724789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetLightMaterial(this Renderer2DData rendererData, Light2D light, bool isVolume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(light);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVolume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererLighting.NativeMethodInfoPtr_GetLightMaterial_Private_Static_Material_Renderer2DData_Light2D_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00014E8C File Offset: 0x0001308C
		// Note: this type is marked as 'beforefieldinit'.
		static RendererLighting()
		{
			Il2CppClassPointerStore<RendererLighting>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "RendererLighting");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr);
			RendererLighting.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "m_ProfilingSampler");
			RendererLighting.NativeFieldInfoPtr_k_NormalsRenderingPassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_NormalsRenderingPassName");
			RendererLighting.NativeFieldInfoPtr_k_NormalClearColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_NormalClearColor");
			RendererLighting.NativeFieldInfoPtr_k_SpriteLightKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_SpriteLightKeyword");
			RendererLighting.NativeFieldInfoPtr_k_UsePointLightCookiesKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_UsePointLightCookiesKeyword");
			RendererLighting.NativeFieldInfoPtr_k_LightQualityFastKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_LightQualityFastKeyword");
			RendererLighting.NativeFieldInfoPtr_k_UseNormalMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_UseNormalMap");
			RendererLighting.NativeFieldInfoPtr_k_UseAdditiveBlendingKeyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_UseAdditiveBlendingKeyword");
			RendererLighting.NativeFieldInfoPtr_k_UseBlendStyleKeywords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_UseBlendStyleKeywords");
			RendererLighting.NativeFieldInfoPtr_k_BlendFactorsPropIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_BlendFactorsPropIDs");
			RendererLighting.NativeFieldInfoPtr_k_MaskFilterPropIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_MaskFilterPropIDs");
			RendererLighting.NativeFieldInfoPtr_k_InvertedFilterPropIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_InvertedFilterPropIDs");
			RendererLighting.NativeFieldInfoPtr_s_RenderTextureFormatToUse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "s_RenderTextureFormatToUse");
			RendererLighting.NativeFieldInfoPtr_s_HasSetupRenderTextureFormatToUse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "s_HasSetupRenderTextureFormatToUse");
			RendererLighting.NativeFieldInfoPtr_k_SrcBlendID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_SrcBlendID");
			RendererLighting.NativeFieldInfoPtr_k_DstBlendID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_DstBlendID");
			RendererLighting.NativeFieldInfoPtr_k_FalloffIntensityID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_FalloffIntensityID");
			RendererLighting.NativeFieldInfoPtr_k_FalloffDistanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_FalloffDistanceID");
			RendererLighting.NativeFieldInfoPtr_k_LightColorID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_LightColorID");
			RendererLighting.NativeFieldInfoPtr_k_VolumeOpacityID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_VolumeOpacityID");
			RendererLighting.NativeFieldInfoPtr_k_CookieTexID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_CookieTexID");
			RendererLighting.NativeFieldInfoPtr_k_FalloffLookupID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_FalloffLookupID");
			RendererLighting.NativeFieldInfoPtr_k_LightPositionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_LightPositionID");
			RendererLighting.NativeFieldInfoPtr_k_LightInvMatrixID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_LightInvMatrixID");
			RendererLighting.NativeFieldInfoPtr_k_InnerRadiusMultID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_InnerRadiusMultID");
			RendererLighting.NativeFieldInfoPtr_k_OuterAngleID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_OuterAngleID");
			RendererLighting.NativeFieldInfoPtr_k_InnerAngleMultID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_InnerAngleMultID");
			RendererLighting.NativeFieldInfoPtr_k_LightLookupID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_LightLookupID");
			RendererLighting.NativeFieldInfoPtr_k_IsFullSpotlightID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_IsFullSpotlightID");
			RendererLighting.NativeFieldInfoPtr_k_LightZDistanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_LightZDistanceID");
			RendererLighting.NativeFieldInfoPtr_k_PointLightCookieTexID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, "k_PointLightCookieTexID");
			RendererLighting.NativeMethodInfoPtr_GetRenderTextureFormat_Private_Static_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663723);
			RendererLighting.NativeMethodInfoPtr_CreateNormalMapRenderTexture_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663724);
			RendererLighting.NativeMethodInfoPtr_GetBlendStyleRenderTextureDesc_Public_Static_RenderTextureDescriptor_IRenderPass2D_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663725);
			RendererLighting.NativeMethodInfoPtr_CreateCameraSortingLayerRenderTexture_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Downsampling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663726);
			RendererLighting.NativeMethodInfoPtr_EnableBlendStyle_Public_Static_Void_CommandBuffer_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663727);
			RendererLighting.NativeMethodInfoPtr_DisableAllKeywords_Public_Static_Void_IRenderPass2D_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663728);
			RendererLighting.NativeMethodInfoPtr_ReleaseRenderTextures_Public_Static_Void_IRenderPass2D_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663729);
			RendererLighting.NativeMethodInfoPtr_DrawPointLight_Public_Static_Void_CommandBuffer_Light2D_Mesh_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663730);
			RendererLighting.NativeMethodInfoPtr_CanCastShadows_Private_Static_Boolean_Light2D_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663731);
			RendererLighting.NativeMethodInfoPtr_CanCastVolumetricShadows_Private_Static_Boolean_Light2D_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663732);
			RendererLighting.NativeMethodInfoPtr_ShouldRenderLight_Private_Static_Boolean_Light2D_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663733);
			RendererLighting.NativeMethodInfoPtr_RenderLightSet_Private_Static_Void_IRenderPass2D_RenderingData_Int32_CommandBuffer_Int32_RenderTargetIdentifier_List_1_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663734);
			RendererLighting.NativeMethodInfoPtr_RenderLightVolumes_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Int32_Int32_RenderTargetIdentifier_RenderTargetIdentifier_RenderBufferStoreAction_RenderBufferStoreAction_Boolean_List_1_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663735);
			RendererLighting.NativeMethodInfoPtr_SetShapeLightShaderGlobals_Public_Static_Void_IRenderPass2D_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663736);
			RendererLighting.NativeMethodInfoPtr_GetNormalizedInnerRadius_Private_Static_Single_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663737);
			RendererLighting.NativeMethodInfoPtr_GetNormalizedAngle_Private_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663738);
			RendererLighting.NativeMethodInfoPtr_GetScaledLightInvMatrix_Private_Static_Void_Light2D_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663739);
			RendererLighting.NativeMethodInfoPtr_SetGeneralLightShaderGlobals_Private_Static_Void_IRenderPass2D_CommandBuffer_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663740);
			RendererLighting.NativeMethodInfoPtr_SetPointLightShaderGlobals_Private_Static_Void_IRenderPass2D_CommandBuffer_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663741);
			RendererLighting.NativeMethodInfoPtr_ClearDirtyLighting_Public_Static_Void_IRenderPass2D_CommandBuffer_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663742);
			RendererLighting.NativeMethodInfoPtr_RenderNormals_Public_Static_Void_IRenderPass2D_ScriptableRenderContext_RenderingData_DrawingSettings_FilteringSettings_RenderTargetIdentifier_CommandBuffer_LightStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663743);
			RendererLighting.NativeMethodInfoPtr_RenderLights_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Int32_byref_LayerBatch_byref_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663744);
			RendererLighting.NativeMethodInfoPtr_SetBlendModes_Private_Static_Void_Material_BlendMode_BlendMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663745);
			RendererLighting.NativeMethodInfoPtr_GetLightMaterialIndex_Private_Static_UInt32_Light2D_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663746);
			RendererLighting.NativeMethodInfoPtr_CreateLightMaterial_Private_Static_Material_Renderer2DData_Light2D_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663747);
			RendererLighting.NativeMethodInfoPtr_GetLightMaterial_Private_Static_Material_Renderer2DData_Light2D_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererLighting>.NativeClassPtr, 100663748);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public RendererLighting(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00015330 File Offset: 0x00013530
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x0001535B File Offset: 0x0001355B
		public unsafe static ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_m_ProfilingSampler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_m_ProfilingSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x00015370 File Offset: 0x00013570
		// (set) Token: 0x060003DA RID: 986 RVA: 0x0001538E File Offset: 0x0001358E
		public unsafe static ShaderTagId k_NormalsRenderingPassName
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_NormalsRenderingPassName, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_NormalsRenderingPassName, (void*)(&value));
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003DB RID: 987 RVA: 0x000153A0 File Offset: 0x000135A0
		// (set) Token: 0x060003DC RID: 988 RVA: 0x000153BE File Offset: 0x000135BE
		public unsafe static Color k_NormalClearColor
		{
			get
			{
				Color color;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_NormalClearColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_NormalClearColor, (void*)(&value));
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003DD RID: 989 RVA: 0x000153D0 File Offset: 0x000135D0
		// (set) Token: 0x060003DE RID: 990 RVA: 0x000153F0 File Offset: 0x000135F0
		public unsafe static string k_SpriteLightKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_SpriteLightKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_SpriteLightKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00015408 File Offset: 0x00013608
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x00015428 File Offset: 0x00013628
		public unsafe static string k_UsePointLightCookiesKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_UsePointLightCookiesKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_UsePointLightCookiesKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00015440 File Offset: 0x00013640
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x00015460 File Offset: 0x00013660
		public unsafe static string k_LightQualityFastKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_LightQualityFastKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_LightQualityFastKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00015478 File Offset: 0x00013678
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00015498 File Offset: 0x00013698
		public unsafe static string k_UseNormalMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_UseNormalMap, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_UseNormalMap, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x000154B0 File Offset: 0x000136B0
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x000154D0 File Offset: 0x000136D0
		public unsafe static string k_UseAdditiveBlendingKeyword
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_UseAdditiveBlendingKeyword, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_UseAdditiveBlendingKeyword, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x000154E8 File Offset: 0x000136E8
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00015513 File Offset: 0x00013713
		public unsafe static Il2CppStringArray k_UseBlendStyleKeywords
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_UseBlendStyleKeywords, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_UseBlendStyleKeywords, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00015528 File Offset: 0x00013728
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x00015553 File Offset: 0x00013753
		public unsafe static Il2CppStructArray<int> k_BlendFactorsPropIDs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_BlendFactorsPropIDs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_BlendFactorsPropIDs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00015568 File Offset: 0x00013768
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x00015593 File Offset: 0x00013793
		public unsafe static Il2CppStructArray<int> k_MaskFilterPropIDs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_MaskFilterPropIDs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_MaskFilterPropIDs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x000155A8 File Offset: 0x000137A8
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x000155D3 File Offset: 0x000137D3
		public unsafe static Il2CppStructArray<int> k_InvertedFilterPropIDs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_InvertedFilterPropIDs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_InvertedFilterPropIDs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000155E8 File Offset: 0x000137E8
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00015606 File Offset: 0x00013806
		public unsafe static GraphicsFormat s_RenderTextureFormatToUse
		{
			get
			{
				GraphicsFormat graphicsFormat;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_s_RenderTextureFormatToUse, (void*)(&graphicsFormat));
				return graphicsFormat;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_s_RenderTextureFormatToUse, (void*)(&value));
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00015618 File Offset: 0x00013818
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00015636 File Offset: 0x00013836
		public unsafe static bool s_HasSetupRenderTextureFormatToUse
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_s_HasSetupRenderTextureFormatToUse, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_s_HasSetupRenderTextureFormatToUse, (void*)(&value));
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00015648 File Offset: 0x00013848
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00015666 File Offset: 0x00013866
		public unsafe static int k_SrcBlendID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_SrcBlendID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_SrcBlendID, (void*)(&value));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00015678 File Offset: 0x00013878
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00015696 File Offset: 0x00013896
		public unsafe static int k_DstBlendID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_DstBlendID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_DstBlendID, (void*)(&value));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x000156A8 File Offset: 0x000138A8
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x000156C6 File Offset: 0x000138C6
		public unsafe static int k_FalloffIntensityID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_FalloffIntensityID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_FalloffIntensityID, (void*)(&value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x000156D8 File Offset: 0x000138D8
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x000156F6 File Offset: 0x000138F6
		public unsafe static int k_FalloffDistanceID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_FalloffDistanceID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_FalloffDistanceID, (void*)(&value));
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00015708 File Offset: 0x00013908
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x00015726 File Offset: 0x00013926
		public unsafe static int k_LightColorID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_LightColorID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_LightColorID, (void*)(&value));
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x00015738 File Offset: 0x00013938
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x00015756 File Offset: 0x00013956
		public unsafe static int k_VolumeOpacityID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_VolumeOpacityID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_VolumeOpacityID, (void*)(&value));
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00015768 File Offset: 0x00013968
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x00015786 File Offset: 0x00013986
		public unsafe static int k_CookieTexID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_CookieTexID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_CookieTexID, (void*)(&value));
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00015798 File Offset: 0x00013998
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x000157B6 File Offset: 0x000139B6
		public unsafe static int k_FalloffLookupID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_FalloffLookupID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_FalloffLookupID, (void*)(&value));
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x000157C8 File Offset: 0x000139C8
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x000157E6 File Offset: 0x000139E6
		public unsafe static int k_LightPositionID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_LightPositionID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_LightPositionID, (void*)(&value));
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x000157F8 File Offset: 0x000139F8
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00015816 File Offset: 0x00013A16
		public unsafe static int k_LightInvMatrixID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_LightInvMatrixID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_LightInvMatrixID, (void*)(&value));
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00015828 File Offset: 0x00013A28
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00015846 File Offset: 0x00013A46
		public unsafe static int k_InnerRadiusMultID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_InnerRadiusMultID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_InnerRadiusMultID, (void*)(&value));
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00015858 File Offset: 0x00013A58
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x00015876 File Offset: 0x00013A76
		public unsafe static int k_OuterAngleID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_OuterAngleID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_OuterAngleID, (void*)(&value));
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00015888 File Offset: 0x00013A88
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x000158A6 File Offset: 0x00013AA6
		public unsafe static int k_InnerAngleMultID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_InnerAngleMultID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_InnerAngleMultID, (void*)(&value));
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x000158B8 File Offset: 0x00013AB8
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x000158D6 File Offset: 0x00013AD6
		public unsafe static int k_LightLookupID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_LightLookupID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_LightLookupID, (void*)(&value));
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000158E8 File Offset: 0x00013AE8
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00015906 File Offset: 0x00013B06
		public unsafe static int k_IsFullSpotlightID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_IsFullSpotlightID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_IsFullSpotlightID, (void*)(&value));
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00015918 File Offset: 0x00013B18
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00015936 File Offset: 0x00013B36
		public unsafe static int k_LightZDistanceID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_LightZDistanceID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_LightZDistanceID, (void*)(&value));
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00015948 File Offset: 0x00013B48
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00015966 File Offset: 0x00013B66
		public unsafe static int k_PointLightCookieTexID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RendererLighting.NativeFieldInfoPtr_k_PointLightCookieTexID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RendererLighting.NativeFieldInfoPtr_k_PointLightCookieTexID, (void*)(&value));
			}
		}

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeFieldInfoPtr_k_NormalsRenderingPassName;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeFieldInfoPtr_k_NormalClearColor;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeFieldInfoPtr_k_SpriteLightKeyword;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeFieldInfoPtr_k_UsePointLightCookiesKeyword;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeFieldInfoPtr_k_LightQualityFastKeyword;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeFieldInfoPtr_k_UseNormalMap;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeFieldInfoPtr_k_UseAdditiveBlendingKeyword;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeFieldInfoPtr_k_UseBlendStyleKeywords;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeFieldInfoPtr_k_BlendFactorsPropIDs;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeFieldInfoPtr_k_MaskFilterPropIDs;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeFieldInfoPtr_k_InvertedFilterPropIDs;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeFieldInfoPtr_s_RenderTextureFormatToUse;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeFieldInfoPtr_s_HasSetupRenderTextureFormatToUse;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeFieldInfoPtr_k_SrcBlendID;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeFieldInfoPtr_k_DstBlendID;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeFieldInfoPtr_k_FalloffIntensityID;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeFieldInfoPtr_k_FalloffDistanceID;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeFieldInfoPtr_k_LightColorID;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeFieldInfoPtr_k_VolumeOpacityID;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeFieldInfoPtr_k_CookieTexID;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeFieldInfoPtr_k_FalloffLookupID;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeFieldInfoPtr_k_LightPositionID;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeFieldInfoPtr_k_LightInvMatrixID;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeFieldInfoPtr_k_InnerRadiusMultID;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeFieldInfoPtr_k_OuterAngleID;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeFieldInfoPtr_k_InnerAngleMultID;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeFieldInfoPtr_k_LightLookupID;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr_k_IsFullSpotlightID;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr_k_LightZDistanceID;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeFieldInfoPtr_k_PointLightCookieTexID;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderTextureFormat_Private_Static_GraphicsFormat_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_CreateNormalMapRenderTexture_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Single_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_GetBlendStyleRenderTextureDesc_Public_Static_RenderTextureDescriptor_IRenderPass2D_RenderingData_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_CreateCameraSortingLayerRenderTexture_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Downsampling_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_EnableBlendStyle_Public_Static_Void_CommandBuffer_Int32_Boolean_0;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeMethodInfoPtr_DisableAllKeywords_Public_Static_Void_IRenderPass2D_CommandBuffer_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseRenderTextures_Public_Static_Void_IRenderPass2D_CommandBuffer_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_DrawPointLight_Public_Static_Void_CommandBuffer_Light2D_Mesh_Material_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_CanCastShadows_Private_Static_Boolean_Light2D_Int32_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_CanCastVolumetricShadows_Private_Static_Boolean_Light2D_Int32_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_ShouldRenderLight_Private_Static_Boolean_Light2D_Int32_Int32_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_RenderLightSet_Private_Static_Void_IRenderPass2D_RenderingData_Int32_CommandBuffer_Int32_RenderTargetIdentifier_List_1_Light2D_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_RenderLightVolumes_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Int32_Int32_RenderTargetIdentifier_RenderTargetIdentifier_RenderBufferStoreAction_RenderBufferStoreAction_Boolean_List_1_Light2D_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_SetShapeLightShaderGlobals_Public_Static_Void_IRenderPass2D_CommandBuffer_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_GetNormalizedInnerRadius_Private_Static_Single_Light2D_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_GetNormalizedAngle_Private_Static_Single_Single_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_GetScaledLightInvMatrix_Private_Static_Void_Light2D_byref_Matrix4x4_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_SetGeneralLightShaderGlobals_Private_Static_Void_IRenderPass2D_CommandBuffer_Light2D_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_SetPointLightShaderGlobals_Private_Static_Void_IRenderPass2D_CommandBuffer_Light2D_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr_ClearDirtyLighting_Public_Static_Void_IRenderPass2D_CommandBuffer_UInt32_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_RenderNormals_Public_Static_Void_IRenderPass2D_ScriptableRenderContext_RenderingData_DrawingSettings_FilteringSettings_RenderTargetIdentifier_CommandBuffer_LightStats_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_RenderLights_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Int32_byref_LayerBatch_byref_RenderTextureDescriptor_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_SetBlendModes_Private_Static_Void_Material_BlendMode_BlendMode_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_GetLightMaterialIndex_Private_Static_UInt32_Light2D_Boolean_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_CreateLightMaterial_Private_Static_Material_Renderer2DData_Light2D_Boolean_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_GetLightMaterial_Private_Static_Material_Renderer2DData_Light2D_Boolean_0;
	}
}
