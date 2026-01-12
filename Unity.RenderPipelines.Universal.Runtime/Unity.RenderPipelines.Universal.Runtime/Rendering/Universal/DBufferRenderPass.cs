using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000B0 RID: 176
	public class DBufferRenderPass : ScriptableRenderPass
	{
		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x0002FA58 File Offset: 0x0002DC58
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x0002FAB0 File Offset: 0x0002DCB0
		public unsafe DeferredLights deferredLights
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_get_deferredLights_Internal_get_DeferredLights_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DeferredLights>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_set_deferredLights_Internal_set_Void_DeferredLights_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x0002FB0C File Offset: 0x0002DD0C
		public unsafe bool isDeferred
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_get_isDeferred_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x0002FB5C File Offset: 0x0002DD5C
		// (set) Token: 0x06000A30 RID: 2608 RVA: 0x0002FBB4 File Offset: 0x0002DDB4
		public unsafe Il2CppStructArray<RenderTargetIdentifier> dBufferColorIndentifiers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_get_dBufferColorIndentifiers_Internal_get_Il2CppStructArray_1_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_set_dBufferColorIndentifiers_Private_set_Void_Il2CppStructArray_1_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x0002FC10 File Offset: 0x0002DE10
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x0002FC60 File Offset: 0x0002DE60
		public unsafe RenderTargetIdentifier dBufferDepthIndentifier
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_get_dBufferDepthIndentifier_Internal_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_set_dBufferDepthIndentifier_Private_set_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0002FCB4 File Offset: 0x0002DEB4
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x0002FD04 File Offset: 0x0002DF04
		public unsafe RenderTargetIdentifier cameraDepthTextureIndentifier
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_get_cameraDepthTextureIndentifier_Internal_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_set_cameraDepthTextureIndentifier_Private_set_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0002FD58 File Offset: 0x0002DF58
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x0002FDA8 File Offset: 0x0002DFA8
		public unsafe RenderTargetIdentifier cameraDepthAttachmentIndentifier
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_get_cameraDepthAttachmentIndentifier_Internal_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_set_cameraDepthAttachmentIndentifier_Private_set_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0002FDFC File Offset: 0x0002DFFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729143, RefRangeEnd = 729144, XrefRangeStart = 729092, XrefRangeEnd = 729143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DBufferRenderPass(Material dBufferClear, DBufferSettings settings, DecalDrawDBufferSystem drawSystem)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dBufferClear);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drawSystem);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr__ctor_Public_Void_Material_DBufferSettings_DecalDrawDBufferSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0002FE90 File Offset: 0x0002E090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729144, XrefRangeEnd = 729175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DBufferRenderPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0002FF10 File Offset: 0x0002E110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729175, XrefRangeEnd = 729218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DBufferRenderPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0002FF88 File Offset: 0x0002E188
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729248, RefRangeEnd = 729249, XrefRangeStart = 729218, XrefRangeEnd = 729248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearDBuffers(CommandBuffer cmd, [In] ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DBufferRenderPass.NativeMethodInfoPtr_ClearDBuffers_Private_Void_CommandBuffer_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0002FFFC File Offset: 0x0002E1FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729249, XrefRangeEnd = 729272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DBufferRenderPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00030060 File Offset: 0x0002E260
		// Note: this type is marked as 'beforefieldinit'.
		static DBufferRenderPass()
		{
			Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DBufferRenderPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr);
			DBufferRenderPass.NativeFieldInfoPtr_s_DBufferNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "s_DBufferNames");
			DBufferRenderPass.NativeFieldInfoPtr_s_DBufferDepthName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "s_DBufferDepthName");
			DBufferRenderPass.NativeFieldInfoPtr_m_DrawSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "m_DrawSystem");
			DBufferRenderPass.NativeFieldInfoPtr_m_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "m_Settings");
			DBufferRenderPass.NativeFieldInfoPtr_m_DBufferClear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "m_DBufferClear");
			DBufferRenderPass.NativeFieldInfoPtr_m_FilteringSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "m_FilteringSettings");
			DBufferRenderPass.NativeFieldInfoPtr_m_ShaderTagIdList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "m_ShaderTagIdList");
			DBufferRenderPass.NativeFieldInfoPtr_m_DBufferCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "m_DBufferCount");
			DBufferRenderPass.NativeFieldInfoPtr_m_ProfilingSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "m_ProfilingSampler");
			DBufferRenderPass.NativeFieldInfoPtr_field_Private_DeferredLights_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "<deferredLights>k__BackingField");
			DBufferRenderPass.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "<dBufferColorIndentifiers>k__BackingField");
			DBufferRenderPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "<dBufferDepthIndentifier>k__BackingField");
			DBufferRenderPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "<cameraDepthTextureIndentifier>k__BackingField");
			DBufferRenderPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, "<cameraDepthAttachmentIndentifier>k__BackingField");
			DBufferRenderPass.NativeMethodInfoPtr_get_deferredLights_Internal_get_DeferredLights_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664355);
			DBufferRenderPass.NativeMethodInfoPtr_set_deferredLights_Internal_set_Void_DeferredLights_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664356);
			DBufferRenderPass.NativeMethodInfoPtr_get_isDeferred_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664357);
			DBufferRenderPass.NativeMethodInfoPtr_get_dBufferColorIndentifiers_Internal_get_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664358);
			DBufferRenderPass.NativeMethodInfoPtr_set_dBufferColorIndentifiers_Private_set_Void_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664359);
			DBufferRenderPass.NativeMethodInfoPtr_get_dBufferDepthIndentifier_Internal_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664360);
			DBufferRenderPass.NativeMethodInfoPtr_set_dBufferDepthIndentifier_Private_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664361);
			DBufferRenderPass.NativeMethodInfoPtr_get_cameraDepthTextureIndentifier_Internal_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664362);
			DBufferRenderPass.NativeMethodInfoPtr_set_cameraDepthTextureIndentifier_Private_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664363);
			DBufferRenderPass.NativeMethodInfoPtr_get_cameraDepthAttachmentIndentifier_Internal_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664364);
			DBufferRenderPass.NativeMethodInfoPtr_set_cameraDepthAttachmentIndentifier_Private_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664365);
			DBufferRenderPass.NativeMethodInfoPtr__ctor_Public_Void_Material_DBufferSettings_DecalDrawDBufferSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664366);
			DBufferRenderPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664367);
			DBufferRenderPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664368);
			DBufferRenderPass.NativeMethodInfoPtr_ClearDBuffers_Private_Void_CommandBuffer_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664369);
			DBufferRenderPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DBufferRenderPass>.NativeClassPtr, 100664370);
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00003854 File Offset: 0x00001A54
		public DBufferRenderPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x000302E8 File Offset: 0x0002E4E8
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x00030313 File Offset: 0x0002E513
		public unsafe static Il2CppStringArray s_DBufferNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DBufferRenderPass.NativeFieldInfoPtr_s_DBufferNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DBufferRenderPass.NativeFieldInfoPtr_s_DBufferNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x00030328 File Offset: 0x0002E528
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x00030348 File Offset: 0x0002E548
		public unsafe static string s_DBufferDepthName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DBufferRenderPass.NativeFieldInfoPtr_s_DBufferDepthName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DBufferRenderPass.NativeFieldInfoPtr_s_DBufferDepthName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x00030360 File Offset: 0x0002E560
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x00030394 File Offset: 0x0002E594
		public unsafe DecalDrawDBufferSystem m_DrawSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_DrawSystem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalDrawDBufferSystem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_DrawSystem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x000303BC File Offset: 0x0002E5BC
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x000303F0 File Offset: 0x0002E5F0
		public unsafe DBufferSettings m_Settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_Settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DBufferSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_Settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00030418 File Offset: 0x0002E618
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x0003044C File Offset: 0x0002E64C
		public unsafe Material m_DBufferClear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_DBufferClear);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_DBufferClear), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00030474 File Offset: 0x0002E674
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0003049C File Offset: 0x0002E69C
		public unsafe FilteringSettings m_FilteringSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_FilteringSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_FilteringSettings)) = value;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x000304C0 File Offset: 0x0002E6C0
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x000304F4 File Offset: 0x0002E6F4
		public unsafe List<ShaderTagId> m_ShaderTagIdList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_ShaderTagIdList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_ShaderTagIdList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0003051C File Offset: 0x0002E71C
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x00030544 File Offset: 0x0002E744
		public unsafe int m_DBufferCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_DBufferCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_DBufferCount)) = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00030568 File Offset: 0x0002E768
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x0003059C File Offset: 0x0002E79C
		public unsafe ProfilingSampler m_ProfilingSampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_ProfilingSampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_m_ProfilingSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x000305C4 File Offset: 0x0002E7C4
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x000305F8 File Offset: 0x0002E7F8
		public unsafe DeferredLights field_Private_DeferredLights_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_DeferredLights_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeferredLights>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_DeferredLights_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00030620 File Offset: 0x0002E820
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x00030654 File Offset: 0x0002E854
		public unsafe Il2CppStructArray<RenderTargetIdentifier> field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0003067C File Offset: 0x0002E87C
		// (set) Token: 0x06000A55 RID: 2645 RVA: 0x000306A4 File Offset: 0x0002E8A4
		public unsafe RenderTargetIdentifier field_Private_RenderTargetIdentifier_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0)) = value;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x000306C8 File Offset: 0x0002E8C8
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x000306F0 File Offset: 0x0002E8F0
		public unsafe RenderTargetIdentifier field_Private_RenderTargetIdentifier_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_1)) = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x00030714 File Offset: 0x0002E914
		// (set) Token: 0x06000A59 RID: 2649 RVA: 0x0003073C File Offset: 0x0002E93C
		public unsafe RenderTargetIdentifier field_Private_RenderTargetIdentifier_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DBufferRenderPass.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_2)) = value;
			}
		}

		// Token: 0x04000796 RID: 1942
		private static readonly IntPtr NativeFieldInfoPtr_s_DBufferNames;

		// Token: 0x04000797 RID: 1943
		private static readonly IntPtr NativeFieldInfoPtr_s_DBufferDepthName;

		// Token: 0x04000798 RID: 1944
		private static readonly IntPtr NativeFieldInfoPtr_m_DrawSystem;

		// Token: 0x04000799 RID: 1945
		private static readonly IntPtr NativeFieldInfoPtr_m_Settings;

		// Token: 0x0400079A RID: 1946
		private static readonly IntPtr NativeFieldInfoPtr_m_DBufferClear;

		// Token: 0x0400079B RID: 1947
		private static readonly IntPtr NativeFieldInfoPtr_m_FilteringSettings;

		// Token: 0x0400079C RID: 1948
		private static readonly IntPtr NativeFieldInfoPtr_m_ShaderTagIdList;

		// Token: 0x0400079D RID: 1949
		private static readonly IntPtr NativeFieldInfoPtr_m_DBufferCount;

		// Token: 0x0400079E RID: 1950
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSampler;

		// Token: 0x0400079F RID: 1951
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DeferredLights_0;

		// Token: 0x040007A0 RID: 1952
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x040007A1 RID: 1953
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0;

		// Token: 0x040007A2 RID: 1954
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_1;

		// Token: 0x040007A3 RID: 1955
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_2;

		// Token: 0x040007A4 RID: 1956
		private static readonly IntPtr NativeMethodInfoPtr_get_deferredLights_Internal_get_DeferredLights_0;

		// Token: 0x040007A5 RID: 1957
		private static readonly IntPtr NativeMethodInfoPtr_set_deferredLights_Internal_set_Void_DeferredLights_0;

		// Token: 0x040007A6 RID: 1958
		private static readonly IntPtr NativeMethodInfoPtr_get_isDeferred_Private_get_Boolean_0;

		// Token: 0x040007A7 RID: 1959
		private static readonly IntPtr NativeMethodInfoPtr_get_dBufferColorIndentifiers_Internal_get_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x040007A8 RID: 1960
		private static readonly IntPtr NativeMethodInfoPtr_set_dBufferColorIndentifiers_Private_set_Void_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x040007A9 RID: 1961
		private static readonly IntPtr NativeMethodInfoPtr_get_dBufferDepthIndentifier_Internal_get_RenderTargetIdentifier_0;

		// Token: 0x040007AA RID: 1962
		private static readonly IntPtr NativeMethodInfoPtr_set_dBufferDepthIndentifier_Private_set_Void_RenderTargetIdentifier_0;

		// Token: 0x040007AB RID: 1963
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraDepthTextureIndentifier_Internal_get_RenderTargetIdentifier_0;

		// Token: 0x040007AC RID: 1964
		private static readonly IntPtr NativeMethodInfoPtr_set_cameraDepthTextureIndentifier_Private_set_Void_RenderTargetIdentifier_0;

		// Token: 0x040007AD RID: 1965
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraDepthAttachmentIndentifier_Internal_get_RenderTargetIdentifier_0;

		// Token: 0x040007AE RID: 1966
		private static readonly IntPtr NativeMethodInfoPtr_set_cameraDepthAttachmentIndentifier_Private_set_Void_RenderTargetIdentifier_0;

		// Token: 0x040007AF RID: 1967
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Material_DBufferSettings_DecalDrawDBufferSystem_0;

		// Token: 0x040007B0 RID: 1968
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x040007B1 RID: 1969
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040007B2 RID: 1970
		private static readonly IntPtr NativeMethodInfoPtr_ClearDBuffers_Private_Void_CommandBuffer_byref_CameraData_0;

		// Token: 0x040007B3 RID: 1971
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;
	}
}
