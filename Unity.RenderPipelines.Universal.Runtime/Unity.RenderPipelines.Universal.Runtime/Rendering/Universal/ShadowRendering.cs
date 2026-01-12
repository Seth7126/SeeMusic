using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000051 RID: 81
	public static class ShadowRendering : Object
	{
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0001B504 File Offset: 0x00019704
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x0001B548 File Offset: 0x00019748
		public unsafe static uint maxTextureCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725404, XrefRangeEnd = 725408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_get_maxTextureCount_Public_Static_get_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725408, XrefRangeEnd = 725412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_set_maxTextureCount_Private_Static_set_Void_UInt32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001B590 File Offset: 0x00019790
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 725456, RefRangeEnd = 725457, XrefRangeStart = 725412, XrefRangeEnd = 725456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeBudget(uint maxTextureCount)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxTextureCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_InitializeBudget_Public_Static_Void_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001B5D8 File Offset: 0x000197D8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 725472, RefRangeEnd = 725482, XrefRangeStart = 725457, XrefRangeEnd = 725472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Material> CreateMaterials(Shader shader, int pass = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_CreateMaterials_Private_Static_Il2CppReferenceArray_1_Material_Shader_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0001B64C File Offset: 0x0001984C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725482, XrefRangeEnd = 725492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetProjectedShadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_GetProjectedShadowMaterial_Private_Static_Material_Renderer2DData_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001B6C0 File Offset: 0x000198C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725492, XrefRangeEnd = 725502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetStencilOnlyShadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_GetStencilOnlyShadowMaterial_Private_Static_Material_Renderer2DData_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001B734 File Offset: 0x00019934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725502, XrefRangeEnd = 725512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetSpriteSelfShadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_GetSpriteSelfShadowMaterial_Private_Static_Material_Renderer2DData_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0001B7A8 File Offset: 0x000199A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725512, XrefRangeEnd = 725522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetSpriteUnshadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_GetSpriteUnshadowMaterial_Private_Static_Material_Renderer2DData_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0001B81C File Offset: 0x00019A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725522, XrefRangeEnd = 725532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetGeometryUnshadowMaterial(this Renderer2DData rendererData, int colorIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_GetGeometryUnshadowMaterial_Private_Static_Material_Renderer2DData_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001B890 File Offset: 0x00019A90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 725548, RefRangeEnd = 725549, XrefRangeStart = 725532, XrefRangeEnd = 725548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateShadowRenderTexture(IRenderPass2D pass, RenderingData renderingData, CommandBuffer cmdBuffer, int shadowIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmdBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_CreateShadowRenderTexture_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001B924 File Offset: 0x00019B24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 725569, RefRangeEnd = 725571, XrefRangeStart = 725549, XrefRangeEnd = 725569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PrerenderShadows(IRenderPass2D pass, RenderingData renderingData, CommandBuffer cmdBuffer, int layerToRender, Light2D light, int shadowIndex, float shadowIntensity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmdBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerToRender;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(light);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowIndex;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowIntensity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_PrerenderShadows_Public_Static_Boolean_IRenderPass2D_RenderingData_CommandBuffer_Int32_Light2D_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001BA04 File Offset: 0x00019C04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 725586, RefRangeEnd = 725588, XrefRangeStart = 725571, XrefRangeEnd = 725586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetGlobalShadowTexture(CommandBuffer cmdBuffer, Light2D light, int shadowIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmdBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(light);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_SetGlobalShadowTexture_Public_Static_Void_CommandBuffer_Light2D_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001BA7C File Offset: 0x00019C7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 725596, RefRangeEnd = 725598, XrefRangeStart = 725588, XrefRangeEnd = 725596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableGlobalShadowTexture(CommandBuffer cmdBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmdBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_DisableGlobalShadowTexture_Public_Static_Void_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001BAC8 File Offset: 0x00019CC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725598, XrefRangeEnd = 725610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateShadowRenderTexture(IRenderPass2D pass, RenderTargetHandle rtHandle, RenderingData renderingData, CommandBuffer cmdBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rtHandle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmdBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_CreateShadowRenderTexture_Private_Static_Void_IRenderPass2D_RenderTargetHandle_RenderingData_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001BB5C File Offset: 0x00019D5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 725618, RefRangeEnd = 725620, XrefRangeStart = 725610, XrefRangeEnd = 725618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseShadowRenderTexture(CommandBuffer cmdBuffer, int shadowIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmdBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_ReleaseShadowRenderTexture_Public_Static_Void_CommandBuffer_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001BBBC File Offset: 0x00019DBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 725629, RefRangeEnd = 725631, XrefRangeStart = 725620, XrefRangeEnd = 725629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetShadowProjectionGlobals(CommandBuffer cmdBuffer, ShadowCaster2D shadowCaster)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmdBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shadowCaster);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_SetShadowProjectionGlobals_Public_Static_Void_CommandBuffer_ShadowCaster2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001BC20 File Offset: 0x00019E20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 725799, RefRangeEnd = 725801, XrefRangeStart = 725631, XrefRangeEnd = 725799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RenderShadows(IRenderPass2D pass, RenderingData renderingData, CommandBuffer cmdBuffer, int layerToRender, Light2D light, float shadowIntensity, RenderTargetIdentifier renderTexture, int colorBit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmdBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerToRender;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(light);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowIntensity;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderTexture;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowRendering.NativeMethodInfoPtr_RenderShadows_Public_Static_Boolean_IRenderPass2D_RenderingData_CommandBuffer_Int32_Light2D_Single_RenderTargetIdentifier_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001BD14 File Offset: 0x00019F14
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowRendering()
		{
			Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShadowRendering");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr);
			ShadowRendering.NativeFieldInfoPtr_k_LightPosID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_LightPosID");
			ShadowRendering.NativeFieldInfoPtr_k_SelfShadowingID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_SelfShadowingID");
			ShadowRendering.NativeFieldInfoPtr_k_ShadowStencilGroupID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_ShadowStencilGroupID");
			ShadowRendering.NativeFieldInfoPtr_k_ShadowIntensityID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_ShadowIntensityID");
			ShadowRendering.NativeFieldInfoPtr_k_ShadowVolumeIntensityID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_ShadowVolumeIntensityID");
			ShadowRendering.NativeFieldInfoPtr_k_ShadowRadiusID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_ShadowRadiusID");
			ShadowRendering.NativeFieldInfoPtr_k_ShadowColorMaskID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_ShadowColorMaskID");
			ShadowRendering.NativeFieldInfoPtr_k_ShadowModelMatrixID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_ShadowModelMatrixID");
			ShadowRendering.NativeFieldInfoPtr_k_ShadowModelInvMatrixID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_ShadowModelInvMatrixID");
			ShadowRendering.NativeFieldInfoPtr_k_ShadowModelScaleID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_ShadowModelScaleID");
			ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "m_ProfilingSamplerShadows");
			ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "m_ProfilingSamplerShadowsA");
			ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "m_ProfilingSamplerShadowsR");
			ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "m_ProfilingSamplerShadowsG");
			ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "m_ProfilingSamplerShadowsB");
			ShadowRendering.NativeFieldInfoPtr_m_RenderTargets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "m_RenderTargets");
			ShadowRendering.NativeFieldInfoPtr_m_LightInputTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "m_LightInputTextures");
			ShadowRendering.NativeFieldInfoPtr_k_ColorLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "k_ColorLookup");
			ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowColorsLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "m_ProfilingSamplerShadowColorsLookup");
			ShadowRendering.NativeFieldInfoPtr_field_Private_Static_UInt32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, "<maxTextureCount>k__BackingField");
			ShadowRendering.NativeMethodInfoPtr_get_maxTextureCount_Public_Static_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663876);
			ShadowRendering.NativeMethodInfoPtr_set_maxTextureCount_Private_Static_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663877);
			ShadowRendering.NativeMethodInfoPtr_InitializeBudget_Public_Static_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663878);
			ShadowRendering.NativeMethodInfoPtr_CreateMaterials_Private_Static_Il2CppReferenceArray_1_Material_Shader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663879);
			ShadowRendering.NativeMethodInfoPtr_GetProjectedShadowMaterial_Private_Static_Material_Renderer2DData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663880);
			ShadowRendering.NativeMethodInfoPtr_GetStencilOnlyShadowMaterial_Private_Static_Material_Renderer2DData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663881);
			ShadowRendering.NativeMethodInfoPtr_GetSpriteSelfShadowMaterial_Private_Static_Material_Renderer2DData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663882);
			ShadowRendering.NativeMethodInfoPtr_GetSpriteUnshadowMaterial_Private_Static_Material_Renderer2DData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663883);
			ShadowRendering.NativeMethodInfoPtr_GetGeometryUnshadowMaterial_Private_Static_Material_Renderer2DData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663884);
			ShadowRendering.NativeMethodInfoPtr_CreateShadowRenderTexture_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663885);
			ShadowRendering.NativeMethodInfoPtr_PrerenderShadows_Public_Static_Boolean_IRenderPass2D_RenderingData_CommandBuffer_Int32_Light2D_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663886);
			ShadowRendering.NativeMethodInfoPtr_SetGlobalShadowTexture_Public_Static_Void_CommandBuffer_Light2D_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663887);
			ShadowRendering.NativeMethodInfoPtr_DisableGlobalShadowTexture_Public_Static_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663888);
			ShadowRendering.NativeMethodInfoPtr_CreateShadowRenderTexture_Private_Static_Void_IRenderPass2D_RenderTargetHandle_RenderingData_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663889);
			ShadowRendering.NativeMethodInfoPtr_ReleaseShadowRenderTexture_Public_Static_Void_CommandBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663890);
			ShadowRendering.NativeMethodInfoPtr_SetShadowProjectionGlobals_Public_Static_Void_CommandBuffer_ShadowCaster2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663891);
			ShadowRendering.NativeMethodInfoPtr_RenderShadows_Public_Static_Boolean_IRenderPass2D_RenderingData_CommandBuffer_Int32_Light2D_Single_RenderTargetIdentifier_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowRendering>.NativeClassPtr, 100663892);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ShadowRendering(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0001C028 File Offset: 0x0001A228
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x0001C046 File Offset: 0x0001A246
		public unsafe static int k_LightPosID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_LightPosID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_LightPosID, (void*)(&value));
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0001C058 File Offset: 0x0001A258
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001C076 File Offset: 0x0001A276
		public unsafe static int k_SelfShadowingID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_SelfShadowingID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_SelfShadowingID, (void*)(&value));
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x0001C088 File Offset: 0x0001A288
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x0001C0A6 File Offset: 0x0001A2A6
		public unsafe static int k_ShadowStencilGroupID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowStencilGroupID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowStencilGroupID, (void*)(&value));
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0001C0B8 File Offset: 0x0001A2B8
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x0001C0D6 File Offset: 0x0001A2D6
		public unsafe static int k_ShadowIntensityID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowIntensityID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowIntensityID, (void*)(&value));
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0001C0E8 File Offset: 0x0001A2E8
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x0001C106 File Offset: 0x0001A306
		public unsafe static int k_ShadowVolumeIntensityID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowVolumeIntensityID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowVolumeIntensityID, (void*)(&value));
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0001C118 File Offset: 0x0001A318
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x0001C136 File Offset: 0x0001A336
		public unsafe static int k_ShadowRadiusID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowRadiusID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowRadiusID, (void*)(&value));
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x0001C148 File Offset: 0x0001A348
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x0001C166 File Offset: 0x0001A366
		public unsafe static int k_ShadowColorMaskID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowColorMaskID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowColorMaskID, (void*)(&value));
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0001C178 File Offset: 0x0001A378
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x0001C196 File Offset: 0x0001A396
		public unsafe static int k_ShadowModelMatrixID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowModelMatrixID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowModelMatrixID, (void*)(&value));
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0001C1A8 File Offset: 0x0001A3A8
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x0001C1C6 File Offset: 0x0001A3C6
		public unsafe static int k_ShadowModelInvMatrixID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowModelInvMatrixID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowModelInvMatrixID, (void*)(&value));
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0001C1D8 File Offset: 0x0001A3D8
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x0001C1F6 File Offset: 0x0001A3F6
		public unsafe static int k_ShadowModelScaleID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowModelScaleID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_ShadowModelScaleID, (void*)(&value));
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0001C208 File Offset: 0x0001A408
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x0001C233 File Offset: 0x0001A433
		public unsafe static ProfilingSampler m_ProfilingSamplerShadows
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadows, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadows, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0001C248 File Offset: 0x0001A448
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x0001C273 File Offset: 0x0001A473
		public unsafe static ProfilingSampler m_ProfilingSamplerShadowsA
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsA, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsA, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001C288 File Offset: 0x0001A488
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x0001C2B3 File Offset: 0x0001A4B3
		public unsafe static ProfilingSampler m_ProfilingSamplerShadowsR
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsR, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsR, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001C2C8 File Offset: 0x0001A4C8
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x0001C2F3 File Offset: 0x0001A4F3
		public unsafe static ProfilingSampler m_ProfilingSamplerShadowsG
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsG, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsG, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001C308 File Offset: 0x0001A508
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x0001C333 File Offset: 0x0001A533
		public unsafe static ProfilingSampler m_ProfilingSamplerShadowsB
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsB, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowsB, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001C348 File Offset: 0x0001A548
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x0001C373 File Offset: 0x0001A573
		public unsafe static Il2CppStructArray<RenderTargetHandle> m_RenderTargets
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_m_RenderTargets, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetHandle>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_m_RenderTargets, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001C388 File Offset: 0x0001A588
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x0001C3B3 File Offset: 0x0001A5B3
		public unsafe static Il2CppStructArray<RenderTargetIdentifier> m_LightInputTextures
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_m_LightInputTextures, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_m_LightInputTextures, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0001C3C8 File Offset: 0x0001A5C8
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001C3F3 File Offset: 0x0001A5F3
		public unsafe static Il2CppStructArray<Color> k_ColorLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_k_ColorLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_k_ColorLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0001C408 File Offset: 0x0001A608
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0001C433 File Offset: 0x0001A633
		public unsafe static Il2CppReferenceArray<ProfilingSampler> m_ProfilingSamplerShadowColorsLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowColorsLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ProfilingSampler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_m_ProfilingSamplerShadowColorsLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0001C448 File Offset: 0x0001A648
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x0001C466 File Offset: 0x0001A666
		public unsafe static uint field_Private_Static_UInt32_0
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ShadowRendering.NativeFieldInfoPtr_field_Private_Static_UInt32_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowRendering.NativeFieldInfoPtr_field_Private_Static_UInt32_0, (void*)(&value));
			}
		}

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeFieldInfoPtr_k_LightPosID;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeFieldInfoPtr_k_SelfShadowingID;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowStencilGroupID;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowIntensityID;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowVolumeIntensityID;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowRadiusID;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowColorMaskID;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowModelMatrixID;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowModelInvMatrixID;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowModelScaleID;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerShadows;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerShadowsA;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerShadowsR;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerShadowsG;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerShadowsB;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderTargets;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeFieldInfoPtr_m_LightInputTextures;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeFieldInfoPtr_k_ColorLookup;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerShadowColorsLookup;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_UInt32_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_get_maxTextureCount_Public_Static_get_UInt32_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_set_maxTextureCount_Private_Static_set_Void_UInt32_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_InitializeBudget_Public_Static_Void_UInt32_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_CreateMaterials_Private_Static_Il2CppReferenceArray_1_Material_Shader_Int32_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_GetProjectedShadowMaterial_Private_Static_Material_Renderer2DData_Int32_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_GetStencilOnlyShadowMaterial_Private_Static_Material_Renderer2DData_Int32_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteSelfShadowMaterial_Private_Static_Material_Renderer2DData_Int32_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteUnshadowMaterial_Private_Static_Material_Renderer2DData_Int32_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_GetGeometryUnshadowMaterial_Private_Static_Material_Renderer2DData_Int32_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_CreateShadowRenderTexture_Public_Static_Void_IRenderPass2D_RenderingData_CommandBuffer_Int32_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_PrerenderShadows_Public_Static_Boolean_IRenderPass2D_RenderingData_CommandBuffer_Int32_Light2D_Int32_Single_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalShadowTexture_Public_Static_Void_CommandBuffer_Light2D_Int32_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_DisableGlobalShadowTexture_Public_Static_Void_CommandBuffer_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_CreateShadowRenderTexture_Private_Static_Void_IRenderPass2D_RenderTargetHandle_RenderingData_CommandBuffer_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseShadowRenderTexture_Public_Static_Void_CommandBuffer_Int32_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_SetShadowProjectionGlobals_Public_Static_Void_CommandBuffer_ShadowCaster2D_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_RenderShadows_Public_Static_Boolean_IRenderPass2D_RenderingData_CommandBuffer_Int32_Light2D_Single_RenderTargetIdentifier_Int32_0;
	}
}
