using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000E6 RID: 230
	[Serializable]
	public class ForwardRendererData : ScriptableRendererData
	{
		// Token: 0x06000E3A RID: 3642 RVA: 0x00042014 File Offset: 0x00040214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732993, XrefRangeEnd = 733003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ScriptableRenderer Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForwardRendererData.NativeMethodInfoPtr_Create_Protected_Virtual_ScriptableRenderer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr3) : null;
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x00042078 File Offset: 0x00040278
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x000420C8 File Offset: 0x000402C8
		public unsafe LayerMask opaqueLayerMask
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733003, XrefRangeEnd = 733010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_get_opaqueLayerMask_Public_get_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733010, XrefRangeEnd = 733017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_set_opaqueLayerMask_Public_set_Void_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x0004211C File Offset: 0x0004031C
		// (set) Token: 0x06000E3E RID: 3646 RVA: 0x0004216C File Offset: 0x0004036C
		public unsafe LayerMask transparentLayerMask
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733017, XrefRangeEnd = 733024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_get_transparentLayerMask_Public_get_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733024, XrefRangeEnd = 733031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_set_transparentLayerMask_Public_set_Void_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x000421C0 File Offset: 0x000403C0
		// (set) Token: 0x06000E40 RID: 3648 RVA: 0x00042218 File Offset: 0x00040418
		public unsafe StencilStateData defaultStencilState
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733031, XrefRangeEnd = 733038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_get_defaultStencilState_Public_get_StencilStateData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StencilStateData>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733038, XrefRangeEnd = 733045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_set_defaultStencilState_Public_set_Void_StencilStateData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00042274 File Offset: 0x00040474
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x000422C4 File Offset: 0x000404C4
		public unsafe bool shadowTransparentReceive
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733045, XrefRangeEnd = 733052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_get_shadowTransparentReceive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733052, XrefRangeEnd = 733059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_set_shadowTransparentReceive_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00042318 File Offset: 0x00040518
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x00042368 File Offset: 0x00040568
		public unsafe RenderingMode renderingMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733059, XrefRangeEnd = 733066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_get_renderingMode_Public_get_RenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733066, XrefRangeEnd = 733073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_set_renderingMode_Public_set_Void_RenderingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x000423BC File Offset: 0x000405BC
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x0004240C File Offset: 0x0004060C
		public unsafe bool accurateGbufferNormals
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733073, XrefRangeEnd = 733080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_get_accurateGbufferNormals_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733080, XrefRangeEnd = 733087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr_set_accurateGbufferNormals_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x00042460 File Offset: 0x00040660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733087, XrefRangeEnd = 733088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForwardRendererData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x000424AC File Offset: 0x000406AC
		// Note: this type is marked as 'beforefieldinit'.
		static ForwardRendererData()
		{
			Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ForwardRendererData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr);
			ForwardRendererData.NativeFieldInfoPtr_k_ErrorMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "k_ErrorMessage");
			ForwardRendererData.NativeFieldInfoPtr_shaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "shaders");
			ForwardRendererData.NativeFieldInfoPtr_postProcessData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "postProcessData");
			ForwardRendererData.NativeFieldInfoPtr_xrSystemData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "xrSystemData");
			ForwardRendererData.NativeFieldInfoPtr_m_OpaqueLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "m_OpaqueLayerMask");
			ForwardRendererData.NativeFieldInfoPtr_m_TransparentLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "m_TransparentLayerMask");
			ForwardRendererData.NativeFieldInfoPtr_m_DefaultStencilState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "m_DefaultStencilState");
			ForwardRendererData.NativeFieldInfoPtr_m_ShadowTransparentReceive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "m_ShadowTransparentReceive");
			ForwardRendererData.NativeFieldInfoPtr_m_RenderingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "m_RenderingMode");
			ForwardRendererData.NativeFieldInfoPtr_m_DepthPrimingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "m_DepthPrimingMode");
			ForwardRendererData.NativeFieldInfoPtr_m_AccurateGbufferNormals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "m_AccurateGbufferNormals");
			ForwardRendererData.NativeFieldInfoPtr_m_ClusteredRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "m_ClusteredRendering");
			ForwardRendererData.NativeFieldInfoPtr_m_TileSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "m_TileSize");
			ForwardRendererData.NativeMethodInfoPtr_Create_Protected_Virtual_ScriptableRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664730);
			ForwardRendererData.NativeMethodInfoPtr_get_opaqueLayerMask_Public_get_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664731);
			ForwardRendererData.NativeMethodInfoPtr_set_opaqueLayerMask_Public_set_Void_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664732);
			ForwardRendererData.NativeMethodInfoPtr_get_transparentLayerMask_Public_get_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664733);
			ForwardRendererData.NativeMethodInfoPtr_set_transparentLayerMask_Public_set_Void_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664734);
			ForwardRendererData.NativeMethodInfoPtr_get_defaultStencilState_Public_get_StencilStateData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664735);
			ForwardRendererData.NativeMethodInfoPtr_set_defaultStencilState_Public_set_Void_StencilStateData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664736);
			ForwardRendererData.NativeMethodInfoPtr_get_shadowTransparentReceive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664737);
			ForwardRendererData.NativeMethodInfoPtr_set_shadowTransparentReceive_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664738);
			ForwardRendererData.NativeMethodInfoPtr_get_renderingMode_Public_get_RenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664739);
			ForwardRendererData.NativeMethodInfoPtr_set_renderingMode_Public_set_Void_RenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664740);
			ForwardRendererData.NativeMethodInfoPtr_get_accurateGbufferNormals_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664741);
			ForwardRendererData.NativeMethodInfoPtr_set_accurateGbufferNormals_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664742);
			ForwardRendererData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, 100664743);
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x00018D88 File Offset: 0x00016F88
		public ForwardRendererData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x000426F8 File Offset: 0x000408F8
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x00042718 File Offset: 0x00040918
		public unsafe static string k_ErrorMessage
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ForwardRendererData.NativeFieldInfoPtr_k_ErrorMessage, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ForwardRendererData.NativeFieldInfoPtr_k_ErrorMessage, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00042730 File Offset: 0x00040930
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x00042764 File Offset: 0x00040964
		public unsafe ForwardRendererData.ShaderResources shaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_shaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForwardRendererData.ShaderResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_shaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x0004278C File Offset: 0x0004098C
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x000427C0 File Offset: 0x000409C0
		public unsafe PostProcessData postProcessData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_postProcessData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_postProcessData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x000427E8 File Offset: 0x000409E8
		// (set) Token: 0x06000E51 RID: 3665 RVA: 0x0004281C File Offset: 0x00040A1C
		public unsafe XRSystemData xrSystemData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_xrSystemData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRSystemData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_xrSystemData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00042844 File Offset: 0x00040A44
		// (set) Token: 0x06000E53 RID: 3667 RVA: 0x0004286C File Offset: 0x00040A6C
		public unsafe LayerMask m_OpaqueLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_OpaqueLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_OpaqueLayerMask)) = value;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x00042890 File Offset: 0x00040A90
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x000428B8 File Offset: 0x00040AB8
		public unsafe LayerMask m_TransparentLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_TransparentLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_TransparentLayerMask)) = value;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x000428DC File Offset: 0x00040ADC
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x00042910 File Offset: 0x00040B10
		public unsafe StencilStateData m_DefaultStencilState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_DefaultStencilState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StencilStateData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_DefaultStencilState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00042938 File Offset: 0x00040B38
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x00042960 File Offset: 0x00040B60
		public unsafe bool m_ShadowTransparentReceive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_ShadowTransparentReceive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_ShadowTransparentReceive)) = value;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00042984 File Offset: 0x00040B84
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x000429AC File Offset: 0x00040BAC
		public unsafe RenderingMode m_RenderingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_RenderingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_RenderingMode)) = value;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x000429D0 File Offset: 0x00040BD0
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x000429F8 File Offset: 0x00040BF8
		public unsafe DepthPrimingMode m_DepthPrimingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_DepthPrimingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_DepthPrimingMode)) = value;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00042A1C File Offset: 0x00040C1C
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x00042A44 File Offset: 0x00040C44
		public unsafe bool m_AccurateGbufferNormals
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_AccurateGbufferNormals);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_AccurateGbufferNormals)) = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00042A68 File Offset: 0x00040C68
		// (set) Token: 0x06000E61 RID: 3681 RVA: 0x00042A90 File Offset: 0x00040C90
		public unsafe bool m_ClusteredRendering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_ClusteredRendering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_ClusteredRendering)) = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00042AB4 File Offset: 0x00040CB4
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x00042ADC File Offset: 0x00040CDC
		public unsafe TileSize m_TileSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_TileSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.NativeFieldInfoPtr_m_TileSize)) = value;
			}
		}

		// Token: 0x04000A49 RID: 2633
		private static readonly IntPtr NativeFieldInfoPtr_k_ErrorMessage;

		// Token: 0x04000A4A RID: 2634
		private static readonly IntPtr NativeFieldInfoPtr_shaders;

		// Token: 0x04000A4B RID: 2635
		private static readonly IntPtr NativeFieldInfoPtr_postProcessData;

		// Token: 0x04000A4C RID: 2636
		private static readonly IntPtr NativeFieldInfoPtr_xrSystemData;

		// Token: 0x04000A4D RID: 2637
		private static readonly IntPtr NativeFieldInfoPtr_m_OpaqueLayerMask;

		// Token: 0x04000A4E RID: 2638
		private static readonly IntPtr NativeFieldInfoPtr_m_TransparentLayerMask;

		// Token: 0x04000A4F RID: 2639
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultStencilState;

		// Token: 0x04000A50 RID: 2640
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowTransparentReceive;

		// Token: 0x04000A51 RID: 2641
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderingMode;

		// Token: 0x04000A52 RID: 2642
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthPrimingMode;

		// Token: 0x04000A53 RID: 2643
		private static readonly IntPtr NativeFieldInfoPtr_m_AccurateGbufferNormals;

		// Token: 0x04000A54 RID: 2644
		private static readonly IntPtr NativeFieldInfoPtr_m_ClusteredRendering;

		// Token: 0x04000A55 RID: 2645
		private static readonly IntPtr NativeFieldInfoPtr_m_TileSize;

		// Token: 0x04000A56 RID: 2646
		private static readonly IntPtr NativeMethodInfoPtr_Create_Protected_Virtual_ScriptableRenderer_0;

		// Token: 0x04000A57 RID: 2647
		private static readonly IntPtr NativeMethodInfoPtr_get_opaqueLayerMask_Public_get_LayerMask_0;

		// Token: 0x04000A58 RID: 2648
		private static readonly IntPtr NativeMethodInfoPtr_set_opaqueLayerMask_Public_set_Void_LayerMask_0;

		// Token: 0x04000A59 RID: 2649
		private static readonly IntPtr NativeMethodInfoPtr_get_transparentLayerMask_Public_get_LayerMask_0;

		// Token: 0x04000A5A RID: 2650
		private static readonly IntPtr NativeMethodInfoPtr_set_transparentLayerMask_Public_set_Void_LayerMask_0;

		// Token: 0x04000A5B RID: 2651
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultStencilState_Public_get_StencilStateData_0;

		// Token: 0x04000A5C RID: 2652
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultStencilState_Public_set_Void_StencilStateData_0;

		// Token: 0x04000A5D RID: 2653
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowTransparentReceive_Public_get_Boolean_0;

		// Token: 0x04000A5E RID: 2654
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowTransparentReceive_Public_set_Void_Boolean_0;

		// Token: 0x04000A5F RID: 2655
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingMode_Public_get_RenderingMode_0;

		// Token: 0x04000A60 RID: 2656
		private static readonly IntPtr NativeMethodInfoPtr_set_renderingMode_Public_set_Void_RenderingMode_0;

		// Token: 0x04000A61 RID: 2657
		private static readonly IntPtr NativeMethodInfoPtr_get_accurateGbufferNormals_Public_get_Boolean_0;

		// Token: 0x04000A62 RID: 2658
		private static readonly IntPtr NativeMethodInfoPtr_set_accurateGbufferNormals_Public_set_Void_Boolean_0;

		// Token: 0x04000A63 RID: 2659
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000E7 RID: 231
		[Serializable]
		public sealed class ShaderResources : Object
		{
			// Token: 0x06000E64 RID: 3684 RVA: 0x00042B00 File Offset: 0x00040D00
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShaderResources()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardRendererData.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E65 RID: 3685 RVA: 0x00042B4C File Offset: 0x00040D4C
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderResources()
			{
				Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ForwardRendererData>.NativeClassPtr, "ShaderResources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr);
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_blitPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "blitPS");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_copyDepthPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "copyDepthPS");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_screenSpaceShadowPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "screenSpaceShadowPS");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_samplingPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "samplingPS");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_stencilDeferredPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "stencilDeferredPS");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_fallbackErrorPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "fallbackErrorPS");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_materialErrorPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "materialErrorPS");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "coreBlitPS");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitColorAndDepthPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "coreBlitColorAndDepthPS");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_cameraMotionVector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "cameraMotionVector");
				ForwardRendererData.ShaderResources.NativeFieldInfoPtr_objectMotionVector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, "objectMotionVector");
				ForwardRendererData.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardRendererData.ShaderResources>.NativeClassPtr, 100664744);
			}

			// Token: 0x06000E66 RID: 3686 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderResources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700050A RID: 1290
			// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00042C68 File Offset: 0x00040E68
			// (set) Token: 0x06000E68 RID: 3688 RVA: 0x00042C9C File Offset: 0x00040E9C
			public unsafe Shader blitPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_blitPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_blitPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700050B RID: 1291
			// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00042CC4 File Offset: 0x00040EC4
			// (set) Token: 0x06000E6A RID: 3690 RVA: 0x00042CF8 File Offset: 0x00040EF8
			public unsafe Shader copyDepthPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_copyDepthPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_copyDepthPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700050C RID: 1292
			// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00042D20 File Offset: 0x00040F20
			// (set) Token: 0x06000E6C RID: 3692 RVA: 0x00042D54 File Offset: 0x00040F54
			public unsafe Shader screenSpaceShadowPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_screenSpaceShadowPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_screenSpaceShadowPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700050D RID: 1293
			// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00042D7C File Offset: 0x00040F7C
			// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00042DB0 File Offset: 0x00040FB0
			public unsafe Shader samplingPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_samplingPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_samplingPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700050E RID: 1294
			// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00042DD8 File Offset: 0x00040FD8
			// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00042E0C File Offset: 0x0004100C
			public unsafe Shader stencilDeferredPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_stencilDeferredPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_stencilDeferredPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700050F RID: 1295
			// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00042E34 File Offset: 0x00041034
			// (set) Token: 0x06000E72 RID: 3698 RVA: 0x00042E68 File Offset: 0x00041068
			public unsafe Shader fallbackErrorPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_fallbackErrorPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_fallbackErrorPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000510 RID: 1296
			// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00042E90 File Offset: 0x00041090
			// (set) Token: 0x06000E74 RID: 3700 RVA: 0x00042EC4 File Offset: 0x000410C4
			public unsafe Shader materialErrorPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_materialErrorPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_materialErrorPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000511 RID: 1297
			// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00042EEC File Offset: 0x000410EC
			// (set) Token: 0x06000E76 RID: 3702 RVA: 0x00042F20 File Offset: 0x00041120
			public unsafe Shader coreBlitPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000512 RID: 1298
			// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00042F48 File Offset: 0x00041148
			// (set) Token: 0x06000E78 RID: 3704 RVA: 0x00042F7C File Offset: 0x0004117C
			public unsafe Shader coreBlitColorAndDepthPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitColorAndDepthPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_coreBlitColorAndDepthPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000513 RID: 1299
			// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00042FA4 File Offset: 0x000411A4
			// (set) Token: 0x06000E7A RID: 3706 RVA: 0x00042FD8 File Offset: 0x000411D8
			public unsafe Shader cameraMotionVector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_cameraMotionVector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_cameraMotionVector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000514 RID: 1300
			// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00043000 File Offset: 0x00041200
			// (set) Token: 0x06000E7C RID: 3708 RVA: 0x00043034 File Offset: 0x00041234
			public unsafe Shader objectMotionVector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_objectMotionVector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardRendererData.ShaderResources.NativeFieldInfoPtr_objectMotionVector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A64 RID: 2660
			private static readonly IntPtr NativeFieldInfoPtr_blitPS;

			// Token: 0x04000A65 RID: 2661
			private static readonly IntPtr NativeFieldInfoPtr_copyDepthPS;

			// Token: 0x04000A66 RID: 2662
			private static readonly IntPtr NativeFieldInfoPtr_screenSpaceShadowPS;

			// Token: 0x04000A67 RID: 2663
			private static readonly IntPtr NativeFieldInfoPtr_samplingPS;

			// Token: 0x04000A68 RID: 2664
			private static readonly IntPtr NativeFieldInfoPtr_stencilDeferredPS;

			// Token: 0x04000A69 RID: 2665
			private static readonly IntPtr NativeFieldInfoPtr_fallbackErrorPS;

			// Token: 0x04000A6A RID: 2666
			private static readonly IntPtr NativeFieldInfoPtr_materialErrorPS;

			// Token: 0x04000A6B RID: 2667
			private static readonly IntPtr NativeFieldInfoPtr_coreBlitPS;

			// Token: 0x04000A6C RID: 2668
			private static readonly IntPtr NativeFieldInfoPtr_coreBlitColorAndDepthPS;

			// Token: 0x04000A6D RID: 2669
			private static readonly IntPtr NativeFieldInfoPtr_cameraMotionVector;

			// Token: 0x04000A6E RID: 2670
			private static readonly IntPtr NativeFieldInfoPtr_objectMotionVector;

			// Token: 0x04000A6F RID: 2671
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
