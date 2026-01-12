using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200012B RID: 299
	public class DecalRendererFeature : ScriptableRendererFeature
	{
		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x0004C9B4 File Offset: 0x0004ABB4
		public unsafe static SharedDecalEntityManager sharedDecalEntityManager
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734679, XrefRangeEnd = 734683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_get_sharedDecalEntityManager_Private_Static_get_SharedDecalEntityManager_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SharedDecalEntityManager>(intPtr3) : null;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x0004C9FC File Offset: 0x0004ABFC
		public unsafe bool intermediateRendering
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_get_intermediateRendering_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060010D6 RID: 4310 RVA: 0x0004CA4C File Offset: 0x0004AC4C
		public unsafe static bool isGLDevice
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734683, XrefRangeEnd = 734686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_get_isGLDevice_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0004CA90 File Offset: 0x0004AC90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734686, XrefRangeEnd = 734691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalRendererFeature.NativeMethodInfoPtr_Create_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0004CAE0 File Offset: 0x0004ACE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734691, XrefRangeEnd = 734692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DBufferSettings GetDBufferSettings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_GetDBufferSettings_Internal_DBufferSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DBufferSettings>(intPtr3) : null;
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0004CB38 File Offset: 0x0004AD38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734692, XrefRangeEnd = 734693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalScreenSpaceSettings GetScreenSpaceSettings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_GetScreenSpaceSettings_Internal_DecalScreenSpaceSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecalScreenSpaceSettings>(intPtr3) : null;
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0004CB90 File Offset: 0x0004AD90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734693, XrefRangeEnd = 734708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalTechnique GetTechnique(ScriptableRendererData renderer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_GetTechnique_Internal_DecalTechnique_ScriptableRendererData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0004CBF8 File Offset: 0x0004ADF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734708, XrefRangeEnd = 734721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalTechnique GetTechnique(ScriptableRenderer renderer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_GetTechnique_Internal_DecalTechnique_ScriptableRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0004CC60 File Offset: 0x0004AE60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 734735, RefRangeEnd = 734738, XrefRangeStart = 734721, XrefRangeEnd = 734735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalTechnique GetTechnique(bool isDeferred, bool checkForInvalidTechniques = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isDeferred;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkForInvalidTechniques;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_GetTechnique_Internal_DecalTechnique_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x0004CCD8 File Offset: 0x0004AED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734738, XrefRangeEnd = 734740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAutomaticDBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_IsAutomaticDBuffer_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0004CD28 File Offset: 0x0004AF28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 734869, RefRangeEnd = 734871, XrefRangeStart = 734740, XrefRangeEnd = 734869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RecreateSystemsIfNeeded(ScriptableRenderer renderer, [In] ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_RecreateSystemsIfNeeded_Private_Boolean_ScriptableRenderer_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0004CDA8 File Offset: 0x0004AFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734871, XrefRangeEnd = 734882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraPreCull(ScriptableRenderer renderer, [In] ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalRendererFeature.NativeMethodInfoPtr_OnCameraPreCull_Public_Virtual_Void_ScriptableRenderer_byref_CameraData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0004CE28 File Offset: 0x0004B028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734882, XrefRangeEnd = 734888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalRendererFeature.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0004CEA8 File Offset: 0x0004B0A8
		[CallerCount(0)]
		public unsafe override bool SupportsNativeRenderPass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalRendererFeature.NativeMethodInfoPtr_SupportsNativeRenderPass_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0004CF04 File Offset: 0x0004B104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734888, XrefRangeEnd = 734928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalRendererFeature.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0004CF64 File Offset: 0x0004B164
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeAdaptivePerformanceDrawDistances()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr_ChangeAdaptivePerformanceDrawDistances_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0004CFA8 File Offset: 0x0004B1A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734928, XrefRangeEnd = 734935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalRendererFeature()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalRendererFeature.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0004CFF4 File Offset: 0x0004B1F4
		// Note: this type is marked as 'beforefieldinit'.
		static DecalRendererFeature()
		{
			Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalRendererFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr);
			DecalRendererFeature.NativeFieldInfoPtr_field_Private_Static_SharedDecalEntityManager_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "<sharedDecalEntityManager>k__BackingField");
			DecalRendererFeature.NativeFieldInfoPtr_m_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_Settings");
			DecalRendererFeature.NativeFieldInfoPtr_m_CopyDepthPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_CopyDepthPS");
			DecalRendererFeature.NativeFieldInfoPtr_m_DBufferClear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DBufferClear");
			DecalRendererFeature.NativeFieldInfoPtr_m_Technique = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_Technique");
			DecalRendererFeature.NativeFieldInfoPtr_m_DBufferSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DBufferSettings");
			DecalRendererFeature.NativeFieldInfoPtr_m_ScreenSpaceSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_ScreenSpaceSettings");
			DecalRendererFeature.NativeFieldInfoPtr_m_RecreateSystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_RecreateSystems");
			DecalRendererFeature.NativeFieldInfoPtr_m_CopyDepthPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_CopyDepthPass");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalPreviewPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalPreviewPass");
			DecalRendererFeature.NativeFieldInfoPtr_m_CopyDepthMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_CopyDepthMaterial");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalEntityManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalEntityManager");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalUpdateCachedSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalUpdateCachedSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalUpdateCullingGroupSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalUpdateCullingGroupSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalUpdateCulledSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalUpdateCulledSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalCreateDrawCallSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalCreateDrawCallSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_DrawErrorSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DrawErrorSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_DBufferRenderPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DBufferRenderPass");
			DecalRendererFeature.NativeFieldInfoPtr_m_ForwardEmissivePass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_ForwardEmissivePass");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalDrawDBufferSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalDrawDBufferSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalDrawForwardEmissiveSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalDrawForwardEmissiveSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_DBufferClearMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DBufferClearMaterial");
			DecalRendererFeature.NativeFieldInfoPtr_m_ScreenSpaceDecalRenderPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_ScreenSpaceDecalRenderPass");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalDrawScreenSpaceSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalDrawScreenSpaceSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_DecalSkipCulledSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DecalSkipCulledSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_GBufferRenderPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_GBufferRenderPass");
			DecalRendererFeature.NativeFieldInfoPtr_m_DrawGBufferSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DrawGBufferSystem");
			DecalRendererFeature.NativeFieldInfoPtr_m_DeferredLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, "m_DeferredLights");
			DecalRendererFeature.NativeMethodInfoPtr_get_sharedDecalEntityManager_Private_Static_get_SharedDecalEntityManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664920);
			DecalRendererFeature.NativeMethodInfoPtr_get_intermediateRendering_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664921);
			DecalRendererFeature.NativeMethodInfoPtr_get_isGLDevice_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664922);
			DecalRendererFeature.NativeMethodInfoPtr_Create_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664923);
			DecalRendererFeature.NativeMethodInfoPtr_GetDBufferSettings_Internal_DBufferSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664924);
			DecalRendererFeature.NativeMethodInfoPtr_GetScreenSpaceSettings_Internal_DecalScreenSpaceSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664925);
			DecalRendererFeature.NativeMethodInfoPtr_GetTechnique_Internal_DecalTechnique_ScriptableRendererData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664926);
			DecalRendererFeature.NativeMethodInfoPtr_GetTechnique_Internal_DecalTechnique_ScriptableRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664927);
			DecalRendererFeature.NativeMethodInfoPtr_GetTechnique_Internal_DecalTechnique_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664928);
			DecalRendererFeature.NativeMethodInfoPtr_IsAutomaticDBuffer_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664929);
			DecalRendererFeature.NativeMethodInfoPtr_RecreateSystemsIfNeeded_Private_Boolean_ScriptableRenderer_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664930);
			DecalRendererFeature.NativeMethodInfoPtr_OnCameraPreCull_Public_Virtual_Void_ScriptableRenderer_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664931);
			DecalRendererFeature.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664932);
			DecalRendererFeature.NativeMethodInfoPtr_SupportsNativeRenderPass_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664933);
			DecalRendererFeature.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664934);
			DecalRendererFeature.NativeMethodInfoPtr_ChangeAdaptivePerformanceDrawDistances_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664935);
			DecalRendererFeature.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalRendererFeature>.NativeClassPtr, 100664936);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x00003F6C File Offset: 0x0000216C
		public DecalRendererFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0004D3A8 File Offset: 0x0004B5A8
		// (set) Token: 0x060010E8 RID: 4328 RVA: 0x0004D3D3 File Offset: 0x0004B5D3
		public unsafe static SharedDecalEntityManager field_Private_Static_SharedDecalEntityManager_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecalRendererFeature.NativeFieldInfoPtr_field_Private_Static_SharedDecalEntityManager_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SharedDecalEntityManager>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecalRendererFeature.NativeFieldInfoPtr_field_Private_Static_SharedDecalEntityManager_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0004D3E8 File Offset: 0x0004B5E8
		// (set) Token: 0x060010EA RID: 4330 RVA: 0x0004D41C File Offset: 0x0004B61C
		public unsafe DecalSettings m_Settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_Settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_Settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x0004D444 File Offset: 0x0004B644
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x0004D478 File Offset: 0x0004B678
		public unsafe Shader m_CopyDepthPS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_CopyDepthPS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_CopyDepthPS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0004D4A0 File Offset: 0x0004B6A0
		// (set) Token: 0x060010EE RID: 4334 RVA: 0x0004D4D4 File Offset: 0x0004B6D4
		public unsafe Shader m_DBufferClear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DBufferClear);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DBufferClear), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x0004D4FC File Offset: 0x0004B6FC
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x0004D524 File Offset: 0x0004B724
		public unsafe DecalTechnique m_Technique
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_Technique);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_Technique)) = value;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0004D548 File Offset: 0x0004B748
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x0004D57C File Offset: 0x0004B77C
		public unsafe DBufferSettings m_DBufferSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DBufferSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DBufferSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DBufferSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0004D5A4 File Offset: 0x0004B7A4
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x0004D5D8 File Offset: 0x0004B7D8
		public unsafe DecalScreenSpaceSettings m_ScreenSpaceSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_ScreenSpaceSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalScreenSpaceSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_ScreenSpaceSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x0004D600 File Offset: 0x0004B800
		// (set) Token: 0x060010F6 RID: 4342 RVA: 0x0004D628 File Offset: 0x0004B828
		public unsafe bool m_RecreateSystems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_RecreateSystems);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_RecreateSystems)) = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0004D64C File Offset: 0x0004B84C
		// (set) Token: 0x060010F8 RID: 4344 RVA: 0x0004D680 File Offset: 0x0004B880
		public unsafe CopyDepthPass m_CopyDepthPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_CopyDepthPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CopyDepthPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_CopyDepthPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x0004D6A8 File Offset: 0x0004B8A8
		// (set) Token: 0x060010FA RID: 4346 RVA: 0x0004D6DC File Offset: 0x0004B8DC
		public unsafe DecalPreviewPass m_DecalPreviewPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalPreviewPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalPreviewPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalPreviewPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x0004D704 File Offset: 0x0004B904
		// (set) Token: 0x060010FC RID: 4348 RVA: 0x0004D738 File Offset: 0x0004B938
		public unsafe Material m_CopyDepthMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_CopyDepthMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_CopyDepthMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x0004D760 File Offset: 0x0004B960
		// (set) Token: 0x060010FE RID: 4350 RVA: 0x0004D794 File Offset: 0x0004B994
		public unsafe DecalEntityManager m_DecalEntityManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalEntityManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalEntityManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalEntityManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x0004D7BC File Offset: 0x0004B9BC
		// (set) Token: 0x06001100 RID: 4352 RVA: 0x0004D7F0 File Offset: 0x0004B9F0
		public unsafe DecalUpdateCachedSystem m_DecalUpdateCachedSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalUpdateCachedSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalUpdateCachedSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalUpdateCachedSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x0004D818 File Offset: 0x0004BA18
		// (set) Token: 0x06001102 RID: 4354 RVA: 0x0004D84C File Offset: 0x0004BA4C
		public unsafe DecalUpdateCullingGroupSystem m_DecalUpdateCullingGroupSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalUpdateCullingGroupSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalUpdateCullingGroupSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalUpdateCullingGroupSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0004D874 File Offset: 0x0004BA74
		// (set) Token: 0x06001104 RID: 4356 RVA: 0x0004D8A8 File Offset: 0x0004BAA8
		public unsafe DecalUpdateCulledSystem m_DecalUpdateCulledSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalUpdateCulledSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalUpdateCulledSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalUpdateCulledSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x0004D8D0 File Offset: 0x0004BAD0
		// (set) Token: 0x06001106 RID: 4358 RVA: 0x0004D904 File Offset: 0x0004BB04
		public unsafe DecalCreateDrawCallSystem m_DecalCreateDrawCallSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalCreateDrawCallSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalCreateDrawCallSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalCreateDrawCallSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0004D92C File Offset: 0x0004BB2C
		// (set) Token: 0x06001108 RID: 4360 RVA: 0x0004D960 File Offset: 0x0004BB60
		public unsafe DecalDrawErrorSystem m_DrawErrorSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DrawErrorSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalDrawErrorSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DrawErrorSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0004D988 File Offset: 0x0004BB88
		// (set) Token: 0x0600110A RID: 4362 RVA: 0x0004D9BC File Offset: 0x0004BBBC
		public unsafe DBufferRenderPass m_DBufferRenderPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DBufferRenderPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DBufferRenderPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DBufferRenderPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x0600110B RID: 4363 RVA: 0x0004D9E4 File Offset: 0x0004BBE4
		// (set) Token: 0x0600110C RID: 4364 RVA: 0x0004DA18 File Offset: 0x0004BC18
		public unsafe DecalForwardEmissivePass m_ForwardEmissivePass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_ForwardEmissivePass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalForwardEmissivePass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_ForwardEmissivePass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x0004DA40 File Offset: 0x0004BC40
		// (set) Token: 0x0600110E RID: 4366 RVA: 0x0004DA74 File Offset: 0x0004BC74
		public unsafe DecalDrawDBufferSystem m_DecalDrawDBufferSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalDrawDBufferSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalDrawDBufferSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalDrawDBufferSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0004DA9C File Offset: 0x0004BC9C
		// (set) Token: 0x06001110 RID: 4368 RVA: 0x0004DAD0 File Offset: 0x0004BCD0
		public unsafe DecalDrawFowardEmissiveSystem m_DecalDrawForwardEmissiveSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalDrawForwardEmissiveSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalDrawFowardEmissiveSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalDrawForwardEmissiveSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x0004DAF8 File Offset: 0x0004BCF8
		// (set) Token: 0x06001112 RID: 4370 RVA: 0x0004DB2C File Offset: 0x0004BD2C
		public unsafe Material m_DBufferClearMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DBufferClearMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DBufferClearMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x0004DB54 File Offset: 0x0004BD54
		// (set) Token: 0x06001114 RID: 4372 RVA: 0x0004DB88 File Offset: 0x0004BD88
		public unsafe DecalScreenSpaceRenderPass m_ScreenSpaceDecalRenderPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_ScreenSpaceDecalRenderPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalScreenSpaceRenderPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_ScreenSpaceDecalRenderPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x0004DBB0 File Offset: 0x0004BDB0
		// (set) Token: 0x06001116 RID: 4374 RVA: 0x0004DBE4 File Offset: 0x0004BDE4
		public unsafe DecalDrawScreenSpaceSystem m_DecalDrawScreenSpaceSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalDrawScreenSpaceSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalDrawScreenSpaceSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalDrawScreenSpaceSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x0004DC0C File Offset: 0x0004BE0C
		// (set) Token: 0x06001118 RID: 4376 RVA: 0x0004DC40 File Offset: 0x0004BE40
		public unsafe DecalSkipCulledSystem m_DecalSkipCulledSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalSkipCulledSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalSkipCulledSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DecalSkipCulledSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001119 RID: 4377 RVA: 0x0004DC68 File Offset: 0x0004BE68
		// (set) Token: 0x0600111A RID: 4378 RVA: 0x0004DC9C File Offset: 0x0004BE9C
		public unsafe DecalGBufferRenderPass m_GBufferRenderPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_GBufferRenderPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalGBufferRenderPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_GBufferRenderPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x0004DCC4 File Offset: 0x0004BEC4
		// (set) Token: 0x0600111C RID: 4380 RVA: 0x0004DCF8 File Offset: 0x0004BEF8
		public unsafe DecalDrawGBufferSystem m_DrawGBufferSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DrawGBufferSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalDrawGBufferSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DrawGBufferSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x0004DD20 File Offset: 0x0004BF20
		// (set) Token: 0x0600111E RID: 4382 RVA: 0x0004DD54 File Offset: 0x0004BF54
		public unsafe DeferredLights m_DeferredLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DeferredLights);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeferredLights>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalRendererFeature.NativeFieldInfoPtr_m_DeferredLights), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C1C RID: 3100
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_SharedDecalEntityManager_0;

		// Token: 0x04000C1D RID: 3101
		private static readonly IntPtr NativeFieldInfoPtr_m_Settings;

		// Token: 0x04000C1E RID: 3102
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyDepthPS;

		// Token: 0x04000C1F RID: 3103
		private static readonly IntPtr NativeFieldInfoPtr_m_DBufferClear;

		// Token: 0x04000C20 RID: 3104
		private static readonly IntPtr NativeFieldInfoPtr_m_Technique;

		// Token: 0x04000C21 RID: 3105
		private static readonly IntPtr NativeFieldInfoPtr_m_DBufferSettings;

		// Token: 0x04000C22 RID: 3106
		private static readonly IntPtr NativeFieldInfoPtr_m_ScreenSpaceSettings;

		// Token: 0x04000C23 RID: 3107
		private static readonly IntPtr NativeFieldInfoPtr_m_RecreateSystems;

		// Token: 0x04000C24 RID: 3108
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyDepthPass;

		// Token: 0x04000C25 RID: 3109
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalPreviewPass;

		// Token: 0x04000C26 RID: 3110
		private static readonly IntPtr NativeFieldInfoPtr_m_CopyDepthMaterial;

		// Token: 0x04000C27 RID: 3111
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalEntityManager;

		// Token: 0x04000C28 RID: 3112
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalUpdateCachedSystem;

		// Token: 0x04000C29 RID: 3113
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalUpdateCullingGroupSystem;

		// Token: 0x04000C2A RID: 3114
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalUpdateCulledSystem;

		// Token: 0x04000C2B RID: 3115
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalCreateDrawCallSystem;

		// Token: 0x04000C2C RID: 3116
		private static readonly IntPtr NativeFieldInfoPtr_m_DrawErrorSystem;

		// Token: 0x04000C2D RID: 3117
		private static readonly IntPtr NativeFieldInfoPtr_m_DBufferRenderPass;

		// Token: 0x04000C2E RID: 3118
		private static readonly IntPtr NativeFieldInfoPtr_m_ForwardEmissivePass;

		// Token: 0x04000C2F RID: 3119
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalDrawDBufferSystem;

		// Token: 0x04000C30 RID: 3120
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalDrawForwardEmissiveSystem;

		// Token: 0x04000C31 RID: 3121
		private static readonly IntPtr NativeFieldInfoPtr_m_DBufferClearMaterial;

		// Token: 0x04000C32 RID: 3122
		private static readonly IntPtr NativeFieldInfoPtr_m_ScreenSpaceDecalRenderPass;

		// Token: 0x04000C33 RID: 3123
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalDrawScreenSpaceSystem;

		// Token: 0x04000C34 RID: 3124
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalSkipCulledSystem;

		// Token: 0x04000C35 RID: 3125
		private static readonly IntPtr NativeFieldInfoPtr_m_GBufferRenderPass;

		// Token: 0x04000C36 RID: 3126
		private static readonly IntPtr NativeFieldInfoPtr_m_DrawGBufferSystem;

		// Token: 0x04000C37 RID: 3127
		private static readonly IntPtr NativeFieldInfoPtr_m_DeferredLights;

		// Token: 0x04000C38 RID: 3128
		private static readonly IntPtr NativeMethodInfoPtr_get_sharedDecalEntityManager_Private_Static_get_SharedDecalEntityManager_0;

		// Token: 0x04000C39 RID: 3129
		private static readonly IntPtr NativeMethodInfoPtr_get_intermediateRendering_Internal_get_Boolean_0;

		// Token: 0x04000C3A RID: 3130
		private static readonly IntPtr NativeMethodInfoPtr_get_isGLDevice_Internal_Static_get_Boolean_0;

		// Token: 0x04000C3B RID: 3131
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_Void_0;

		// Token: 0x04000C3C RID: 3132
		private static readonly IntPtr NativeMethodInfoPtr_GetDBufferSettings_Internal_DBufferSettings_0;

		// Token: 0x04000C3D RID: 3133
		private static readonly IntPtr NativeMethodInfoPtr_GetScreenSpaceSettings_Internal_DecalScreenSpaceSettings_0;

		// Token: 0x04000C3E RID: 3134
		private static readonly IntPtr NativeMethodInfoPtr_GetTechnique_Internal_DecalTechnique_ScriptableRendererData_0;

		// Token: 0x04000C3F RID: 3135
		private static readonly IntPtr NativeMethodInfoPtr_GetTechnique_Internal_DecalTechnique_ScriptableRenderer_0;

		// Token: 0x04000C40 RID: 3136
		private static readonly IntPtr NativeMethodInfoPtr_GetTechnique_Internal_DecalTechnique_Boolean_Boolean_0;

		// Token: 0x04000C41 RID: 3137
		private static readonly IntPtr NativeMethodInfoPtr_IsAutomaticDBuffer_Private_Boolean_0;

		// Token: 0x04000C42 RID: 3138
		private static readonly IntPtr NativeMethodInfoPtr_RecreateSystemsIfNeeded_Private_Boolean_ScriptableRenderer_byref_CameraData_0;

		// Token: 0x04000C43 RID: 3139
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraPreCull_Public_Virtual_Void_ScriptableRenderer_byref_CameraData_0;

		// Token: 0x04000C44 RID: 3140
		private static readonly IntPtr NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0;

		// Token: 0x04000C45 RID: 3141
		private static readonly IntPtr NativeMethodInfoPtr_SupportsNativeRenderPass_Internal_Virtual_Boolean_0;

		// Token: 0x04000C46 RID: 3142
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04000C47 RID: 3143
		private static readonly IntPtr NativeMethodInfoPtr_ChangeAdaptivePerformanceDrawDistances_Private_Void_0;

		// Token: 0x04000C48 RID: 3144
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
