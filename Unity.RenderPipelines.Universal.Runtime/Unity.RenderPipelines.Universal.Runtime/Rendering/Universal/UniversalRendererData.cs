using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000167 RID: 359
	[Serializable]
	public class UniversalRendererData : ScriptableRendererData
	{
		// Token: 0x06001455 RID: 5205 RVA: 0x0005B334 File Offset: 0x00059534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737545, XrefRangeEnd = 737550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ScriptableRenderer Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRendererData.NativeMethodInfoPtr_Create_Protected_Virtual_ScriptableRenderer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr3) : null;
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x0005B398 File Offset: 0x00059598
		// (set) Token: 0x06001457 RID: 5207 RVA: 0x0005B3E8 File Offset: 0x000595E8
		public unsafe LayerMask opaqueLayerMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_opaqueLayerMask_Public_get_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737550, XrefRangeEnd = 737551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_opaqueLayerMask_Public_set_Void_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x0005B43C File Offset: 0x0005963C
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x0005B48C File Offset: 0x0005968C
		public unsafe LayerMask transparentLayerMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_transparentLayerMask_Public_get_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737551, XrefRangeEnd = 737552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_transparentLayerMask_Public_set_Void_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x0005B4E0 File Offset: 0x000596E0
		// (set) Token: 0x0600145B RID: 5211 RVA: 0x0005B538 File Offset: 0x00059738
		public unsafe StencilStateData defaultStencilState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_defaultStencilState_Public_get_StencilStateData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StencilStateData>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737552, XrefRangeEnd = 737554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_defaultStencilState_Public_set_Void_StencilStateData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x0005B594 File Offset: 0x00059794
		// (set) Token: 0x0600145D RID: 5213 RVA: 0x0005B5E4 File Offset: 0x000597E4
		public unsafe bool shadowTransparentReceive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_shadowTransparentReceive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737554, XrefRangeEnd = 737555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_shadowTransparentReceive_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x0005B638 File Offset: 0x00059838
		// (set) Token: 0x0600145F RID: 5215 RVA: 0x0005B688 File Offset: 0x00059888
		public unsafe RenderingMode renderingMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498375, RefRangeEnd = 498376, XrefRangeStart = 498375, XrefRangeEnd = 498376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_renderingMode_Public_get_RenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737555, XrefRangeEnd = 737556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_renderingMode_Public_set_Void_RenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x0005B6DC File Offset: 0x000598DC
		// (set) Token: 0x06001461 RID: 5217 RVA: 0x0005B72C File Offset: 0x0005992C
		public unsafe DepthPrimingMode depthPrimingMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_depthPrimingMode_Public_get_DepthPrimingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737556, XrefRangeEnd = 737557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_depthPrimingMode_Public_set_Void_DepthPrimingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x0005B780 File Offset: 0x00059980
		// (set) Token: 0x06001463 RID: 5219 RVA: 0x0005B7D0 File Offset: 0x000599D0
		public unsafe CopyDepthMode copyDepthMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_copyDepthMode_Public_get_CopyDepthMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737557, XrefRangeEnd = 737558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_copyDepthMode_Public_set_Void_CopyDepthMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x0005B824 File Offset: 0x00059A24
		// (set) Token: 0x06001465 RID: 5221 RVA: 0x0005B874 File Offset: 0x00059A74
		public unsafe bool accurateGbufferNormals
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_accurateGbufferNormals_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737558, XrefRangeEnd = 737559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_accurateGbufferNormals_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x0005B8C8 File Offset: 0x00059AC8
		// (set) Token: 0x06001467 RID: 5223 RVA: 0x0005B918 File Offset: 0x00059B18
		public unsafe bool clusteredRendering
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_clusteredRendering_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737559, XrefRangeEnd = 737560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_clusteredRendering_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x0005B96C File Offset: 0x00059B6C
		// (set) Token: 0x06001469 RID: 5225 RVA: 0x0005B9BC File Offset: 0x00059BBC
		public unsafe TileSize tileSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_tileSize_Internal_get_TileSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737560, XrefRangeEnd = 737561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_tileSize_Internal_set_Void_TileSize_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x0005BA10 File Offset: 0x00059C10
		// (set) Token: 0x0600146B RID: 5227 RVA: 0x0005BA60 File Offset: 0x00059C60
		public unsafe IntermediateTextureMode intermediateTextureMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_get_intermediateTextureMode_Public_get_IntermediateTextureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737561, XrefRangeEnd = 737562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_set_intermediateTextureMode_Public_set_Void_IntermediateTextureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0005BAB4 File Offset: 0x00059CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737562, XrefRangeEnd = 737564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRendererData.NativeMethodInfoPtr_OnValidate_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x0005BB04 File Offset: 0x00059D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737564, XrefRangeEnd = 737565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniversalRendererData.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x0005BB54 File Offset: 0x00059D54
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReloadAllNullProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_ReloadAllNullProperties_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x0005BB98 File Offset: 0x00059D98
		[CallerCount(0)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x0005BBDC File Offset: 0x00059DDC
		[CallerCount(0)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0005BC20 File Offset: 0x00059E20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737565, XrefRangeEnd = 737574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalRendererData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x0005BC6C File Offset: 0x00059E6C
		// Note: this type is marked as 'beforefieldinit'.
		static UniversalRendererData()
		{
			Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "UniversalRendererData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr);
			UniversalRendererData.NativeFieldInfoPtr_postProcessData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "postProcessData");
			UniversalRendererData.NativeFieldInfoPtr_xrSystemData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "xrSystemData");
			UniversalRendererData.NativeFieldInfoPtr_shaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "shaders");
			UniversalRendererData.NativeFieldInfoPtr_k_LatestAssetVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "k_LatestAssetVersion");
			UniversalRendererData.NativeFieldInfoPtr_m_AssetVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_AssetVersion");
			UniversalRendererData.NativeFieldInfoPtr_m_OpaqueLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_OpaqueLayerMask");
			UniversalRendererData.NativeFieldInfoPtr_m_TransparentLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_TransparentLayerMask");
			UniversalRendererData.NativeFieldInfoPtr_m_DefaultStencilState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_DefaultStencilState");
			UniversalRendererData.NativeFieldInfoPtr_m_ShadowTransparentReceive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_ShadowTransparentReceive");
			UniversalRendererData.NativeFieldInfoPtr_m_RenderingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_RenderingMode");
			UniversalRendererData.NativeFieldInfoPtr_m_DepthPrimingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_DepthPrimingMode");
			UniversalRendererData.NativeFieldInfoPtr_m_CopyDepthMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_CopyDepthMode");
			UniversalRendererData.NativeFieldInfoPtr_m_AccurateGbufferNormals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_AccurateGbufferNormals");
			UniversalRendererData.NativeFieldInfoPtr_m_ClusteredRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_ClusteredRendering");
			UniversalRendererData.NativeFieldInfoPtr_k_DefaultTileSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "k_DefaultTileSize");
			UniversalRendererData.NativeFieldInfoPtr_m_TileSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_TileSize");
			UniversalRendererData.NativeFieldInfoPtr_m_IntermediateTextureMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "m_IntermediateTextureMode");
			UniversalRendererData.NativeMethodInfoPtr_Create_Protected_Virtual_ScriptableRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665192);
			UniversalRendererData.NativeMethodInfoPtr_get_opaqueLayerMask_Public_get_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665193);
			UniversalRendererData.NativeMethodInfoPtr_set_opaqueLayerMask_Public_set_Void_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665194);
			UniversalRendererData.NativeMethodInfoPtr_get_transparentLayerMask_Public_get_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665195);
			UniversalRendererData.NativeMethodInfoPtr_set_transparentLayerMask_Public_set_Void_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665196);
			UniversalRendererData.NativeMethodInfoPtr_get_defaultStencilState_Public_get_StencilStateData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665197);
			UniversalRendererData.NativeMethodInfoPtr_set_defaultStencilState_Public_set_Void_StencilStateData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665198);
			UniversalRendererData.NativeMethodInfoPtr_get_shadowTransparentReceive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665199);
			UniversalRendererData.NativeMethodInfoPtr_set_shadowTransparentReceive_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665200);
			UniversalRendererData.NativeMethodInfoPtr_get_renderingMode_Public_get_RenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665201);
			UniversalRendererData.NativeMethodInfoPtr_set_renderingMode_Public_set_Void_RenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665202);
			UniversalRendererData.NativeMethodInfoPtr_get_depthPrimingMode_Public_get_DepthPrimingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665203);
			UniversalRendererData.NativeMethodInfoPtr_set_depthPrimingMode_Public_set_Void_DepthPrimingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665204);
			UniversalRendererData.NativeMethodInfoPtr_get_copyDepthMode_Public_get_CopyDepthMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665205);
			UniversalRendererData.NativeMethodInfoPtr_set_copyDepthMode_Public_set_Void_CopyDepthMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665206);
			UniversalRendererData.NativeMethodInfoPtr_get_accurateGbufferNormals_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665207);
			UniversalRendererData.NativeMethodInfoPtr_set_accurateGbufferNormals_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665208);
			UniversalRendererData.NativeMethodInfoPtr_get_clusteredRendering_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665209);
			UniversalRendererData.NativeMethodInfoPtr_set_clusteredRendering_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665210);
			UniversalRendererData.NativeMethodInfoPtr_get_tileSize_Internal_get_TileSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665211);
			UniversalRendererData.NativeMethodInfoPtr_set_tileSize_Internal_set_Void_TileSize_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665212);
			UniversalRendererData.NativeMethodInfoPtr_get_intermediateTextureMode_Public_get_IntermediateTextureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665213);
			UniversalRendererData.NativeMethodInfoPtr_set_intermediateTextureMode_Public_set_Void_IntermediateTextureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665214);
			UniversalRendererData.NativeMethodInfoPtr_OnValidate_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665215);
			UniversalRendererData.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665216);
			UniversalRendererData.NativeMethodInfoPtr_ReloadAllNullProperties_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665217);
			UniversalRendererData.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665218);
			UniversalRendererData.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665219);
			UniversalRendererData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, 100665220);
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x00018D88 File Offset: 0x00016F88
		public UniversalRendererData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001474 RID: 5236 RVA: 0x0005C034 File Offset: 0x0005A234
		// (set) Token: 0x06001475 RID: 5237 RVA: 0x0005C068 File Offset: 0x0005A268
		public unsafe PostProcessData postProcessData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_postProcessData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_postProcessData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x0005C090 File Offset: 0x0005A290
		// (set) Token: 0x06001477 RID: 5239 RVA: 0x0005C0C4 File Offset: 0x0005A2C4
		public unsafe XRSystemData xrSystemData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_xrSystemData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRSystemData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_xrSystemData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x0005C0EC File Offset: 0x0005A2EC
		// (set) Token: 0x06001479 RID: 5241 RVA: 0x0005C120 File Offset: 0x0005A320
		public unsafe UniversalRendererData.ShaderResources shaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_shaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRendererData.ShaderResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_shaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x0005C148 File Offset: 0x0005A348
		// (set) Token: 0x0600147B RID: 5243 RVA: 0x0005C166 File Offset: 0x0005A366
		public unsafe static int k_LatestAssetVersion
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRendererData.NativeFieldInfoPtr_k_LatestAssetVersion, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRendererData.NativeFieldInfoPtr_k_LatestAssetVersion, (void*)(&value));
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x0600147C RID: 5244 RVA: 0x0005C178 File Offset: 0x0005A378
		// (set) Token: 0x0600147D RID: 5245 RVA: 0x0005C1A0 File Offset: 0x0005A3A0
		public unsafe int m_AssetVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_AssetVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_AssetVersion)) = value;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x0005C1C4 File Offset: 0x0005A3C4
		// (set) Token: 0x0600147F RID: 5247 RVA: 0x0005C1EC File Offset: 0x0005A3EC
		public unsafe LayerMask m_OpaqueLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_OpaqueLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_OpaqueLayerMask)) = value;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x0005C210 File Offset: 0x0005A410
		// (set) Token: 0x06001481 RID: 5249 RVA: 0x0005C238 File Offset: 0x0005A438
		public unsafe LayerMask m_TransparentLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_TransparentLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_TransparentLayerMask)) = value;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001482 RID: 5250 RVA: 0x0005C25C File Offset: 0x0005A45C
		// (set) Token: 0x06001483 RID: 5251 RVA: 0x0005C290 File Offset: 0x0005A490
		public unsafe StencilStateData m_DefaultStencilState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_DefaultStencilState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StencilStateData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_DefaultStencilState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x0005C2B8 File Offset: 0x0005A4B8
		// (set) Token: 0x06001485 RID: 5253 RVA: 0x0005C2E0 File Offset: 0x0005A4E0
		public unsafe bool m_ShadowTransparentReceive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_ShadowTransparentReceive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_ShadowTransparentReceive)) = value;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x0005C304 File Offset: 0x0005A504
		// (set) Token: 0x06001487 RID: 5255 RVA: 0x0005C32C File Offset: 0x0005A52C
		public unsafe RenderingMode m_RenderingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_RenderingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_RenderingMode)) = value;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001488 RID: 5256 RVA: 0x0005C350 File Offset: 0x0005A550
		// (set) Token: 0x06001489 RID: 5257 RVA: 0x0005C378 File Offset: 0x0005A578
		public unsafe DepthPrimingMode m_DepthPrimingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_DepthPrimingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_DepthPrimingMode)) = value;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x0600148A RID: 5258 RVA: 0x0005C39C File Offset: 0x0005A59C
		// (set) Token: 0x0600148B RID: 5259 RVA: 0x0005C3C4 File Offset: 0x0005A5C4
		public unsafe CopyDepthMode m_CopyDepthMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_CopyDepthMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_CopyDepthMode)) = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x0005C3E8 File Offset: 0x0005A5E8
		// (set) Token: 0x0600148D RID: 5261 RVA: 0x0005C410 File Offset: 0x0005A610
		public unsafe bool m_AccurateGbufferNormals
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_AccurateGbufferNormals);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_AccurateGbufferNormals)) = value;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x0005C434 File Offset: 0x0005A634
		// (set) Token: 0x0600148F RID: 5263 RVA: 0x0005C45C File Offset: 0x0005A65C
		public unsafe bool m_ClusteredRendering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_ClusteredRendering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_ClusteredRendering)) = value;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x0005C480 File Offset: 0x0005A680
		// (set) Token: 0x06001491 RID: 5265 RVA: 0x0005C49E File Offset: 0x0005A69E
		public unsafe static TileSize k_DefaultTileSize
		{
			get
			{
				TileSize tileSize;
				IL2CPP.il2cpp_field_static_get_value(UniversalRendererData.NativeFieldInfoPtr_k_DefaultTileSize, (void*)(&tileSize));
				return tileSize;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRendererData.NativeFieldInfoPtr_k_DefaultTileSize, (void*)(&value));
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x0005C4B0 File Offset: 0x0005A6B0
		// (set) Token: 0x06001493 RID: 5267 RVA: 0x0005C4D8 File Offset: 0x0005A6D8
		public unsafe TileSize m_TileSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_TileSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_TileSize)) = value;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x0005C4FC File Offset: 0x0005A6FC
		// (set) Token: 0x06001495 RID: 5269 RVA: 0x0005C524 File Offset: 0x0005A724
		public unsafe IntermediateTextureMode m_IntermediateTextureMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_IntermediateTextureMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.NativeFieldInfoPtr_m_IntermediateTextureMode)) = value;
			}
		}

		// Token: 0x04000EB3 RID: 3763
		private static readonly IntPtr NativeFieldInfoPtr_postProcessData;

		// Token: 0x04000EB4 RID: 3764
		private static readonly IntPtr NativeFieldInfoPtr_xrSystemData;

		// Token: 0x04000EB5 RID: 3765
		private static readonly IntPtr NativeFieldInfoPtr_shaders;

		// Token: 0x04000EB6 RID: 3766
		private static readonly IntPtr NativeFieldInfoPtr_k_LatestAssetVersion;

		// Token: 0x04000EB7 RID: 3767
		private static readonly IntPtr NativeFieldInfoPtr_m_AssetVersion;

		// Token: 0x04000EB8 RID: 3768
		private static readonly IntPtr NativeFieldInfoPtr_m_OpaqueLayerMask;

		// Token: 0x04000EB9 RID: 3769
		private static readonly IntPtr NativeFieldInfoPtr_m_TransparentLayerMask;

		// Token: 0x04000EBA RID: 3770
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultStencilState;

		// Token: 0x04000EBB RID: 3771
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowTransparentReceive;

		// Token: 0x04000EBC RID: 3772
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderingMode;

		// Token: 0x04000EBD RID: 3773
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthPrimingMode;

		// Token: 0x04000EBE RID: 3774
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyDepthMode;

		// Token: 0x04000EBF RID: 3775
		private static readonly IntPtr NativeFieldInfoPtr_m_AccurateGbufferNormals;

		// Token: 0x04000EC0 RID: 3776
		private static readonly IntPtr NativeFieldInfoPtr_m_ClusteredRendering;

		// Token: 0x04000EC1 RID: 3777
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultTileSize;

		// Token: 0x04000EC2 RID: 3778
		private static readonly IntPtr NativeFieldInfoPtr_m_TileSize;

		// Token: 0x04000EC3 RID: 3779
		private static readonly IntPtr NativeFieldInfoPtr_m_IntermediateTextureMode;

		// Token: 0x04000EC4 RID: 3780
		private static readonly IntPtr NativeMethodInfoPtr_Create_Protected_Virtual_ScriptableRenderer_0;

		// Token: 0x04000EC5 RID: 3781
		private static readonly IntPtr NativeMethodInfoPtr_get_opaqueLayerMask_Public_get_LayerMask_0;

		// Token: 0x04000EC6 RID: 3782
		private static readonly IntPtr NativeMethodInfoPtr_set_opaqueLayerMask_Public_set_Void_LayerMask_0;

		// Token: 0x04000EC7 RID: 3783
		private static readonly IntPtr NativeMethodInfoPtr_get_transparentLayerMask_Public_get_LayerMask_0;

		// Token: 0x04000EC8 RID: 3784
		private static readonly IntPtr NativeMethodInfoPtr_set_transparentLayerMask_Public_set_Void_LayerMask_0;

		// Token: 0x04000EC9 RID: 3785
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultStencilState_Public_get_StencilStateData_0;

		// Token: 0x04000ECA RID: 3786
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultStencilState_Public_set_Void_StencilStateData_0;

		// Token: 0x04000ECB RID: 3787
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowTransparentReceive_Public_get_Boolean_0;

		// Token: 0x04000ECC RID: 3788
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowTransparentReceive_Public_set_Void_Boolean_0;

		// Token: 0x04000ECD RID: 3789
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingMode_Public_get_RenderingMode_0;

		// Token: 0x04000ECE RID: 3790
		private static readonly IntPtr NativeMethodInfoPtr_set_renderingMode_Public_set_Void_RenderingMode_0;

		// Token: 0x04000ECF RID: 3791
		private static readonly IntPtr NativeMethodInfoPtr_get_depthPrimingMode_Public_get_DepthPrimingMode_0;

		// Token: 0x04000ED0 RID: 3792
		private static readonly IntPtr NativeMethodInfoPtr_set_depthPrimingMode_Public_set_Void_DepthPrimingMode_0;

		// Token: 0x04000ED1 RID: 3793
		private static readonly IntPtr NativeMethodInfoPtr_get_copyDepthMode_Public_get_CopyDepthMode_0;

		// Token: 0x04000ED2 RID: 3794
		private static readonly IntPtr NativeMethodInfoPtr_set_copyDepthMode_Public_set_Void_CopyDepthMode_0;

		// Token: 0x04000ED3 RID: 3795
		private static readonly IntPtr NativeMethodInfoPtr_get_accurateGbufferNormals_Public_get_Boolean_0;

		// Token: 0x04000ED4 RID: 3796
		private static readonly IntPtr NativeMethodInfoPtr_set_accurateGbufferNormals_Public_set_Void_Boolean_0;

		// Token: 0x04000ED5 RID: 3797
		private static readonly IntPtr NativeMethodInfoPtr_get_clusteredRendering_Internal_get_Boolean_0;

		// Token: 0x04000ED6 RID: 3798
		private static readonly IntPtr NativeMethodInfoPtr_set_clusteredRendering_Internal_set_Void_Boolean_0;

		// Token: 0x04000ED7 RID: 3799
		private static readonly IntPtr NativeMethodInfoPtr_get_tileSize_Internal_get_TileSize_0;

		// Token: 0x04000ED8 RID: 3800
		private static readonly IntPtr NativeMethodInfoPtr_set_tileSize_Internal_set_Void_TileSize_0;

		// Token: 0x04000ED9 RID: 3801
		private static readonly IntPtr NativeMethodInfoPtr_get_intermediateTextureMode_Public_get_IntermediateTextureMode_0;

		// Token: 0x04000EDA RID: 3802
		private static readonly IntPtr NativeMethodInfoPtr_set_intermediateTextureMode_Public_set_Void_IntermediateTextureMode_0;

		// Token: 0x04000EDB RID: 3803
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Protected_Virtual_Void_0;

		// Token: 0x04000EDC RID: 3804
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04000EDD RID: 3805
		private static readonly IntPtr NativeMethodInfoPtr_ReloadAllNullProperties_Private_Void_0;

		// Token: 0x04000EDE RID: 3806
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000EDF RID: 3807
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000EE0 RID: 3808
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000168 RID: 360
		[Serializable]
		public sealed class ShaderResources : Object
		{
			// Token: 0x06001496 RID: 5270 RVA: 0x0005C548 File Offset: 0x0005A748
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShaderResources()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRendererData.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001497 RID: 5271 RVA: 0x0005C594 File Offset: 0x0005A794
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderResources()
			{
				Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRendererData>.NativeClassPtr, "ShaderResources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr);
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_blitPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "blitPS");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_copyDepthPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "copyDepthPS");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_screenSpaceShadowPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "screenSpaceShadowPS");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_samplingPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "samplingPS");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_stencilDeferredPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "stencilDeferredPS");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_fallbackErrorPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "fallbackErrorPS");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_materialErrorPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "materialErrorPS");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "coreBlitPS");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitColorAndDepthPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "coreBlitColorAndDepthPS");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_cameraMotionVector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "cameraMotionVector");
				UniversalRendererData.ShaderResources.NativeFieldInfoPtr_objectMotionVector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, "objectMotionVector");
				UniversalRendererData.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRendererData.ShaderResources>.NativeClassPtr, 100665221);
			}

			// Token: 0x06001498 RID: 5272 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderResources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000737 RID: 1847
			// (get) Token: 0x06001499 RID: 5273 RVA: 0x0005C6B0 File Offset: 0x0005A8B0
			// (set) Token: 0x0600149A RID: 5274 RVA: 0x0005C6E4 File Offset: 0x0005A8E4
			public unsafe Shader blitPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_blitPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_blitPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000738 RID: 1848
			// (get) Token: 0x0600149B RID: 5275 RVA: 0x0005C70C File Offset: 0x0005A90C
			// (set) Token: 0x0600149C RID: 5276 RVA: 0x0005C740 File Offset: 0x0005A940
			public unsafe Shader copyDepthPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_copyDepthPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_copyDepthPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000739 RID: 1849
			// (get) Token: 0x0600149D RID: 5277 RVA: 0x0005C768 File Offset: 0x0005A968
			// (set) Token: 0x0600149E RID: 5278 RVA: 0x0005C79C File Offset: 0x0005A99C
			public unsafe Shader screenSpaceShadowPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_screenSpaceShadowPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_screenSpaceShadowPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700073A RID: 1850
			// (get) Token: 0x0600149F RID: 5279 RVA: 0x0005C7C4 File Offset: 0x0005A9C4
			// (set) Token: 0x060014A0 RID: 5280 RVA: 0x0005C7F8 File Offset: 0x0005A9F8
			public unsafe Shader samplingPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_samplingPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_samplingPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700073B RID: 1851
			// (get) Token: 0x060014A1 RID: 5281 RVA: 0x0005C820 File Offset: 0x0005AA20
			// (set) Token: 0x060014A2 RID: 5282 RVA: 0x0005C854 File Offset: 0x0005AA54
			public unsafe Shader stencilDeferredPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_stencilDeferredPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_stencilDeferredPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700073C RID: 1852
			// (get) Token: 0x060014A3 RID: 5283 RVA: 0x0005C87C File Offset: 0x0005AA7C
			// (set) Token: 0x060014A4 RID: 5284 RVA: 0x0005C8B0 File Offset: 0x0005AAB0
			public unsafe Shader fallbackErrorPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_fallbackErrorPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_fallbackErrorPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700073D RID: 1853
			// (get) Token: 0x060014A5 RID: 5285 RVA: 0x0005C8D8 File Offset: 0x0005AAD8
			// (set) Token: 0x060014A6 RID: 5286 RVA: 0x0005C90C File Offset: 0x0005AB0C
			public unsafe Shader materialErrorPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_materialErrorPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_materialErrorPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700073E RID: 1854
			// (get) Token: 0x060014A7 RID: 5287 RVA: 0x0005C934 File Offset: 0x0005AB34
			// (set) Token: 0x060014A8 RID: 5288 RVA: 0x0005C968 File Offset: 0x0005AB68
			public unsafe Shader coreBlitPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700073F RID: 1855
			// (get) Token: 0x060014A9 RID: 5289 RVA: 0x0005C990 File Offset: 0x0005AB90
			// (set) Token: 0x060014AA RID: 5290 RVA: 0x0005C9C4 File Offset: 0x0005ABC4
			public unsafe Shader coreBlitColorAndDepthPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitColorAndDepthPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitColorAndDepthPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000740 RID: 1856
			// (get) Token: 0x060014AB RID: 5291 RVA: 0x0005C9EC File Offset: 0x0005ABEC
			// (set) Token: 0x060014AC RID: 5292 RVA: 0x0005CA20 File Offset: 0x0005AC20
			public unsafe Shader cameraMotionVector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_cameraMotionVector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_cameraMotionVector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000741 RID: 1857
			// (get) Token: 0x060014AD RID: 5293 RVA: 0x0005CA48 File Offset: 0x0005AC48
			// (set) Token: 0x060014AE RID: 5294 RVA: 0x0005CA7C File Offset: 0x0005AC7C
			public unsafe Shader objectMotionVector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_objectMotionVector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRendererData.ShaderResources.NativeFieldInfoPtr_objectMotionVector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000EE1 RID: 3809
			private static readonly IntPtr NativeFieldInfoPtr_blitPS;

			// Token: 0x04000EE2 RID: 3810
			private static readonly IntPtr NativeFieldInfoPtr_copyDepthPS;

			// Token: 0x04000EE3 RID: 3811
			private static readonly IntPtr NativeFieldInfoPtr_screenSpaceShadowPS;

			// Token: 0x04000EE4 RID: 3812
			private static readonly IntPtr NativeFieldInfoPtr_samplingPS;

			// Token: 0x04000EE5 RID: 3813
			private static readonly IntPtr NativeFieldInfoPtr_stencilDeferredPS;

			// Token: 0x04000EE6 RID: 3814
			private static readonly IntPtr NativeFieldInfoPtr_fallbackErrorPS;

			// Token: 0x04000EE7 RID: 3815
			private static readonly IntPtr NativeFieldInfoPtr_materialErrorPS;

			// Token: 0x04000EE8 RID: 3816
			private static readonly IntPtr NativeFieldInfoPtr_coreBlitPS;

			// Token: 0x04000EE9 RID: 3817
			private static readonly IntPtr NativeFieldInfoPtr_coreBlitColorAndDepthPS;

			// Token: 0x04000EEA RID: 3818
			private static readonly IntPtr NativeFieldInfoPtr_cameraMotionVector;

			// Token: 0x04000EEB RID: 3819
			private static readonly IntPtr NativeFieldInfoPtr_objectMotionVector;

			// Token: 0x04000EEC RID: 3820
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
