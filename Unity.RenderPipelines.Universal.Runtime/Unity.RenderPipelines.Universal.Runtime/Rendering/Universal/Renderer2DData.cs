using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class Renderer2DData : ScriptableRendererData
	{
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x0001784C File Offset: 0x00015A4C
		public unsafe float hdrEmulationScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_hdrEmulationScale_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0001789C File Offset: 0x00015A9C
		public unsafe float lightRenderTextureScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_lightRenderTextureScale_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x000178EC File Offset: 0x00015AEC
		public unsafe Il2CppReferenceArray<Light2DBlendStyle> lightBlendStyles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_lightBlendStyles_Public_get_Il2CppReferenceArray_1_Light2DBlendStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Light2DBlendStyle>>(intPtr3) : null;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00017944 File Offset: 0x00015B44
		public unsafe bool useDepthStencilBuffer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_useDepthStencilBuffer_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00017994 File Offset: 0x00015B94
		public unsafe Texture2D fallOffLookup
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127531, RefRangeEnd = 127532, XrefRangeStart = 127531, XrefRangeEnd = 127532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_fallOffLookup_Internal_get_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x000179EC File Offset: 0x00015BEC
		public unsafe Shader shapeLightShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_shapeLightShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00017A44 File Offset: 0x00015C44
		public unsafe Shader shapeLightVolumeShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_shapeLightVolumeShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00017A9C File Offset: 0x00015C9C
		public unsafe Shader pointLightShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_pointLightShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00017AF4 File Offset: 0x00015CF4
		public unsafe Shader pointLightVolumeShader
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_pointLightVolumeShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00017B4C File Offset: 0x00015D4C
		public unsafe Shader blitShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_blitShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00017BA4 File Offset: 0x00015DA4
		public unsafe Shader samplingShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_samplingShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00017BFC File Offset: 0x00015DFC
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00017C54 File Offset: 0x00015E54
		public unsafe PostProcessData postProcessData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_postProcessData_Internal_get_PostProcessData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PostProcessData>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_set_postProcessData_Internal_set_Void_PostProcessData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00017CB0 File Offset: 0x00015EB0
		public unsafe Shader spriteShadowShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_spriteShadowShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00017D08 File Offset: 0x00015F08
		public unsafe Shader spriteUnshadowShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_spriteUnshadowShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00017D60 File Offset: 0x00015F60
		public unsafe Shader geometryUnshadowShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_geometryUnshadowShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00017DB8 File Offset: 0x00015FB8
		public unsafe Shader projectedShadowShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_projectedShadowShader_Internal_get_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00017E10 File Offset: 0x00016010
		public unsafe TransparencySortMode transparencySortMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_transparencySortMode_Internal_get_TransparencySortMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00017E60 File Offset: 0x00016060
		public unsafe Vector3 transparencySortAxis
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_transparencySortAxis_Internal_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00017EB0 File Offset: 0x000160B0
		public unsafe uint lightRenderTextureMemoryBudget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_lightRenderTextureMemoryBudget_Internal_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00017F00 File Offset: 0x00016100
		public unsafe uint shadowRenderTextureMemoryBudget
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498374, RefRangeEnd = 498375, XrefRangeStart = 498374, XrefRangeEnd = 498375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_shadowRenderTextureMemoryBudget_Internal_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00017F50 File Offset: 0x00016150
		public unsafe bool useCameraSortingLayerTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_useCameraSortingLayerTexture_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00017FA0 File Offset: 0x000161A0
		public unsafe int cameraSortingLayerTextureBound
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_cameraSortingLayerTextureBound_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00017FF0 File Offset: 0x000161F0
		public unsafe Downsampling cameraSortingLayerDownsamplingMethod
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_cameraSortingLayerDownsamplingMethod_Internal_get_Downsampling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00018040 File Offset: 0x00016240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725071, XrefRangeEnd = 725075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ScriptableRenderer Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Renderer2DData.NativeMethodInfoPtr_Create_Protected_Virtual_ScriptableRenderer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr3) : null;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000180A4 File Offset: 0x000162A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725075, XrefRangeEnd = 725102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Renderer2DData.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x000180F4 File Offset: 0x000162F4
		public unsafe Dictionary<uint, Material> lightMaterials
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_lightMaterials_Internal_get_Dictionary_2_UInt32_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<uint, Material>>(intPtr3) : null;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0001814C File Offset: 0x0001634C
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x000181A4 File Offset: 0x000163A4
		public unsafe Il2CppReferenceArray<Material> spriteSelfShadowMaterial
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_spriteSelfShadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_set_spriteSelfShadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00018200 File Offset: 0x00016400
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x00018258 File Offset: 0x00016458
		public unsafe Il2CppReferenceArray<Material> spriteUnshadowMaterial
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_spriteUnshadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_set_spriteUnshadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x000182B4 File Offset: 0x000164B4
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0001830C File Offset: 0x0001650C
		public unsafe Il2CppReferenceArray<Material> geometryUnshadowMaterial
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_geometryUnshadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_set_geometryUnshadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00018368 File Offset: 0x00016568
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x000183C0 File Offset: 0x000165C0
		public unsafe Il2CppReferenceArray<Material> projectedShadowMaterial
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_projectedShadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725102, XrefRangeEnd = 725103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_set_projectedShadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0001841C File Offset: 0x0001661C
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x00018474 File Offset: 0x00016674
		public unsafe Il2CppReferenceArray<Material> stencilOnlyShadowMaterial
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_stencilOnlyShadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_set_stencilOnlyShadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x000184D0 File Offset: 0x000166D0
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x00018520 File Offset: 0x00016720
		public unsafe bool isNormalsRenderTargetValid
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_isNormalsRenderTargetValid_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_set_isNormalsRenderTargetValid_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00018574 File Offset: 0x00016774
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x000185C4 File Offset: 0x000167C4
		public unsafe float normalsRenderTargetScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_normalsRenderTargetScale_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_set_normalsRenderTargetScale_Internal_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00018618 File Offset: 0x00016818
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x00018670 File Offset: 0x00016870
		public unsafe ILight2DCullResult lightCullResult
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_get_lightCullResult_Internal_get_ILight2DCullResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ILight2DCullResult>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725103, XrefRangeEnd = 725104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr_set_lightCullResult_Internal_set_Void_ILight2DCullResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000186CC File Offset: 0x000168CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725104, XrefRangeEnd = 725115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Renderer2DData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Renderer2DData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00018718 File Offset: 0x00016918
		// Note: this type is marked as 'beforefieldinit'.
		static Renderer2DData()
		{
			Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Renderer2DData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr);
			Renderer2DData.NativeFieldInfoPtr_m_TransparencySortMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_TransparencySortMode");
			Renderer2DData.NativeFieldInfoPtr_m_TransparencySortAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_TransparencySortAxis");
			Renderer2DData.NativeFieldInfoPtr_m_HDREmulationScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_HDREmulationScale");
			Renderer2DData.NativeFieldInfoPtr_m_LightRenderTextureScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_LightRenderTextureScale");
			Renderer2DData.NativeFieldInfoPtr_m_LightBlendStyles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_LightBlendStyles");
			Renderer2DData.NativeFieldInfoPtr_m_UseDepthStencilBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_UseDepthStencilBuffer");
			Renderer2DData.NativeFieldInfoPtr_m_UseCameraSortingLayersTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_UseCameraSortingLayersTexture");
			Renderer2DData.NativeFieldInfoPtr_m_CameraSortingLayersTextureBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_CameraSortingLayersTextureBound");
			Renderer2DData.NativeFieldInfoPtr_m_CameraSortingLayerDownsamplingMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_CameraSortingLayerDownsamplingMethod");
			Renderer2DData.NativeFieldInfoPtr_m_MaxLightRenderTextureCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_MaxLightRenderTextureCount");
			Renderer2DData.NativeFieldInfoPtr_m_MaxShadowRenderTextureCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_MaxShadowRenderTextureCount");
			Renderer2DData.NativeFieldInfoPtr_m_ShapeLightShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_ShapeLightShader");
			Renderer2DData.NativeFieldInfoPtr_m_ShapeLightVolumeShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_ShapeLightVolumeShader");
			Renderer2DData.NativeFieldInfoPtr_m_PointLightShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_PointLightShader");
			Renderer2DData.NativeFieldInfoPtr_m_PointLightVolumeShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_PointLightVolumeShader");
			Renderer2DData.NativeFieldInfoPtr_m_BlitShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_BlitShader");
			Renderer2DData.NativeFieldInfoPtr_m_SamplingShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_SamplingShader");
			Renderer2DData.NativeFieldInfoPtr_m_ProjectedShadowShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_ProjectedShadowShader");
			Renderer2DData.NativeFieldInfoPtr_m_SpriteShadowShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_SpriteShadowShader");
			Renderer2DData.NativeFieldInfoPtr_m_SpriteUnshadowShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_SpriteUnshadowShader");
			Renderer2DData.NativeFieldInfoPtr_m_GeometryUnshadowShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_GeometryUnshadowShader");
			Renderer2DData.NativeFieldInfoPtr_m_FallbackErrorShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_FallbackErrorShader");
			Renderer2DData.NativeFieldInfoPtr_m_PostProcessData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_PostProcessData");
			Renderer2DData.NativeFieldInfoPtr_m_FallOffLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "m_FallOffLookup");
			Renderer2DData.NativeFieldInfoPtr_field_Private_Dictionary_2_UInt32_Material_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "<lightMaterials>k__BackingField");
			Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "<spriteSelfShadowMaterial>k__BackingField");
			Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "<spriteUnshadowMaterial>k__BackingField");
			Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "<geometryUnshadowMaterial>k__BackingField");
			Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "<projectedShadowMaterial>k__BackingField");
			Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "<stencilOnlyShadowMaterial>k__BackingField");
			Renderer2DData.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "<isNormalsRenderTargetValid>k__BackingField");
			Renderer2DData.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "<normalsRenderTargetScale>k__BackingField");
			Renderer2DData.NativeFieldInfoPtr_normalsRenderTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "normalsRenderTarget");
			Renderer2DData.NativeFieldInfoPtr_shadowsRenderTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "shadowsRenderTarget");
			Renderer2DData.NativeFieldInfoPtr_cameraSortingLayerRenderTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "cameraSortingLayerRenderTarget");
			Renderer2DData.NativeFieldInfoPtr_field_Private_ILight2DCullResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, "<lightCullResult>k__BackingField");
			Renderer2DData.NativeMethodInfoPtr_get_hdrEmulationScale_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663791);
			Renderer2DData.NativeMethodInfoPtr_get_lightRenderTextureScale_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663792);
			Renderer2DData.NativeMethodInfoPtr_get_lightBlendStyles_Public_get_Il2CppReferenceArray_1_Light2DBlendStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663793);
			Renderer2DData.NativeMethodInfoPtr_get_useDepthStencilBuffer_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663794);
			Renderer2DData.NativeMethodInfoPtr_get_fallOffLookup_Internal_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663795);
			Renderer2DData.NativeMethodInfoPtr_get_shapeLightShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663796);
			Renderer2DData.NativeMethodInfoPtr_get_shapeLightVolumeShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663797);
			Renderer2DData.NativeMethodInfoPtr_get_pointLightShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663798);
			Renderer2DData.NativeMethodInfoPtr_get_pointLightVolumeShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663799);
			Renderer2DData.NativeMethodInfoPtr_get_blitShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663800);
			Renderer2DData.NativeMethodInfoPtr_get_samplingShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663801);
			Renderer2DData.NativeMethodInfoPtr_get_postProcessData_Internal_get_PostProcessData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663802);
			Renderer2DData.NativeMethodInfoPtr_set_postProcessData_Internal_set_Void_PostProcessData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663803);
			Renderer2DData.NativeMethodInfoPtr_get_spriteShadowShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663804);
			Renderer2DData.NativeMethodInfoPtr_get_spriteUnshadowShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663805);
			Renderer2DData.NativeMethodInfoPtr_get_geometryUnshadowShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663806);
			Renderer2DData.NativeMethodInfoPtr_get_projectedShadowShader_Internal_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663807);
			Renderer2DData.NativeMethodInfoPtr_get_transparencySortMode_Internal_get_TransparencySortMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663808);
			Renderer2DData.NativeMethodInfoPtr_get_transparencySortAxis_Internal_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663809);
			Renderer2DData.NativeMethodInfoPtr_get_lightRenderTextureMemoryBudget_Internal_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663810);
			Renderer2DData.NativeMethodInfoPtr_get_shadowRenderTextureMemoryBudget_Internal_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663811);
			Renderer2DData.NativeMethodInfoPtr_get_useCameraSortingLayerTexture_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663812);
			Renderer2DData.NativeMethodInfoPtr_get_cameraSortingLayerTextureBound_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663813);
			Renderer2DData.NativeMethodInfoPtr_get_cameraSortingLayerDownsamplingMethod_Internal_get_Downsampling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663814);
			Renderer2DData.NativeMethodInfoPtr_Create_Protected_Virtual_ScriptableRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663815);
			Renderer2DData.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663816);
			Renderer2DData.NativeMethodInfoPtr_get_lightMaterials_Internal_get_Dictionary_2_UInt32_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663817);
			Renderer2DData.NativeMethodInfoPtr_get_spriteSelfShadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663818);
			Renderer2DData.NativeMethodInfoPtr_set_spriteSelfShadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663819);
			Renderer2DData.NativeMethodInfoPtr_get_spriteUnshadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663820);
			Renderer2DData.NativeMethodInfoPtr_set_spriteUnshadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663821);
			Renderer2DData.NativeMethodInfoPtr_get_geometryUnshadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663822);
			Renderer2DData.NativeMethodInfoPtr_set_geometryUnshadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663823);
			Renderer2DData.NativeMethodInfoPtr_get_projectedShadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663824);
			Renderer2DData.NativeMethodInfoPtr_set_projectedShadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663825);
			Renderer2DData.NativeMethodInfoPtr_get_stencilOnlyShadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663826);
			Renderer2DData.NativeMethodInfoPtr_set_stencilOnlyShadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663827);
			Renderer2DData.NativeMethodInfoPtr_get_isNormalsRenderTargetValid_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663828);
			Renderer2DData.NativeMethodInfoPtr_set_isNormalsRenderTargetValid_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663829);
			Renderer2DData.NativeMethodInfoPtr_get_normalsRenderTargetScale_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663830);
			Renderer2DData.NativeMethodInfoPtr_set_normalsRenderTargetScale_Internal_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663831);
			Renderer2DData.NativeMethodInfoPtr_get_lightCullResult_Internal_get_ILight2DCullResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663832);
			Renderer2DData.NativeMethodInfoPtr_set_lightCullResult_Internal_set_Void_ILight2DCullResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663833);
			Renderer2DData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Renderer2DData>.NativeClassPtr, 100663834);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00018D88 File Offset: 0x00016F88
		public Renderer2DData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00018D94 File Offset: 0x00016F94
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00018DBC File Offset: 0x00016FBC
		public unsafe TransparencySortMode m_TransparencySortMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_TransparencySortMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_TransparencySortMode)) = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00018DE0 File Offset: 0x00016FE0
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x00018E08 File Offset: 0x00017008
		public unsafe Vector3 m_TransparencySortAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_TransparencySortAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_TransparencySortAxis)) = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00018E2C File Offset: 0x0001702C
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x00018E54 File Offset: 0x00017054
		public unsafe float m_HDREmulationScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_HDREmulationScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_HDREmulationScale)) = value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00018E78 File Offset: 0x00017078
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x00018EA0 File Offset: 0x000170A0
		public unsafe float m_LightRenderTextureScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_LightRenderTextureScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_LightRenderTextureScale)) = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x00018EC4 File Offset: 0x000170C4
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x00018EF8 File Offset: 0x000170F8
		public unsafe Il2CppReferenceArray<Light2DBlendStyle> m_LightBlendStyles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_LightBlendStyles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Light2DBlendStyle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_LightBlendStyles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00018F20 File Offset: 0x00017120
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x00018F48 File Offset: 0x00017148
		public unsafe bool m_UseDepthStencilBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_UseDepthStencilBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_UseDepthStencilBuffer)) = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00018F6C File Offset: 0x0001716C
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x00018F94 File Offset: 0x00017194
		public unsafe bool m_UseCameraSortingLayersTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_UseCameraSortingLayersTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_UseCameraSortingLayersTexture)) = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x00018FB8 File Offset: 0x000171B8
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x00018FE0 File Offset: 0x000171E0
		public unsafe int m_CameraSortingLayersTextureBound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_CameraSortingLayersTextureBound);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_CameraSortingLayersTextureBound)) = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x00019004 File Offset: 0x00017204
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x0001902C File Offset: 0x0001722C
		public unsafe Downsampling m_CameraSortingLayerDownsamplingMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_CameraSortingLayerDownsamplingMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_CameraSortingLayerDownsamplingMethod)) = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00019050 File Offset: 0x00017250
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x00019078 File Offset: 0x00017278
		public unsafe uint m_MaxLightRenderTextureCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_MaxLightRenderTextureCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_MaxLightRenderTextureCount)) = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0001909C File Offset: 0x0001729C
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x000190C4 File Offset: 0x000172C4
		public unsafe uint m_MaxShadowRenderTextureCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_MaxShadowRenderTextureCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_MaxShadowRenderTextureCount)) = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x000190E8 File Offset: 0x000172E8
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0001911C File Offset: 0x0001731C
		public unsafe Shader m_ShapeLightShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_ShapeLightShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_ShapeLightShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00019144 File Offset: 0x00017344
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x00019178 File Offset: 0x00017378
		public unsafe Shader m_ShapeLightVolumeShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_ShapeLightVolumeShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_ShapeLightVolumeShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x000191A0 File Offset: 0x000173A0
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x000191D4 File Offset: 0x000173D4
		public unsafe Shader m_PointLightShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_PointLightShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_PointLightShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x000191FC File Offset: 0x000173FC
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x00019230 File Offset: 0x00017430
		public unsafe Shader m_PointLightVolumeShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_PointLightVolumeShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_PointLightVolumeShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00019258 File Offset: 0x00017458
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x0001928C File Offset: 0x0001748C
		public unsafe Shader m_BlitShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_BlitShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_BlitShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x000192B4 File Offset: 0x000174B4
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x000192E8 File Offset: 0x000174E8
		public unsafe Shader m_SamplingShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_SamplingShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_SamplingShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00019310 File Offset: 0x00017510
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00019344 File Offset: 0x00017544
		public unsafe Shader m_ProjectedShadowShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_ProjectedShadowShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_ProjectedShadowShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001936C File Offset: 0x0001756C
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x000193A0 File Offset: 0x000175A0
		public unsafe Shader m_SpriteShadowShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_SpriteShadowShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_SpriteShadowShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x000193C8 File Offset: 0x000175C8
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x000193FC File Offset: 0x000175FC
		public unsafe Shader m_SpriteUnshadowShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_SpriteUnshadowShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_SpriteUnshadowShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00019424 File Offset: 0x00017624
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00019458 File Offset: 0x00017658
		public unsafe Shader m_GeometryUnshadowShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_GeometryUnshadowShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_GeometryUnshadowShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00019480 File Offset: 0x00017680
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x000194B4 File Offset: 0x000176B4
		public unsafe Shader m_FallbackErrorShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_FallbackErrorShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_FallbackErrorShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x000194DC File Offset: 0x000176DC
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x00019510 File Offset: 0x00017710
		public unsafe PostProcessData m_PostProcessData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_PostProcessData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_PostProcessData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00019538 File Offset: 0x00017738
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x0001956C File Offset: 0x0001776C
		public unsafe Texture2D m_FallOffLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_FallOffLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_m_FallOffLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00019594 File Offset: 0x00017794
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x000195C8 File Offset: 0x000177C8
		public unsafe Dictionary<uint, Material> field_Private_Dictionary_2_UInt32_Material_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Dictionary_2_UInt32_Material_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<uint, Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Dictionary_2_UInt32_Material_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x000195F0 File Offset: 0x000177F0
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00019624 File Offset: 0x00017824
		public unsafe Il2CppReferenceArray<Material> field_Private_Il2CppReferenceArray_1_Material_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0001964C File Offset: 0x0001784C
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00019680 File Offset: 0x00017880
		public unsafe Il2CppReferenceArray<Material> field_Private_Il2CppReferenceArray_1_Material_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x000196A8 File Offset: 0x000178A8
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x000196DC File Offset: 0x000178DC
		public unsafe Il2CppReferenceArray<Material> field_Private_Il2CppReferenceArray_1_Material_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00019704 File Offset: 0x00017904
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x00019738 File Offset: 0x00017938
		public unsafe Il2CppReferenceArray<Material> field_Private_Il2CppReferenceArray_1_Material_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00019760 File Offset: 0x00017960
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00019794 File Offset: 0x00017994
		public unsafe Il2CppReferenceArray<Material> field_Private_Il2CppReferenceArray_1_Material_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_4);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_4), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x000197BC File Offset: 0x000179BC
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x000197E4 File Offset: 0x000179E4
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00019808 File Offset: 0x00017A08
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00019830 File Offset: 0x00017A30
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00019854 File Offset: 0x00017A54
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0001987C File Offset: 0x00017A7C
		public unsafe RenderTargetHandle normalsRenderTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_normalsRenderTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_normalsRenderTarget)) = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x000198A0 File Offset: 0x00017AA0
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x000198C8 File Offset: 0x00017AC8
		public unsafe RenderTargetHandle shadowsRenderTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_shadowsRenderTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_shadowsRenderTarget)) = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x000198EC File Offset: 0x00017AEC
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00019914 File Offset: 0x00017B14
		public unsafe RenderTargetHandle cameraSortingLayerRenderTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_cameraSortingLayerRenderTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_cameraSortingLayerRenderTarget)) = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00019938 File Offset: 0x00017B38
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0001996C File Offset: 0x00017B6C
		public unsafe ILight2DCullResult field_Private_ILight2DCullResult_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_ILight2DCullResult_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILight2DCullResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Renderer2DData.NativeFieldInfoPtr_field_Private_ILight2DCullResult_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeFieldInfoPtr_m_TransparencySortMode;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeFieldInfoPtr_m_TransparencySortAxis;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeFieldInfoPtr_m_HDREmulationScale;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeFieldInfoPtr_m_LightRenderTextureScale;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeFieldInfoPtr_m_LightBlendStyles;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeFieldInfoPtr_m_UseDepthStencilBuffer;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeFieldInfoPtr_m_UseCameraSortingLayersTexture;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraSortingLayersTextureBound;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraSortingLayerDownsamplingMethod;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxLightRenderTextureCount;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxShadowRenderTextureCount;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeFieldInfoPtr_m_ShapeLightShader;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeFieldInfoPtr_m_ShapeLightVolumeShader;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeFieldInfoPtr_m_PointLightShader;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeFieldInfoPtr_m_PointLightVolumeShader;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeFieldInfoPtr_m_BlitShader;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeFieldInfoPtr_m_SamplingShader;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeFieldInfoPtr_m_ProjectedShadowShader;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteShadowShader;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteUnshadowShader;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeFieldInfoPtr_m_GeometryUnshadowShader;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeFieldInfoPtr_m_FallbackErrorShader;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeFieldInfoPtr_m_PostProcessData;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeFieldInfoPtr_m_FallOffLookup;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_UInt32_Material_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_1;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_2;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_3;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Material_4;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeFieldInfoPtr_normalsRenderTarget;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeFieldInfoPtr_shadowsRenderTarget;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeFieldInfoPtr_cameraSortingLayerRenderTarget;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ILight2DCullResult_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_get_hdrEmulationScale_Public_get_Single_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_get_lightRenderTextureScale_Internal_get_Single_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_get_lightBlendStyles_Public_get_Il2CppReferenceArray_1_Light2DBlendStyle_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_get_useDepthStencilBuffer_Internal_get_Boolean_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_get_fallOffLookup_Internal_get_Texture2D_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_get_shapeLightShader_Internal_get_Shader_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_get_shapeLightVolumeShader_Internal_get_Shader_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_get_pointLightShader_Internal_get_Shader_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_get_pointLightVolumeShader_Internal_get_Shader_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_get_blitShader_Internal_get_Shader_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_get_samplingShader_Internal_get_Shader_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_get_postProcessData_Internal_get_PostProcessData_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_set_postProcessData_Internal_set_Void_PostProcessData_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_get_spriteShadowShader_Internal_get_Shader_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_get_spriteUnshadowShader_Internal_get_Shader_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_get_geometryUnshadowShader_Internal_get_Shader_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_get_projectedShadowShader_Internal_get_Shader_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_get_transparencySortMode_Internal_get_TransparencySortMode_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_get_transparencySortAxis_Internal_get_Vector3_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_get_lightRenderTextureMemoryBudget_Internal_get_UInt32_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowRenderTextureMemoryBudget_Internal_get_UInt32_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_get_useCameraSortingLayerTexture_Internal_get_Boolean_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraSortingLayerTextureBound_Internal_get_Int32_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraSortingLayerDownsamplingMethod_Internal_get_Downsampling_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_Create_Protected_Virtual_ScriptableRenderer_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_get_lightMaterials_Internal_get_Dictionary_2_UInt32_Material_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_get_spriteSelfShadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_set_spriteSelfShadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_get_spriteUnshadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr_set_spriteUnshadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_get_geometryUnshadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_set_geometryUnshadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_get_projectedShadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_set_projectedShadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilOnlyShadowMaterial_Internal_get_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilOnlyShadowMaterial_Internal_set_Void_Il2CppReferenceArray_1_Material_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_get_isNormalsRenderTargetValid_Internal_get_Boolean_0;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeMethodInfoPtr_set_isNormalsRenderTargetValid_Internal_set_Void_Boolean_0;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr_get_normalsRenderTargetScale_Internal_get_Single_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr_set_normalsRenderTargetScale_Internal_set_Void_Single_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeMethodInfoPtr_get_lightCullResult_Internal_get_ILight2DCullResult_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_set_lightCullResult_Internal_set_Void_ILight2DCullResult_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200004B RID: 75
		public enum Renderer2DDefaultMaterialType
		{
			// Token: 0x040003E7 RID: 999
			Lit,
			// Token: 0x040003E8 RID: 1000
			Unlit,
			// Token: 0x040003E9 RID: 1001
			Custom
		}
	}
}
