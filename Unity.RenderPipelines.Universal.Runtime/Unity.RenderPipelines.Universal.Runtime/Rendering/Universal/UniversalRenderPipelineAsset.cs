using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000069 RID: 105
	public class UniversalRenderPipelineAsset : RenderPipelineAsset
	{
		// Token: 0x060005FF RID: 1535 RVA: 0x0001DD68 File Offset: 0x0001BF68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726197, XrefRangeEnd = 726198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptableRendererData LoadBuiltinRendererData(RendererType type = RendererType.UniversalRenderer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_LoadBuiltinRendererData_Public_ScriptableRendererData_RendererType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRendererData>(intPtr3) : null;
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001DDD0 File Offset: 0x0001BFD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726198, XrefRangeEnd = 726214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override RenderPipeline CreatePipeline()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_CreatePipeline_Protected_Virtual_RenderPipeline_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderPipeline>(intPtr3) : null;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001DE34 File Offset: 0x0001C034
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 726217, RefRangeEnd = 726221, XrefRangeStart = 726214, XrefRangeEnd = 726217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyRenderers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_DestroyRenderers_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001DE78 File Offset: 0x0001C078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726221, XrefRangeEnd = 726223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyRenderer(ref ScriptableRenderer renderer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_DestroyRenderer_Private_Void_byref_ScriptableRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				renderer = ((intPtr4 == 0) ? null : new ScriptableRenderer(intPtr4));
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001DEF4 File Offset: 0x0001C0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726223, XrefRangeEnd = 726225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_OnValidate_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001DF44 File Offset: 0x0001C144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726225, XrefRangeEnd = 726227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001DF94 File Offset: 0x0001C194
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 726240, RefRangeEnd = 726242, XrefRangeStart = 726227, XrefRangeEnd = 726240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateRenderers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_CreateRenderers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001DFD8 File Offset: 0x0001C1D8
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material GetMaterial(DefaultMaterialType materialType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref materialType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_GetMaterial_Private_Material_DefaultMaterialType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0001E040 File Offset: 0x0001C240
		public unsafe ScriptableRenderer scriptableRenderer
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 726257, RefRangeEnd = 726259, XrefRangeStart = 726242, XrefRangeEnd = 726257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_scriptableRenderer_Public_get_ScriptableRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr3) : null;
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001E098 File Offset: 0x0001C298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 726281, RefRangeEnd = 726282, XrefRangeStart = 726259, XrefRangeEnd = 726281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptableRenderer GetRenderer(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_GetRenderer_Public_ScriptableRenderer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr3) : null;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0001E100 File Offset: 0x0001C300
		public unsafe ScriptableRendererData scriptableRendererData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726282, XrefRangeEnd = 726286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_scriptableRendererData_Internal_get_ScriptableRendererData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRendererData>(intPtr3) : null;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0001E158 File Offset: 0x0001C358
		public unsafe GraphicsFormat additionalLightsCookieFormat
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 726314, RefRangeEnd = 726317, XrefRangeStart = 726286, XrefRangeEnd = 726314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsCookieFormat_Internal_get_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x0001E1A8 File Offset: 0x0001C3A8
		public unsafe Vector2Int additionalLightsCookieResolution
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 726317, RefRangeEnd = 726320, XrefRangeStart = 726317, XrefRangeEnd = 726317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsCookieResolution_Internal_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0001E1F8 File Offset: 0x0001C3F8
		public unsafe Il2CppStructArray<int> rendererIndexList
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726320, XrefRangeEnd = 726324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_rendererIndexList_Internal_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0001E250 File Offset: 0x0001C450
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0001E2A0 File Offset: 0x0001C4A0
		public unsafe bool supportsCameraDepthTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsCameraDepthTexture_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsCameraDepthTexture_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0001E2F4 File Offset: 0x0001C4F4
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x0001E344 File Offset: 0x0001C544
		public unsafe bool supportsCameraOpaqueTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsCameraOpaqueTexture_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsCameraOpaqueTexture_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001E398 File Offset: 0x0001C598
		public unsafe Downsampling opaqueDownsampling
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_opaqueDownsampling_Public_get_Downsampling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0001E3E8 File Offset: 0x0001C5E8
		public unsafe bool supportsTerrainHoles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsTerrainHoles_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001E438 File Offset: 0x0001C638
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0001E488 File Offset: 0x0001C688
		public unsafe StoreActionsOptimization storeActionsOptimization
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_storeActionsOptimization_Public_get_StoreActionsOptimization_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 167219, RefRangeEnd = 167223, XrefRangeStart = 167219, XrefRangeEnd = 167223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_storeActionsOptimization_Public_set_Void_StoreActionsOptimization_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001E4DC File Offset: 0x0001C6DC
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0001E52C File Offset: 0x0001C72C
		public unsafe bool supportsHDR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsHDR_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsHDR_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001E580 File Offset: 0x0001C780
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0001E5D0 File Offset: 0x0001C7D0
		public unsafe int msaaSampleCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_msaaSampleCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 54229, RefRangeEnd = 54245, XrefRangeStart = 54229, XrefRangeEnd = 54245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_msaaSampleCount_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001E624 File Offset: 0x0001C824
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0001E674 File Offset: 0x0001C874
		public unsafe float renderScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_renderScale_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726324, XrefRangeEnd = 726329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_renderScale_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001E6C8 File Offset: 0x0001C8C8
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x0001E718 File Offset: 0x0001C918
		public unsafe UpscalingFilterSelection upscalingFilter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_upscalingFilter_Public_get_UpscalingFilterSelection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 521105, RefRangeEnd = 521116, XrefRangeStart = 521105, XrefRangeEnd = 521116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_upscalingFilter_Public_set_Void_UpscalingFilterSelection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001E76C File Offset: 0x0001C96C
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0001E7BC File Offset: 0x0001C9BC
		public unsafe bool fsrOverrideSharpness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_fsrOverrideSharpness_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_fsrOverrideSharpness_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0001E810 File Offset: 0x0001CA10
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x0001E860 File Offset: 0x0001CA60
		public unsafe float fsrSharpness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_fsrSharpness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_fsrSharpness_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0001E8B4 File Offset: 0x0001CAB4
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x0001E904 File Offset: 0x0001CB04
		public unsafe LightRenderingMode mainLightRenderingMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498375, RefRangeEnd = 498376, XrefRangeStart = 498375, XrefRangeEnd = 498376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_mainLightRenderingMode_Public_get_LightRenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_mainLightRenderingMode_Internal_set_Void_LightRenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0001E958 File Offset: 0x0001CB58
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0001E9A8 File Offset: 0x0001CBA8
		public unsafe bool supportsMainLightShadows
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsMainLightShadows_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsMainLightShadows_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001E9FC File Offset: 0x0001CBFC
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x0001EA4C File Offset: 0x0001CC4C
		public unsafe int mainLightShadowmapResolution
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_mainLightShadowmapResolution_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_mainLightShadowmapResolution_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0001EAA0 File Offset: 0x0001CCA0
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0001EAF0 File Offset: 0x0001CCF0
		public unsafe LightRenderingMode additionalLightsRenderingMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsRenderingMode_Public_get_LightRenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsRenderingMode_Internal_set_Void_LightRenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001EB44 File Offset: 0x0001CD44
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0001EB94 File Offset: 0x0001CD94
		public unsafe int maxAdditionalLightsCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_maxAdditionalLightsCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726329, XrefRangeEnd = 726338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_maxAdditionalLightsCount_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0001EBE8 File Offset: 0x0001CDE8
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x0001EC38 File Offset: 0x0001CE38
		public unsafe bool supportsAdditionalLightShadows
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 365639, RefRangeEnd = 365640, XrefRangeStart = 365639, XrefRangeEnd = 365640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsAdditionalLightShadows_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsAdditionalLightShadows_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0001EC8C File Offset: 0x0001CE8C
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x0001ECDC File Offset: 0x0001CEDC
		public unsafe int additionalLightsShadowmapResolution
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsShadowmapResolution_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsShadowmapResolution_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0001ED30 File Offset: 0x0001CF30
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x0001ED80 File Offset: 0x0001CF80
		public unsafe int additionalLightsShadowResolutionTierLow
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsShadowResolutionTierLow_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsShadowResolutionTierLow_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0001EDD4 File Offset: 0x0001CFD4
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x0001EE24 File Offset: 0x0001D024
		public unsafe int additionalLightsShadowResolutionTierMedium
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsShadowResolutionTierMedium_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsShadowResolutionTierMedium_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001EE78 File Offset: 0x0001D078
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0001EEC8 File Offset: 0x0001D0C8
		public unsafe int additionalLightsShadowResolutionTierHigh
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsShadowResolutionTierHigh_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsShadowResolutionTierHigh_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001EF1C File Offset: 0x0001D11C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 726346, RefRangeEnd = 726348, XrefRangeStart = 726338, XrefRangeEnd = 726346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetAdditionalLightsShadowResolution(int additionalLightsShadowResolutionTier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref additionalLightsShadowResolutionTier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_GetAdditionalLightsShadowResolution_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0001EF80 File Offset: 0x0001D180
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x0001EFD0 File Offset: 0x0001D1D0
		public unsafe bool reflectionProbeBlending
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498372, RefRangeEnd = 498373, XrefRangeStart = 498372, XrefRangeEnd = 498373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_reflectionProbeBlending_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_reflectionProbeBlending_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0001F024 File Offset: 0x0001D224
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x0001F074 File Offset: 0x0001D274
		public unsafe bool reflectionProbeBoxProjection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_reflectionProbeBoxProjection_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_reflectionProbeBoxProjection_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0001F0C8 File Offset: 0x0001D2C8
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x0001F118 File Offset: 0x0001D318
		public unsafe float shadowDistance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowDistance_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowDistance_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x0001F16C File Offset: 0x0001D36C
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x0001F1BC File Offset: 0x0001D3BC
		public unsafe int shadowCascadeCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 512841, RefRangeEnd = 512842, XrefRangeStart = 512841, XrefRangeEnd = 512842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowCascadeCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 726348, RefRangeEnd = 726351, XrefRangeStart = 726348, XrefRangeEnd = 726348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowCascadeCount_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0001F210 File Offset: 0x0001D410
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x0001F260 File Offset: 0x0001D460
		public unsafe float cascade2Split
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_cascade2Split_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_cascade2Split_Internal_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0001F2B4 File Offset: 0x0001D4B4
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x0001F304 File Offset: 0x0001D504
		public unsafe Vector2 cascade3Split
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_cascade3Split_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_cascade3Split_Internal_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0001F358 File Offset: 0x0001D558
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x0001F3A8 File Offset: 0x0001D5A8
		public unsafe Vector3 cascade4Split
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_cascade4Split_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_cascade4Split_Internal_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0001F3FC File Offset: 0x0001D5FC
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x0001F44C File Offset: 0x0001D64C
		public unsafe float cascadeBorder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_cascadeBorder_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_cascadeBorder_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0001F4A0 File Offset: 0x0001D6A0
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x0001F4F0 File Offset: 0x0001D6F0
		public unsafe float shadowDepthBias
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowDepthBias_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726351, XrefRangeEnd = 726355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowDepthBias_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0001F544 File Offset: 0x0001D744
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x0001F594 File Offset: 0x0001D794
		public unsafe float shadowNormalBias
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowNormalBias_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726355, XrefRangeEnd = 726359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowNormalBias_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0001F5E8 File Offset: 0x0001D7E8
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x0001F638 File Offset: 0x0001D838
		public unsafe bool supportsSoftShadows
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsSoftShadows_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsSoftShadows_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x0001F68C File Offset: 0x0001D88C
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x0001F6DC File Offset: 0x0001D8DC
		public unsafe bool supportsDynamicBatching
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsDynamicBatching_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsDynamicBatching_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x0001F730 File Offset: 0x0001D930
		public unsafe bool supportsMixedLighting
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsMixedLighting_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0001F780 File Offset: 0x0001D980
		public unsafe bool supportsLightLayers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsLightLayers_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0001F7D0 File Offset: 0x0001D9D0
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x0001F820 File Offset: 0x0001DA20
		public unsafe ShaderVariantLogLevel shaderVariantLogLevel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shaderVariantLogLevel_Public_get_ShaderVariantLogLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shaderVariantLogLevel_Public_set_Void_ShaderVariantLogLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0001F874 File Offset: 0x0001DA74
		public unsafe VolumeFrameworkUpdateMode volumeFrameworkUpdateMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_volumeFrameworkUpdateMode_Public_get_VolumeFrameworkUpdateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0001F8C4 File Offset: 0x0001DAC4
		public unsafe PipelineDebugLevel debugLevel
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_debugLevel_Public_get_PipelineDebugLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0001F914 File Offset: 0x0001DB14
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x0001F964 File Offset: 0x0001DB64
		public unsafe bool useSRPBatcher
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_useSRPBatcher_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_useSRPBatcher_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0001F9B8 File Offset: 0x0001DBB8
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x0001FA08 File Offset: 0x0001DC08
		public unsafe ColorGradingMode colorGradingMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_colorGradingMode_Public_get_ColorGradingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_colorGradingMode_Public_set_Void_ColorGradingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001FA5C File Offset: 0x0001DC5C
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x0001FAAC File Offset: 0x0001DCAC
		public unsafe int colorGradingLutSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_colorGradingLutSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_colorGradingLutSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0001FB00 File Offset: 0x0001DD00
		public unsafe bool useFastSRGBLinearConversion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_useFastSRGBLinearConversion_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0001FB50 File Offset: 0x0001DD50
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x0001FBA0 File Offset: 0x0001DDA0
		public unsafe bool useAdaptivePerformance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_useAdaptivePerformance_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_useAdaptivePerformance_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0001FBF4 File Offset: 0x0001DDF4
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x0001FC44 File Offset: 0x0001DE44
		public unsafe bool conservativeEnclosingSphere
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_conservativeEnclosingSphere_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_conservativeEnclosingSphere_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0001FC98 File Offset: 0x0001DE98
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x0001FCE8 File Offset: 0x0001DEE8
		public unsafe int numIterationsEnclosingSphere
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_numIterationsEnclosingSphere_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_numIterationsEnclosingSphere_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x0001FD3C File Offset: 0x0001DF3C
		public unsafe override Material defaultMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultMaterial_Public_Virtual_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0001FDA0 File Offset: 0x0001DFA0
		public unsafe override Material defaultParticleMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultParticleMaterial_Public_Virtual_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0001FE04 File Offset: 0x0001E004
		public unsafe override Material defaultLineMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultLineMaterial_Public_Virtual_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0001FE68 File Offset: 0x0001E068
		public unsafe override Material defaultTerrainMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultTerrainMaterial_Public_Virtual_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0001FECC File Offset: 0x0001E0CC
		public unsafe override Material defaultUIMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultUIMaterial_Public_Virtual_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0001FF30 File Offset: 0x0001E130
		public unsafe override Material defaultUIOverdrawMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultUIOverdrawMaterial_Public_Virtual_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0001FF94 File Offset: 0x0001E194
		public unsafe override Material defaultUIETC1SupportedMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultUIETC1SupportedMaterial_Public_Virtual_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0001FFF8 File Offset: 0x0001E1F8
		public unsafe override Material default2DMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_default2DMaterial_Public_Virtual_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0002005C File Offset: 0x0001E25C
		public unsafe override Material default2DMaskMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_default2DMaskMaterial_Public_Virtual_get_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x000200C0 File Offset: 0x0001E2C0
		public unsafe Material decalMaterial
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_decalMaterial_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00020118 File Offset: 0x0001E318
		public unsafe override Shader defaultShader
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726359, XrefRangeEnd = 726369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultShader_Public_Virtual_get_Shader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0002017C File Offset: 0x0001E37C
		public unsafe override Il2CppStringArray renderingLayerMaskNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726369, XrefRangeEnd = 726375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_renderingLayerMaskNames_Public_Virtual_get_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x000201E0 File Offset: 0x0001E3E0
		public unsafe override Il2CppStringArray prefixedRenderingLayerMaskNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726375, XrefRangeEnd = 726381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_prefixedRenderingLayerMaskNames_Public_Virtual_get_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x00020244 File Offset: 0x0001E444
		public unsafe Il2CppStringArray lightLayerMaskNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726381, XrefRangeEnd = 726387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_lightLayerMaskNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0002029C File Offset: 0x0001E49C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x000202E0 File Offset: 0x0001E4E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726387, XrefRangeEnd = 726402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00020324 File Offset: 0x0001E524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726402, XrefRangeEnd = 726406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ValidateShadowBias(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidateShadowBias_Private_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00020388 File Offset: 0x0001E588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726406, XrefRangeEnd = 726415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ValidatePerObjectLights(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidatePerObjectLights_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x000203EC File Offset: 0x0001E5EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726415, XrefRangeEnd = 726420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ValidateRenderScale(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidateRenderScale_Private_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00020450 File Offset: 0x0001E650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726420, XrefRangeEnd = 726426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateRendererDataList(bool partial = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref partial;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidateRendererDataList_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x000204B4 File Offset: 0x0001E6B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 726430, RefRangeEnd = 726431, XrefRangeStart = 726426, XrefRangeEnd = 726430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateRendererData(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidateRendererData_Internal_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00020518 File Offset: 0x0001E718
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x00020568 File Offset: 0x0001E768
		public unsafe ShadowCascadesOption shadowCascadeOption
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowCascadeOption_Public_get_ShadowCascadesOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726431, XrefRangeEnd = 726441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowCascadeOption_Public_set_Void_ShadowCascadesOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x000205BC File Offset: 0x0001E7BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726441, XrefRangeEnd = 726456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalRenderPipelineAsset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineAsset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00020608 File Offset: 0x0001E808
		// Note: this type is marked as 'beforefieldinit'.
		static UniversalRenderPipelineAsset()
		{
			Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "UniversalRenderPipelineAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr);
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_DefaultShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_DefaultShader");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Renderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_Renderers");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_AssetVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "k_AssetVersion");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_AssetPreviousVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "k_AssetPreviousVersion");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RendererType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_RendererType");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RendererData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_RendererData");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RendererDataList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_RendererDataList");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_DefaultRendererIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_DefaultRendererIndex");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RequireDepthTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_RequireDepthTexture");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RequireOpaqueTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_RequireOpaqueTexture");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_OpaqueDownsampling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_OpaqueDownsampling");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsTerrainHoles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_SupportsTerrainHoles");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_StoreActionsOptimization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_StoreActionsOptimization");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsHDR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_SupportsHDR");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MSAA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_MSAA");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RenderScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_RenderScale");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UpscalingFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_UpscalingFilter");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_FsrOverrideSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_FsrOverrideSharpness");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_FsrSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_FsrSharpness");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MainLightRenderingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_MainLightRenderingMode");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MainLightShadowsSupported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_MainLightShadowsSupported");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MainLightShadowmapResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_MainLightShadowmapResolution");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsRenderingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_AdditionalLightsRenderingMode");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsPerObjectLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_AdditionalLightsPerObjectLimit");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightShadowsSupported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_AdditionalLightShadowsSupported");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowmapResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_AdditionalLightsShadowmapResolution");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierLow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_AdditionalLightsShadowResolutionTierLow");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierMedium = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_AdditionalLightsShadowResolutionTierMedium");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierHigh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_AdditionalLightsShadowResolutionTierHigh");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ReflectionProbeBlending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ReflectionProbeBlending");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ReflectionProbeBoxProjection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ReflectionProbeBoxProjection");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ShadowDistance");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowCascadeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ShadowCascadeCount");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Cascade2Split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_Cascade2Split");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Cascade3Split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_Cascade3Split");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Cascade4Split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_Cascade4Split");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_CascadeBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_CascadeBorder");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowDepthBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ShadowDepthBias");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowNormalBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ShadowNormalBias");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SoftShadowsSupported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_SoftShadowsSupported");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ConservativeEnclosingSphere = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ConservativeEnclosingSphere");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_NumIterationsEnclosingSphere = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_NumIterationsEnclosingSphere");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsCookieResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_AdditionalLightsCookieResolution");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsCookieFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_AdditionalLightsCookieFormat");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UseSRPBatcher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_UseSRPBatcher");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsDynamicBatching = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_SupportsDynamicBatching");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MixedLightingSupported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_MixedLightingSupported");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsLightLayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_SupportsLightLayers");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_DebugLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_DebugLevel");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UseAdaptivePerformance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_UseAdaptivePerformance");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ColorGradingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ColorGradingMode");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ColorGradingLutSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ColorGradingLutSize");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UseFastSRGBLinearConversion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_UseFastSRGBLinearConversion");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ShadowType");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_LocalShadowsSupported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_LocalShadowsSupported");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_LocalShadowsAtlasResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_LocalShadowsAtlasResolution");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MaxPixelLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_MaxPixelLights");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowAtlasResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ShadowAtlasResolution");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShaderVariantLogLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ShaderVariantLogLevel");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_VolumeFrameworkUpdateMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_VolumeFrameworkUpdateMode");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_MinLutSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "k_MinLutSize");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_MaxLutSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "k_MaxLutSize");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_ShadowCascadeMinCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "k_ShadowCascadeMinCount");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_ShadowCascadeMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "k_ShadowCascadeMaxCount");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierLow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "AdditionalLightsDefaultShadowResolutionTierLow");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierMedium = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "AdditionalLightsDefaultShadowResolutionTierMedium");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierHigh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "AdditionalLightsDefaultShadowResolutionTierHigh");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_s_LightCookieFormatList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "s_LightCookieFormatList");
			UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowCascades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, "m_ShadowCascades");
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_LoadBuiltinRendererData_Public_ScriptableRendererData_RendererType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663918);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_CreatePipeline_Protected_Virtual_RenderPipeline_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663919);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_DestroyRenderers_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663920);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_DestroyRenderer_Private_Void_byref_ScriptableRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663921);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_OnValidate_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663922);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663923);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_CreateRenderers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663924);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_GetMaterial_Private_Material_DefaultMaterialType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663925);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_scriptableRenderer_Public_get_ScriptableRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663926);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_GetRenderer_Public_ScriptableRenderer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663927);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_scriptableRendererData_Internal_get_ScriptableRendererData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663928);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsCookieFormat_Internal_get_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663929);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsCookieResolution_Internal_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663930);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_rendererIndexList_Internal_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663931);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsCameraDepthTexture_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663932);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsCameraDepthTexture_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663933);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsCameraOpaqueTexture_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663934);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsCameraOpaqueTexture_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663935);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_opaqueDownsampling_Public_get_Downsampling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663936);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsTerrainHoles_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663937);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_storeActionsOptimization_Public_get_StoreActionsOptimization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663938);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_storeActionsOptimization_Public_set_Void_StoreActionsOptimization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663939);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsHDR_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663940);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsHDR_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663941);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_msaaSampleCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663942);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_msaaSampleCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663943);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_renderScale_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663944);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_renderScale_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663945);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_upscalingFilter_Public_get_UpscalingFilterSelection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663946);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_upscalingFilter_Public_set_Void_UpscalingFilterSelection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663947);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_fsrOverrideSharpness_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663948);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_fsrOverrideSharpness_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663949);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_fsrSharpness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663950);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_fsrSharpness_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663951);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_mainLightRenderingMode_Public_get_LightRenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663952);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_mainLightRenderingMode_Internal_set_Void_LightRenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663953);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsMainLightShadows_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663954);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsMainLightShadows_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663955);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_mainLightShadowmapResolution_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663956);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_mainLightShadowmapResolution_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663957);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsRenderingMode_Public_get_LightRenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663958);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsRenderingMode_Internal_set_Void_LightRenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663959);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_maxAdditionalLightsCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663960);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_maxAdditionalLightsCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663961);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsAdditionalLightShadows_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663962);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsAdditionalLightShadows_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663963);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsShadowmapResolution_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663964);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsShadowmapResolution_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663965);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsShadowResolutionTierLow_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663966);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsShadowResolutionTierLow_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663967);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsShadowResolutionTierMedium_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663968);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsShadowResolutionTierMedium_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663969);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_additionalLightsShadowResolutionTierHigh_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663970);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_additionalLightsShadowResolutionTierHigh_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663971);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_GetAdditionalLightsShadowResolution_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663972);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_reflectionProbeBlending_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663973);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_reflectionProbeBlending_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663974);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_reflectionProbeBoxProjection_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663975);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_reflectionProbeBoxProjection_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663976);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowDistance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663977);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowDistance_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663978);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowCascadeCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663979);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowCascadeCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663980);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_cascade2Split_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663981);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_cascade2Split_Internal_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663982);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_cascade3Split_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663983);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_cascade3Split_Internal_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663984);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_cascade4Split_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663985);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_cascade4Split_Internal_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663986);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_cascadeBorder_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663987);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_cascadeBorder_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663988);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowDepthBias_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663989);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowDepthBias_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663990);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowNormalBias_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663991);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowNormalBias_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663992);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsSoftShadows_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663993);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsSoftShadows_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663994);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsDynamicBatching_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663995);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_supportsDynamicBatching_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663996);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsMixedLighting_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663997);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_supportsLightLayers_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663998);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shaderVariantLogLevel_Public_get_ShaderVariantLogLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100663999);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shaderVariantLogLevel_Public_set_Void_ShaderVariantLogLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664000);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_volumeFrameworkUpdateMode_Public_get_VolumeFrameworkUpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664001);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_debugLevel_Public_get_PipelineDebugLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664002);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_useSRPBatcher_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664003);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_useSRPBatcher_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664004);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_colorGradingMode_Public_get_ColorGradingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664005);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_colorGradingMode_Public_set_Void_ColorGradingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664006);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_colorGradingLutSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664007);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_colorGradingLutSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664008);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_useFastSRGBLinearConversion_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664009);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_useAdaptivePerformance_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664010);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_useAdaptivePerformance_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664011);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_conservativeEnclosingSphere_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664012);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_conservativeEnclosingSphere_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664013);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_numIterationsEnclosingSphere_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664014);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_numIterationsEnclosingSphere_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664015);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultMaterial_Public_Virtual_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664016);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultParticleMaterial_Public_Virtual_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664017);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultLineMaterial_Public_Virtual_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664018);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultTerrainMaterial_Public_Virtual_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664019);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultUIMaterial_Public_Virtual_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664020);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultUIOverdrawMaterial_Public_Virtual_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664021);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultUIETC1SupportedMaterial_Public_Virtual_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664022);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_default2DMaterial_Public_Virtual_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664023);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_default2DMaskMaterial_Public_Virtual_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664024);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_decalMaterial_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664025);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_defaultShader_Public_Virtual_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664026);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_renderingLayerMaskNames_Public_Virtual_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664027);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_prefixedRenderingLayerMaskNames_Public_Virtual_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664028);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_lightLayerMaskNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664029);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664030);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664031);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidateShadowBias_Private_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664032);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidatePerObjectLights_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664033);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidateRenderScale_Private_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664034);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidateRendererDataList_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664035);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_ValidateRendererData_Internal_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664036);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_get_shadowCascadeOption_Public_get_ShadowCascadesOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664037);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr_set_shadowCascadeOption_Public_set_Void_ShadowCascadesOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664038);
			UniversalRenderPipelineAsset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineAsset>.NativeClassPtr, 100664039);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00021524 File Offset: 0x0001F724
		public UniversalRenderPipelineAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x00021530 File Offset: 0x0001F730
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x00021564 File Offset: 0x0001F764
		public unsafe Shader m_DefaultShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_DefaultShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_DefaultShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0002158C File Offset: 0x0001F78C
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x000215C0 File Offset: 0x0001F7C0
		public unsafe Il2CppReferenceArray<ScriptableRenderer> m_Renderers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Renderers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ScriptableRenderer>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Renderers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000215E8 File Offset: 0x0001F7E8
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x00021610 File Offset: 0x0001F810
		public unsafe int k_AssetVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_AssetVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_AssetVersion)) = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00021634 File Offset: 0x0001F834
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x0002165C File Offset: 0x0001F85C
		public unsafe int k_AssetPreviousVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_AssetPreviousVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_AssetPreviousVersion)) = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x00021680 File Offset: 0x0001F880
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x000216A8 File Offset: 0x0001F8A8
		public unsafe RendererType m_RendererType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RendererType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RendererType)) = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x000216CC File Offset: 0x0001F8CC
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x00021700 File Offset: 0x0001F900
		public unsafe ScriptableRendererData m_RendererData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RendererData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableRendererData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RendererData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00021728 File Offset: 0x0001F928
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x0002175C File Offset: 0x0001F95C
		public unsafe Il2CppReferenceArray<ScriptableRendererData> m_RendererDataList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RendererDataList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ScriptableRendererData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RendererDataList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00021784 File Offset: 0x0001F984
		// (set) Token: 0x0600068A RID: 1674 RVA: 0x000217AC File Offset: 0x0001F9AC
		public unsafe int m_DefaultRendererIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_DefaultRendererIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_DefaultRendererIndex)) = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x000217D0 File Offset: 0x0001F9D0
		// (set) Token: 0x0600068C RID: 1676 RVA: 0x000217F8 File Offset: 0x0001F9F8
		public unsafe bool m_RequireDepthTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RequireDepthTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RequireDepthTexture)) = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0002181C File Offset: 0x0001FA1C
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x00021844 File Offset: 0x0001FA44
		public unsafe bool m_RequireOpaqueTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RequireOpaqueTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RequireOpaqueTexture)) = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x00021868 File Offset: 0x0001FA68
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x00021890 File Offset: 0x0001FA90
		public unsafe Downsampling m_OpaqueDownsampling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_OpaqueDownsampling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_OpaqueDownsampling)) = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x000218B4 File Offset: 0x0001FAB4
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x000218DC File Offset: 0x0001FADC
		public unsafe bool m_SupportsTerrainHoles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsTerrainHoles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsTerrainHoles)) = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x00021900 File Offset: 0x0001FB00
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x00021928 File Offset: 0x0001FB28
		public unsafe StoreActionsOptimization m_StoreActionsOptimization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_StoreActionsOptimization);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_StoreActionsOptimization)) = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0002194C File Offset: 0x0001FB4C
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x00021974 File Offset: 0x0001FB74
		public unsafe bool m_SupportsHDR
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsHDR);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsHDR)) = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00021998 File Offset: 0x0001FB98
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x000219C0 File Offset: 0x0001FBC0
		public unsafe MsaaQuality m_MSAA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MSAA);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MSAA)) = value;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x000219E4 File Offset: 0x0001FBE4
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x00021A0C File Offset: 0x0001FC0C
		public unsafe float m_RenderScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RenderScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_RenderScale)) = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x00021A30 File Offset: 0x0001FC30
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x00021A58 File Offset: 0x0001FC58
		public unsafe UpscalingFilterSelection m_UpscalingFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UpscalingFilter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UpscalingFilter)) = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00021A7C File Offset: 0x0001FC7C
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x00021AA4 File Offset: 0x0001FCA4
		public unsafe bool m_FsrOverrideSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_FsrOverrideSharpness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_FsrOverrideSharpness)) = value;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00021AC8 File Offset: 0x0001FCC8
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00021AF0 File Offset: 0x0001FCF0
		public unsafe float m_FsrSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_FsrSharpness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_FsrSharpness)) = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00021B14 File Offset: 0x0001FD14
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x00021B3C File Offset: 0x0001FD3C
		public unsafe LightRenderingMode m_MainLightRenderingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MainLightRenderingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MainLightRenderingMode)) = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00021B60 File Offset: 0x0001FD60
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00021B88 File Offset: 0x0001FD88
		public unsafe bool m_MainLightShadowsSupported
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MainLightShadowsSupported);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MainLightShadowsSupported)) = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00021BAC File Offset: 0x0001FDAC
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00021BD4 File Offset: 0x0001FDD4
		public unsafe ShadowResolution m_MainLightShadowmapResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MainLightShadowmapResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MainLightShadowmapResolution)) = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00021BF8 File Offset: 0x0001FDF8
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x00021C20 File Offset: 0x0001FE20
		public unsafe LightRenderingMode m_AdditionalLightsRenderingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsRenderingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsRenderingMode)) = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x00021C44 File Offset: 0x0001FE44
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x00021C6C File Offset: 0x0001FE6C
		public unsafe int m_AdditionalLightsPerObjectLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsPerObjectLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsPerObjectLimit)) = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00021C90 File Offset: 0x0001FE90
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x00021CB8 File Offset: 0x0001FEB8
		public unsafe bool m_AdditionalLightShadowsSupported
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightShadowsSupported);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightShadowsSupported)) = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00021CDC File Offset: 0x0001FEDC
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00021D04 File Offset: 0x0001FF04
		public unsafe ShadowResolution m_AdditionalLightsShadowmapResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowmapResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowmapResolution)) = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00021D28 File Offset: 0x0001FF28
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00021D50 File Offset: 0x0001FF50
		public unsafe int m_AdditionalLightsShadowResolutionTierLow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierLow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierLow)) = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00021D74 File Offset: 0x0001FF74
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x00021D9C File Offset: 0x0001FF9C
		public unsafe int m_AdditionalLightsShadowResolutionTierMedium
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierMedium);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierMedium)) = value;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00021DC0 File Offset: 0x0001FFC0
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x00021DE8 File Offset: 0x0001FFE8
		public unsafe int m_AdditionalLightsShadowResolutionTierHigh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierHigh);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierHigh)) = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00021E0C File Offset: 0x0002000C
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x00021E34 File Offset: 0x00020034
		public unsafe bool m_ReflectionProbeBlending
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ReflectionProbeBlending);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ReflectionProbeBlending)) = value;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00021E58 File Offset: 0x00020058
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x00021E80 File Offset: 0x00020080
		public unsafe bool m_ReflectionProbeBoxProjection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ReflectionProbeBoxProjection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ReflectionProbeBoxProjection)) = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00021EA4 File Offset: 0x000200A4
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x00021ECC File Offset: 0x000200CC
		public unsafe float m_ShadowDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowDistance)) = value;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00021EF0 File Offset: 0x000200F0
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x00021F18 File Offset: 0x00020118
		public unsafe int m_ShadowCascadeCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowCascadeCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowCascadeCount)) = value;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00021F3C File Offset: 0x0002013C
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x00021F64 File Offset: 0x00020164
		public unsafe float m_Cascade2Split
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Cascade2Split);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Cascade2Split)) = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00021F88 File Offset: 0x00020188
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00021FB0 File Offset: 0x000201B0
		public unsafe Vector2 m_Cascade3Split
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Cascade3Split);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Cascade3Split)) = value;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00021FD4 File Offset: 0x000201D4
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00021FFC File Offset: 0x000201FC
		public unsafe Vector3 m_Cascade4Split
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Cascade4Split);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_Cascade4Split)) = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00022020 File Offset: 0x00020220
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x00022048 File Offset: 0x00020248
		public unsafe float m_CascadeBorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_CascadeBorder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_CascadeBorder)) = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0002206C File Offset: 0x0002026C
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00022094 File Offset: 0x00020294
		public unsafe float m_ShadowDepthBias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowDepthBias);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowDepthBias)) = value;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x000220B8 File Offset: 0x000202B8
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x000220E0 File Offset: 0x000202E0
		public unsafe float m_ShadowNormalBias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowNormalBias);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowNormalBias)) = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00022104 File Offset: 0x00020304
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0002212C File Offset: 0x0002032C
		public unsafe bool m_SoftShadowsSupported
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SoftShadowsSupported);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SoftShadowsSupported)) = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00022150 File Offset: 0x00020350
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x00022178 File Offset: 0x00020378
		public unsafe bool m_ConservativeEnclosingSphere
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ConservativeEnclosingSphere);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ConservativeEnclosingSphere)) = value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x0002219C File Offset: 0x0002039C
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x000221C4 File Offset: 0x000203C4
		public unsafe int m_NumIterationsEnclosingSphere
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_NumIterationsEnclosingSphere);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_NumIterationsEnclosingSphere)) = value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x000221E8 File Offset: 0x000203E8
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x00022210 File Offset: 0x00020410
		public unsafe LightCookieResolution m_AdditionalLightsCookieResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsCookieResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsCookieResolution)) = value;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00022234 File Offset: 0x00020434
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x0002225C File Offset: 0x0002045C
		public unsafe LightCookieFormat m_AdditionalLightsCookieFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsCookieFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_AdditionalLightsCookieFormat)) = value;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00022280 File Offset: 0x00020480
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x000222A8 File Offset: 0x000204A8
		public unsafe bool m_UseSRPBatcher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UseSRPBatcher);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UseSRPBatcher)) = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x000222CC File Offset: 0x000204CC
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x000222F4 File Offset: 0x000204F4
		public unsafe bool m_SupportsDynamicBatching
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsDynamicBatching);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsDynamicBatching)) = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00022318 File Offset: 0x00020518
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00022340 File Offset: 0x00020540
		public unsafe bool m_MixedLightingSupported
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MixedLightingSupported);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MixedLightingSupported)) = value;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00022364 File Offset: 0x00020564
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x0002238C File Offset: 0x0002058C
		public unsafe bool m_SupportsLightLayers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsLightLayers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_SupportsLightLayers)) = value;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x000223B0 File Offset: 0x000205B0
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x000223D8 File Offset: 0x000205D8
		public unsafe PipelineDebugLevel m_DebugLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_DebugLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_DebugLevel)) = value;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x000223FC File Offset: 0x000205FC
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x00022424 File Offset: 0x00020624
		public unsafe bool m_UseAdaptivePerformance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UseAdaptivePerformance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UseAdaptivePerformance)) = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00022448 File Offset: 0x00020648
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00022470 File Offset: 0x00020670
		public unsafe ColorGradingMode m_ColorGradingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ColorGradingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ColorGradingMode)) = value;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00022494 File Offset: 0x00020694
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x000224BC File Offset: 0x000206BC
		public unsafe int m_ColorGradingLutSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ColorGradingLutSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ColorGradingLutSize)) = value;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x000224E0 File Offset: 0x000206E0
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x00022508 File Offset: 0x00020708
		public unsafe bool m_UseFastSRGBLinearConversion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UseFastSRGBLinearConversion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_UseFastSRGBLinearConversion)) = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x0002252C File Offset: 0x0002072C
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00022554 File Offset: 0x00020754
		public unsafe ShadowQuality m_ShadowType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowType)) = value;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00022578 File Offset: 0x00020778
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x000225A0 File Offset: 0x000207A0
		public unsafe bool m_LocalShadowsSupported
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_LocalShadowsSupported);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_LocalShadowsSupported)) = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x000225C4 File Offset: 0x000207C4
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x000225EC File Offset: 0x000207EC
		public unsafe ShadowResolution m_LocalShadowsAtlasResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_LocalShadowsAtlasResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_LocalShadowsAtlasResolution)) = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00022610 File Offset: 0x00020810
		// (set) Token: 0x060006EC RID: 1772 RVA: 0x00022638 File Offset: 0x00020838
		public unsafe int m_MaxPixelLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MaxPixelLights);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_MaxPixelLights)) = value;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x0002265C File Offset: 0x0002085C
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x00022684 File Offset: 0x00020884
		public unsafe ShadowResolution m_ShadowAtlasResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowAtlasResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowAtlasResolution)) = value;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x000226A8 File Offset: 0x000208A8
		// (set) Token: 0x060006F0 RID: 1776 RVA: 0x000226D0 File Offset: 0x000208D0
		public unsafe ShaderVariantLogLevel m_ShaderVariantLogLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShaderVariantLogLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShaderVariantLogLevel)) = value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x000226F4 File Offset: 0x000208F4
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0002271C File Offset: 0x0002091C
		public unsafe VolumeFrameworkUpdateMode m_VolumeFrameworkUpdateMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_VolumeFrameworkUpdateMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_VolumeFrameworkUpdateMode)) = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00022740 File Offset: 0x00020940
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x0002275E File Offset: 0x0002095E
		public unsafe static int k_MinLutSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_MinLutSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_MinLutSize, (void*)(&value));
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00022770 File Offset: 0x00020970
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x0002278E File Offset: 0x0002098E
		public unsafe static int k_MaxLutSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_MaxLutSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_MaxLutSize, (void*)(&value));
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x000227A0 File Offset: 0x000209A0
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x000227BE File Offset: 0x000209BE
		public unsafe static int k_ShadowCascadeMinCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_ShadowCascadeMinCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_ShadowCascadeMinCount, (void*)(&value));
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x000227D0 File Offset: 0x000209D0
		// (set) Token: 0x060006FA RID: 1786 RVA: 0x000227EE File Offset: 0x000209EE
		public unsafe static int k_ShadowCascadeMaxCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_ShadowCascadeMaxCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_k_ShadowCascadeMaxCount, (void*)(&value));
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00022800 File Offset: 0x00020A00
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x0002281E File Offset: 0x00020A1E
		public unsafe static int AdditionalLightsDefaultShadowResolutionTierLow
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierLow, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierLow, (void*)(&value));
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x00022830 File Offset: 0x00020A30
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x0002284E File Offset: 0x00020A4E
		public unsafe static int AdditionalLightsDefaultShadowResolutionTierMedium
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierMedium, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierMedium, (void*)(&value));
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x00022860 File Offset: 0x00020A60
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x0002287E File Offset: 0x00020A7E
		public unsafe static int AdditionalLightsDefaultShadowResolutionTierHigh
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierHigh, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierHigh, (void*)(&value));
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x00022890 File Offset: 0x00020A90
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x000228BB File Offset: 0x00020ABB
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<GraphicsFormat>> s_LightCookieFormatList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_s_LightCookieFormatList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<GraphicsFormat>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipelineAsset.NativeFieldInfoPtr_s_LightCookieFormatList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x000228D0 File Offset: 0x00020AD0
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x000228F8 File Offset: 0x00020AF8
		public unsafe ShadowCascadesOption m_ShadowCascades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowCascades);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineAsset.NativeFieldInfoPtr_m_ShadowCascades)) = value;
			}
		}

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultShader;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeFieldInfoPtr_m_Renderers;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeFieldInfoPtr_k_AssetVersion;

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeFieldInfoPtr_k_AssetPreviousVersion;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererType;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererData;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererDataList;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultRendererIndex;

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeFieldInfoPtr_m_RequireDepthTexture;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeFieldInfoPtr_m_RequireOpaqueTexture;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeFieldInfoPtr_m_OpaqueDownsampling;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeFieldInfoPtr_m_SupportsTerrainHoles;

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreActionsOptimization;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeFieldInfoPtr_m_SupportsHDR;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeFieldInfoPtr_m_MSAA;

		// Token: 0x040004EA RID: 1258
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderScale;

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeFieldInfoPtr_m_UpscalingFilter;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeFieldInfoPtr_m_FsrOverrideSharpness;

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeFieldInfoPtr_m_FsrSharpness;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeFieldInfoPtr_m_MainLightRenderingMode;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeFieldInfoPtr_m_MainLightShadowsSupported;

		// Token: 0x040004F0 RID: 1264
		private static readonly IntPtr NativeFieldInfoPtr_m_MainLightShadowmapResolution;

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsRenderingMode;

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsPerObjectLimit;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightShadowsSupported;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowmapResolution;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierLow;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierMedium;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTierHigh;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeFieldInfoPtr_m_ReflectionProbeBlending;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeFieldInfoPtr_m_ReflectionProbeBoxProjection;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowDistance;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowCascadeCount;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeFieldInfoPtr_m_Cascade2Split;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeFieldInfoPtr_m_Cascade3Split;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeFieldInfoPtr_m_Cascade4Split;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeFieldInfoPtr_m_CascadeBorder;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowDepthBias;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowNormalBias;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeFieldInfoPtr_m_SoftShadowsSupported;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeFieldInfoPtr_m_ConservativeEnclosingSphere;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeFieldInfoPtr_m_NumIterationsEnclosingSphere;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsCookieResolution;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsCookieFormat;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeFieldInfoPtr_m_UseSRPBatcher;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeFieldInfoPtr_m_SupportsDynamicBatching;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeFieldInfoPtr_m_MixedLightingSupported;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeFieldInfoPtr_m_SupportsLightLayers;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugLevel;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeFieldInfoPtr_m_UseAdaptivePerformance;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorGradingMode;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorGradingLutSize;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeFieldInfoPtr_m_UseFastSRGBLinearConversion;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowType;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeFieldInfoPtr_m_LocalShadowsSupported;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeFieldInfoPtr_m_LocalShadowsAtlasResolution;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxPixelLights;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowAtlasResolution;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeFieldInfoPtr_m_ShaderVariantLogLevel;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeFieldInfoPtr_m_VolumeFrameworkUpdateMode;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeFieldInfoPtr_k_MinLutSize;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxLutSize;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowCascadeMinCount;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeFieldInfoPtr_k_ShadowCascadeMaxCount;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierLow;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierMedium;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsDefaultShadowResolutionTierHigh;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeFieldInfoPtr_s_LightCookieFormatList;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowCascades;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_LoadBuiltinRendererData_Public_ScriptableRendererData_RendererType_0;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeMethodInfoPtr_CreatePipeline_Protected_Virtual_RenderPipeline_0;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_DestroyRenderers_Internal_Void_0;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_DestroyRenderer_Private_Void_byref_ScriptableRenderer_0;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Protected_Virtual_Void_0;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeMethodInfoPtr_CreateRenderers_Private_Void_0;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeMethodInfoPtr_GetMaterial_Private_Material_DefaultMaterialType_0;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeMethodInfoPtr_get_scriptableRenderer_Public_get_ScriptableRenderer_0;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderer_Public_ScriptableRenderer_Int32_0;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_get_scriptableRendererData_Internal_get_ScriptableRendererData_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalLightsCookieFormat_Internal_get_GraphicsFormat_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalLightsCookieResolution_Internal_get_Vector2Int_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_get_rendererIndexList_Internal_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsCameraDepthTexture_Public_get_Boolean_0;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr_set_supportsCameraDepthTexture_Public_set_Void_Boolean_0;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsCameraOpaqueTexture_Public_get_Boolean_0;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_set_supportsCameraOpaqueTexture_Public_set_Void_Boolean_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr_get_opaqueDownsampling_Public_get_Downsampling_0;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsTerrainHoles_Public_get_Boolean_0;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeMethodInfoPtr_get_storeActionsOptimization_Public_get_StoreActionsOptimization_0;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeMethodInfoPtr_set_storeActionsOptimization_Public_set_Void_StoreActionsOptimization_0;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsHDR_Public_get_Boolean_0;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_set_supportsHDR_Public_set_Void_Boolean_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_get_msaaSampleCount_Public_get_Int32_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_set_msaaSampleCount_Public_set_Void_Int32_0;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_get_renderScale_Public_get_Single_0;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr_set_renderScale_Public_set_Void_Single_0;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeMethodInfoPtr_get_upscalingFilter_Public_get_UpscalingFilterSelection_0;

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeMethodInfoPtr_set_upscalingFilter_Public_set_Void_UpscalingFilterSelection_0;

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeMethodInfoPtr_get_fsrOverrideSharpness_Public_get_Boolean_0;

		// Token: 0x0400053F RID: 1343
		private static readonly IntPtr NativeMethodInfoPtr_set_fsrOverrideSharpness_Public_set_Void_Boolean_0;

		// Token: 0x04000540 RID: 1344
		private static readonly IntPtr NativeMethodInfoPtr_get_fsrSharpness_Public_get_Single_0;

		// Token: 0x04000541 RID: 1345
		private static readonly IntPtr NativeMethodInfoPtr_set_fsrSharpness_Public_set_Void_Single_0;

		// Token: 0x04000542 RID: 1346
		private static readonly IntPtr NativeMethodInfoPtr_get_mainLightRenderingMode_Public_get_LightRenderingMode_0;

		// Token: 0x04000543 RID: 1347
		private static readonly IntPtr NativeMethodInfoPtr_set_mainLightRenderingMode_Internal_set_Void_LightRenderingMode_0;

		// Token: 0x04000544 RID: 1348
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsMainLightShadows_Public_get_Boolean_0;

		// Token: 0x04000545 RID: 1349
		private static readonly IntPtr NativeMethodInfoPtr_set_supportsMainLightShadows_Internal_set_Void_Boolean_0;

		// Token: 0x04000546 RID: 1350
		private static readonly IntPtr NativeMethodInfoPtr_get_mainLightShadowmapResolution_Public_get_Int32_0;

		// Token: 0x04000547 RID: 1351
		private static readonly IntPtr NativeMethodInfoPtr_set_mainLightShadowmapResolution_Internal_set_Void_Int32_0;

		// Token: 0x04000548 RID: 1352
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalLightsRenderingMode_Public_get_LightRenderingMode_0;

		// Token: 0x04000549 RID: 1353
		private static readonly IntPtr NativeMethodInfoPtr_set_additionalLightsRenderingMode_Internal_set_Void_LightRenderingMode_0;

		// Token: 0x0400054A RID: 1354
		private static readonly IntPtr NativeMethodInfoPtr_get_maxAdditionalLightsCount_Public_get_Int32_0;

		// Token: 0x0400054B RID: 1355
		private static readonly IntPtr NativeMethodInfoPtr_set_maxAdditionalLightsCount_Public_set_Void_Int32_0;

		// Token: 0x0400054C RID: 1356
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsAdditionalLightShadows_Public_get_Boolean_0;

		// Token: 0x0400054D RID: 1357
		private static readonly IntPtr NativeMethodInfoPtr_set_supportsAdditionalLightShadows_Internal_set_Void_Boolean_0;

		// Token: 0x0400054E RID: 1358
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalLightsShadowmapResolution_Public_get_Int32_0;

		// Token: 0x0400054F RID: 1359
		private static readonly IntPtr NativeMethodInfoPtr_set_additionalLightsShadowmapResolution_Internal_set_Void_Int32_0;

		// Token: 0x04000550 RID: 1360
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalLightsShadowResolutionTierLow_Public_get_Int32_0;

		// Token: 0x04000551 RID: 1361
		private static readonly IntPtr NativeMethodInfoPtr_set_additionalLightsShadowResolutionTierLow_Internal_set_Void_Int32_0;

		// Token: 0x04000552 RID: 1362
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalLightsShadowResolutionTierMedium_Public_get_Int32_0;

		// Token: 0x04000553 RID: 1363
		private static readonly IntPtr NativeMethodInfoPtr_set_additionalLightsShadowResolutionTierMedium_Internal_set_Void_Int32_0;

		// Token: 0x04000554 RID: 1364
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalLightsShadowResolutionTierHigh_Public_get_Int32_0;

		// Token: 0x04000555 RID: 1365
		private static readonly IntPtr NativeMethodInfoPtr_set_additionalLightsShadowResolutionTierHigh_Internal_set_Void_Int32_0;

		// Token: 0x04000556 RID: 1366
		private static readonly IntPtr NativeMethodInfoPtr_GetAdditionalLightsShadowResolution_Internal_Int32_Int32_0;

		// Token: 0x04000557 RID: 1367
		private static readonly IntPtr NativeMethodInfoPtr_get_reflectionProbeBlending_Public_get_Boolean_0;

		// Token: 0x04000558 RID: 1368
		private static readonly IntPtr NativeMethodInfoPtr_set_reflectionProbeBlending_Internal_set_Void_Boolean_0;

		// Token: 0x04000559 RID: 1369
		private static readonly IntPtr NativeMethodInfoPtr_get_reflectionProbeBoxProjection_Public_get_Boolean_0;

		// Token: 0x0400055A RID: 1370
		private static readonly IntPtr NativeMethodInfoPtr_set_reflectionProbeBoxProjection_Internal_set_Void_Boolean_0;

		// Token: 0x0400055B RID: 1371
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowDistance_Public_get_Single_0;

		// Token: 0x0400055C RID: 1372
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowDistance_Public_set_Void_Single_0;

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowCascadeCount_Public_get_Int32_0;

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowCascadeCount_Public_set_Void_Int32_0;

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeMethodInfoPtr_get_cascade2Split_Public_get_Single_0;

		// Token: 0x04000560 RID: 1376
		private static readonly IntPtr NativeMethodInfoPtr_set_cascade2Split_Internal_set_Void_Single_0;

		// Token: 0x04000561 RID: 1377
		private static readonly IntPtr NativeMethodInfoPtr_get_cascade3Split_Public_get_Vector2_0;

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeMethodInfoPtr_set_cascade3Split_Internal_set_Void_Vector2_0;

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeMethodInfoPtr_get_cascade4Split_Public_get_Vector3_0;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeMethodInfoPtr_set_cascade4Split_Internal_set_Void_Vector3_0;

		// Token: 0x04000565 RID: 1381
		private static readonly IntPtr NativeMethodInfoPtr_get_cascadeBorder_Public_get_Single_0;

		// Token: 0x04000566 RID: 1382
		private static readonly IntPtr NativeMethodInfoPtr_set_cascadeBorder_Public_set_Void_Single_0;

		// Token: 0x04000567 RID: 1383
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowDepthBias_Public_get_Single_0;

		// Token: 0x04000568 RID: 1384
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowDepthBias_Public_set_Void_Single_0;

		// Token: 0x04000569 RID: 1385
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowNormalBias_Public_get_Single_0;

		// Token: 0x0400056A RID: 1386
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowNormalBias_Public_set_Void_Single_0;

		// Token: 0x0400056B RID: 1387
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsSoftShadows_Public_get_Boolean_0;

		// Token: 0x0400056C RID: 1388
		private static readonly IntPtr NativeMethodInfoPtr_set_supportsSoftShadows_Internal_set_Void_Boolean_0;

		// Token: 0x0400056D RID: 1389
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsDynamicBatching_Public_get_Boolean_0;

		// Token: 0x0400056E RID: 1390
		private static readonly IntPtr NativeMethodInfoPtr_set_supportsDynamicBatching_Public_set_Void_Boolean_0;

		// Token: 0x0400056F RID: 1391
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsMixedLighting_Public_get_Boolean_0;

		// Token: 0x04000570 RID: 1392
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsLightLayers_Public_get_Boolean_0;

		// Token: 0x04000571 RID: 1393
		private static readonly IntPtr NativeMethodInfoPtr_get_shaderVariantLogLevel_Public_get_ShaderVariantLogLevel_0;

		// Token: 0x04000572 RID: 1394
		private static readonly IntPtr NativeMethodInfoPtr_set_shaderVariantLogLevel_Public_set_Void_ShaderVariantLogLevel_0;

		// Token: 0x04000573 RID: 1395
		private static readonly IntPtr NativeMethodInfoPtr_get_volumeFrameworkUpdateMode_Public_get_VolumeFrameworkUpdateMode_0;

		// Token: 0x04000574 RID: 1396
		private static readonly IntPtr NativeMethodInfoPtr_get_debugLevel_Public_get_PipelineDebugLevel_0;

		// Token: 0x04000575 RID: 1397
		private static readonly IntPtr NativeMethodInfoPtr_get_useSRPBatcher_Public_get_Boolean_0;

		// Token: 0x04000576 RID: 1398
		private static readonly IntPtr NativeMethodInfoPtr_set_useSRPBatcher_Public_set_Void_Boolean_0;

		// Token: 0x04000577 RID: 1399
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradingMode_Public_get_ColorGradingMode_0;

		// Token: 0x04000578 RID: 1400
		private static readonly IntPtr NativeMethodInfoPtr_set_colorGradingMode_Public_set_Void_ColorGradingMode_0;

		// Token: 0x04000579 RID: 1401
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradingLutSize_Public_get_Int32_0;

		// Token: 0x0400057A RID: 1402
		private static readonly IntPtr NativeMethodInfoPtr_set_colorGradingLutSize_Public_set_Void_Int32_0;

		// Token: 0x0400057B RID: 1403
		private static readonly IntPtr NativeMethodInfoPtr_get_useFastSRGBLinearConversion_Public_get_Boolean_0;

		// Token: 0x0400057C RID: 1404
		private static readonly IntPtr NativeMethodInfoPtr_get_useAdaptivePerformance_Public_get_Boolean_0;

		// Token: 0x0400057D RID: 1405
		private static readonly IntPtr NativeMethodInfoPtr_set_useAdaptivePerformance_Public_set_Void_Boolean_0;

		// Token: 0x0400057E RID: 1406
		private static readonly IntPtr NativeMethodInfoPtr_get_conservativeEnclosingSphere_Public_get_Boolean_0;

		// Token: 0x0400057F RID: 1407
		private static readonly IntPtr NativeMethodInfoPtr_set_conservativeEnclosingSphere_Public_set_Void_Boolean_0;

		// Token: 0x04000580 RID: 1408
		private static readonly IntPtr NativeMethodInfoPtr_get_numIterationsEnclosingSphere_Public_get_Int32_0;

		// Token: 0x04000581 RID: 1409
		private static readonly IntPtr NativeMethodInfoPtr_set_numIterationsEnclosingSphere_Public_set_Void_Int32_0;

		// Token: 0x04000582 RID: 1410
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultMaterial_Public_Virtual_get_Material_0;

		// Token: 0x04000583 RID: 1411
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultParticleMaterial_Public_Virtual_get_Material_0;

		// Token: 0x04000584 RID: 1412
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultLineMaterial_Public_Virtual_get_Material_0;

		// Token: 0x04000585 RID: 1413
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultTerrainMaterial_Public_Virtual_get_Material_0;

		// Token: 0x04000586 RID: 1414
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultUIMaterial_Public_Virtual_get_Material_0;

		// Token: 0x04000587 RID: 1415
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultUIOverdrawMaterial_Public_Virtual_get_Material_0;

		// Token: 0x04000588 RID: 1416
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultUIETC1SupportedMaterial_Public_Virtual_get_Material_0;

		// Token: 0x04000589 RID: 1417
		private static readonly IntPtr NativeMethodInfoPtr_get_default2DMaterial_Public_Virtual_get_Material_0;

		// Token: 0x0400058A RID: 1418
		private static readonly IntPtr NativeMethodInfoPtr_get_default2DMaskMaterial_Public_Virtual_get_Material_0;

		// Token: 0x0400058B RID: 1419
		private static readonly IntPtr NativeMethodInfoPtr_get_decalMaterial_Public_get_Material_0;

		// Token: 0x0400058C RID: 1420
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultShader_Public_Virtual_get_Shader_0;

		// Token: 0x0400058D RID: 1421
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingLayerMaskNames_Public_Virtual_get_Il2CppStringArray_0;

		// Token: 0x0400058E RID: 1422
		private static readonly IntPtr NativeMethodInfoPtr_get_prefixedRenderingLayerMaskNames_Public_Virtual_get_Il2CppStringArray_0;

		// Token: 0x0400058F RID: 1423
		private static readonly IntPtr NativeMethodInfoPtr_get_lightLayerMaskNames_Public_get_Il2CppStringArray_0;

		// Token: 0x04000590 RID: 1424
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000591 RID: 1425
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000592 RID: 1426
		private static readonly IntPtr NativeMethodInfoPtr_ValidateShadowBias_Private_Single_Single_0;

		// Token: 0x04000593 RID: 1427
		private static readonly IntPtr NativeMethodInfoPtr_ValidatePerObjectLights_Private_Int32_Int32_0;

		// Token: 0x04000594 RID: 1428
		private static readonly IntPtr NativeMethodInfoPtr_ValidateRenderScale_Private_Single_Single_0;

		// Token: 0x04000595 RID: 1429
		private static readonly IntPtr NativeMethodInfoPtr_ValidateRendererDataList_Internal_Boolean_Boolean_0;

		// Token: 0x04000596 RID: 1430
		private static readonly IntPtr NativeMethodInfoPtr_ValidateRendererData_Internal_Boolean_Int32_0;

		// Token: 0x04000597 RID: 1431
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowCascadeOption_Public_get_ShadowCascadesOption_0;

		// Token: 0x04000598 RID: 1432
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowCascadeOption_Public_set_Void_ShadowCascadesOption_0;

		// Token: 0x04000599 RID: 1433
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
