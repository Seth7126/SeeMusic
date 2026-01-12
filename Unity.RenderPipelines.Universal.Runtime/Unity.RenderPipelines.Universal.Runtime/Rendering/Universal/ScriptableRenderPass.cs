using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000D8 RID: 216
	public class ScriptableRenderPass : Object
	{
		// Token: 0x06000CA9 RID: 3241 RVA: 0x0003A4A4 File Offset: 0x000386A4
		[CallerCount(0)]
		public unsafe virtual void FrameCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderPass.NativeMethodInfoPtr_FrameCleanup_Public_Virtual_New_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x0003A508 File Offset: 0x00038708
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x0003A558 File Offset: 0x00038758
		public unsafe RenderPassEvent renderPassEvent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_renderPassEvent_Public_get_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_renderPassEvent_Public_set_Void_RenderPassEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x0003A5AC File Offset: 0x000387AC
		public unsafe Il2CppStructArray<RenderTargetIdentifier> colorAttachments
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_colorAttachments_Public_get_Il2CppStructArray_1_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr3) : null;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0003A604 File Offset: 0x00038804
		public unsafe RenderTargetIdentifier colorAttachment
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 731013, RefRangeEnd = 731018, XrefRangeStart = 731013, XrefRangeEnd = 731013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_colorAttachment_Public_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x0003A654 File Offset: 0x00038854
		public unsafe RenderTargetIdentifier depthAttachment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_depthAttachment_Public_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x0003A6A4 File Offset: 0x000388A4
		public unsafe Il2CppStructArray<RenderBufferStoreAction> colorStoreActions
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_colorStoreActions_Public_get_Il2CppStructArray_1_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderBufferStoreAction>>(intPtr3) : null;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x0003A6FC File Offset: 0x000388FC
		public unsafe RenderBufferStoreAction depthStoreAction
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_depthStoreAction_Public_get_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x0003A74C File Offset: 0x0003894C
		public unsafe Il2CppStructArray<bool> overriddenColorStoreActions
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_overriddenColorStoreActions_Internal_get_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x0003A7A4 File Offset: 0x000389A4
		public unsafe bool overriddenDepthStoreAction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_overriddenDepthStoreAction_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0003A7F4 File Offset: 0x000389F4
		public unsafe ScriptableRenderPassInput input
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_input_Public_get_ScriptableRenderPassInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0003A844 File Offset: 0x00038A44
		public unsafe ClearFlag clearFlag
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_clearFlag_Public_get_ClearFlag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x0003A894 File Offset: 0x00038A94
		public unsafe Color clearColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_clearColor_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x0003A8E4 File Offset: 0x00038AE4
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x0003A93C File Offset: 0x00038B3C
		public unsafe ProfilingSampler profilingSampler
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_profilingSampler_FamOrAssem_get_ProfilingSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_profilingSampler_FamOrAssem_set_Void_ProfilingSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x0003A998 File Offset: 0x00038B98
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x0003A9E8 File Offset: 0x00038BE8
		public unsafe bool overrideCameraTarget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_overrideCameraTarget_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_overrideCameraTarget_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x0003AA3C File Offset: 0x00038C3C
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x0003AA8C File Offset: 0x00038C8C
		public unsafe bool isBlitRenderPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_isBlitRenderPass_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_isBlitRenderPass_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0003AAE0 File Offset: 0x00038CE0
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0003AB30 File Offset: 0x00038D30
		public unsafe bool useNativeRenderPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_useNativeRenderPass_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_useNativeRenderPass_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0003AB84 File Offset: 0x00038D84
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x0003ABD4 File Offset: 0x00038DD4
		public unsafe int renderTargetWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_renderTargetWidth_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_renderTargetWidth_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0003AC28 File Offset: 0x00038E28
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x0003AC78 File Offset: 0x00038E78
		public unsafe int renderTargetHeight
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_renderTargetHeight_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_renderTargetHeight_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0003ACCC File Offset: 0x00038ECC
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x0003AD1C File Offset: 0x00038F1C
		public unsafe int renderTargetSampleCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_renderTargetSampleCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_renderTargetSampleCount_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0003AD70 File Offset: 0x00038F70
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x0003ADC0 File Offset: 0x00038FC0
		public unsafe bool depthOnly
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_depthOnly_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_depthOnly_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0003AE14 File Offset: 0x00039014
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x0003AE64 File Offset: 0x00039064
		public unsafe bool isLastPass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_isLastPass_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_isLastPass_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0003AEB8 File Offset: 0x000390B8
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x0003AF08 File Offset: 0x00039108
		public unsafe int renderPassQueueIndex
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_renderPassQueueIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_renderPassQueueIndex_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0003AF5C File Offset: 0x0003915C
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x0003AFB4 File Offset: 0x000391B4
		public unsafe Il2CppStructArray<GraphicsFormat> renderTargetFormat
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_get_renderTargetFormat_Internal_get_Il2CppStructArray_1_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GraphicsFormat>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_set_renderTargetFormat_Internal_set_Void_Il2CppStructArray_1_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0003B010 File Offset: 0x00039210
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 731019, RefRangeEnd = 731024, XrefRangeStart = 731018, XrefRangeEnd = 731019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugHandler GetActiveDebugHandler(RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_GetActiveDebugHandler_Internal_DebugHandler_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugHandler>(intPtr3) : null;
			}
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0003B084 File Offset: 0x00039284
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 731088, RefRangeEnd = 731131, XrefRangeStart = 731024, XrefRangeEnd = 731088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptableRenderPass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0003B0D0 File Offset: 0x000392D0
		[CallerCount(0)]
		public unsafe void ConfigureInput(ScriptableRenderPassInput passInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref passInput;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureInput_Public_Void_ScriptableRenderPassInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0003B124 File Offset: 0x00039324
		[CallerCount(0)]
		public unsafe void ConfigureColorStoreAction(RenderBufferStoreAction storeAction, uint attachmentIndex = 0U)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref storeAction;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attachmentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureColorStoreAction_Public_Void_RenderBufferStoreAction_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0003B18C File Offset: 0x0003938C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731131, XrefRangeEnd = 731135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureColorStoreActions(Il2CppStructArray<RenderBufferStoreAction> storeActions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeActions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureColorStoreActions_Public_Void_Il2CppStructArray_1_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0003B1E8 File Offset: 0x000393E8
		[CallerCount(0)]
		public unsafe void ConfigureDepthStoreAction(RenderBufferStoreAction storeAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref storeAction;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureDepthStoreAction_Public_Void_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0003B23C File Offset: 0x0003943C
		[CallerCount(0)]
		public unsafe void ConfigureInputAttachments(RenderTargetIdentifier input, bool isTransient = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isTransient;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureInputAttachments_Internal_Void_RenderTargetIdentifier_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0003B2A4 File Offset: 0x000394A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureInputAttachments(Il2CppStructArray<RenderTargetIdentifier> inputs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureInputAttachments_Internal_Void_Il2CppStructArray_1_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0003B300 File Offset: 0x00039500
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731137, RefRangeEnd = 731138, XrefRangeStart = 731135, XrefRangeEnd = 731137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureInputAttachments(Il2CppStructArray<RenderTargetIdentifier> inputs, Il2CppStructArray<bool> isTransient)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(isTransient);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureInputAttachments_Internal_Void_Il2CppStructArray_1_RenderTargetIdentifier_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0003B374 File Offset: 0x00039574
		[CallerCount(0)]
		public unsafe void SetInputAttachmentTransient(int idx, bool isTransient)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isTransient;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_SetInputAttachmentTransient_Internal_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0003B3DC File Offset: 0x000395DC
		[CallerCount(0)]
		public unsafe bool IsInputAttachmentTransient(int idx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_IsInputAttachmentTransient_Internal_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0003B440 File Offset: 0x00039640
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 731139, RefRangeEnd = 731142, XrefRangeStart = 731138, XrefRangeEnd = 731139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureTarget(RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorAttachment;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0003B4A8 File Offset: 0x000396A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731145, RefRangeEnd = 731146, XrefRangeStart = 731142, XrefRangeEnd = 731145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureTarget(RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment, GraphicsFormat format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorAttachment;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Internal_Void_RenderTargetIdentifier_RenderTargetIdentifier_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0003B524 File Offset: 0x00039724
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 731164, RefRangeEnd = 731168, XrefRangeStart = 731146, XrefRangeEnd = 731164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureTarget(Il2CppStructArray<RenderTargetIdentifier> colorAttachments, RenderTargetIdentifier depthAttachment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colorAttachments);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Public_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0003B590 File Offset: 0x00039790
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731170, RefRangeEnd = 731171, XrefRangeStart = 731168, XrefRangeEnd = 731170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureTarget(Il2CppStructArray<RenderTargetIdentifier> colorAttachments, RenderTargetIdentifier depthAttachment, Il2CppStructArray<GraphicsFormat> formats)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colorAttachments);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Internal_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_Il2CppStructArray_1_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0003B614 File Offset: 0x00039814
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 731173, RefRangeEnd = 731181, XrefRangeStart = 731171, XrefRangeEnd = 731173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureTarget(RenderTargetIdentifier colorAttachment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorAttachment;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Public_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0003B668 File Offset: 0x00039868
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 731187, RefRangeEnd = 731191, XrefRangeStart = 731181, XrefRangeEnd = 731187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureTarget(RenderTargetIdentifier colorAttachment, GraphicsFormat format, int width = -1, int height = -1, int sampleCount = -1, bool depth = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorAttachment;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Internal_Void_RenderTargetIdentifier_GraphicsFormat_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0003B71C File Offset: 0x0003991C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731191, XrefRangeEnd = 731193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureTarget(Il2CppStructArray<RenderTargetIdentifier> colorAttachments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colorAttachments);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Public_Void_Il2CppStructArray_1_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0003B778 File Offset: 0x00039978
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 731193, RefRangeEnd = 731202, XrefRangeStart = 731193, XrefRangeEnd = 731193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureClear(ClearFlag clearFlag, Color clearColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearFlag;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_ConfigureClear_Public_Void_ClearFlag_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0003B7E0 File Offset: 0x000399E0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_New_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0003B860 File Offset: 0x00039A60
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderPass.NativeMethodInfoPtr_Configure_Public_Virtual_New_Void_CommandBuffer_RenderTextureDescriptor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0003B8D8 File Offset: 0x00039AD8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_New_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0003B93C File Offset: 0x00039B3C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnFinishCameraStackRendering(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderPass.NativeMethodInfoPtr_OnFinishCameraStackRendering_Public_Virtual_New_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0003B9A0 File Offset: 0x00039BA0
		[CallerCount(0)]
		public unsafe virtual void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderPass.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0003BA18 File Offset: 0x00039C18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731208, RefRangeEnd = 731209, XrefRangeStart = 731202, XrefRangeEnd = 731208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material = null, int passIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_Blit_Public_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0003BAC4 File Offset: 0x00039CC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731209, XrefRangeEnd = 731222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit(CommandBuffer cmd, ref RenderingData data, Material material, int passIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_Blit_Public_Void_CommandBuffer_byref_RenderingData_Material_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0003BB64 File Offset: 0x00039D64
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 731237, RefRangeEnd = 731243, XrefRangeStart = 731222, XrefRangeEnd = 731237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref shaderTagId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortingCriteria;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_CreateDrawingSettings_Public_DrawingSettings_ShaderTagId_byref_RenderingData_SortingCriteria_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0003BBF4 File Offset: 0x00039DF4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 731266, RefRangeEnd = 731277, XrefRangeStart = 731243, XrefRangeEnd = 731266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, ref RenderingData renderingData, SortingCriteria sortingCriteria)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shaderTagIdList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortingCriteria;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_CreateDrawingSettings_Public_DrawingSettings_List_1_ShaderTagId_byref_RenderingData_SortingCriteria_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0003BC88 File Offset: 0x00039E88
		[CallerCount(0)]
		public unsafe static bool operator <(ScriptableRenderPass lhs, ScriptableRenderPass rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_ScriptableRenderPass_ScriptableRenderPass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0003BCF8 File Offset: 0x00039EF8
		[CallerCount(0)]
		public unsafe static bool operator >(ScriptableRenderPass lhs, ScriptableRenderPass rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderPass.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_ScriptableRenderPass_ScriptableRenderPass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0003BD68 File Offset: 0x00039F68
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptableRenderPass()
		{
			Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ScriptableRenderPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr);
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_RenderPassEvent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<renderPassEvent>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_m_ColorStoreActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_ColorStoreActions");
			ScriptableRenderPass.NativeFieldInfoPtr_m_DepthStoreAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_DepthStoreAction");
			ScriptableRenderPass.NativeFieldInfoPtr_m_OverriddenColorStoreActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_OverriddenColorStoreActions");
			ScriptableRenderPass.NativeFieldInfoPtr_m_OverriddenDepthStoreAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_OverriddenDepthStoreAction");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_ProfilingSampler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<profilingSampler>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<overrideCameraTarget>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<isBlitRenderPass>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<useNativeRenderPass>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<renderTargetWidth>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<renderTargetHeight>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<renderTargetSampleCount>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<depthOnly>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<isLastPass>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<renderPassQueueIndex>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_m_ColorAttachmentIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_ColorAttachmentIndices");
			ScriptableRenderPass.NativeFieldInfoPtr_m_InputAttachmentIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_InputAttachmentIndices");
			ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsFormat_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "<renderTargetFormat>k__BackingField");
			ScriptableRenderPass.NativeFieldInfoPtr_m_ColorAttachments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_ColorAttachments");
			ScriptableRenderPass.NativeFieldInfoPtr_m_InputAttachments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_InputAttachments");
			ScriptableRenderPass.NativeFieldInfoPtr_m_InputAttachmentIsTransient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_InputAttachmentIsTransient");
			ScriptableRenderPass.NativeFieldInfoPtr_m_DepthAttachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_DepthAttachment");
			ScriptableRenderPass.NativeFieldInfoPtr_m_Input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_Input");
			ScriptableRenderPass.NativeFieldInfoPtr_m_ClearFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_ClearFlag");
			ScriptableRenderPass.NativeFieldInfoPtr_m_ClearColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, "m_ClearColor");
			ScriptableRenderPass.NativeMethodInfoPtr_FrameCleanup_Public_Virtual_New_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664548);
			ScriptableRenderPass.NativeMethodInfoPtr_get_renderPassEvent_Public_get_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664549);
			ScriptableRenderPass.NativeMethodInfoPtr_set_renderPassEvent_Public_set_Void_RenderPassEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664550);
			ScriptableRenderPass.NativeMethodInfoPtr_get_colorAttachments_Public_get_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664551);
			ScriptableRenderPass.NativeMethodInfoPtr_get_colorAttachment_Public_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664552);
			ScriptableRenderPass.NativeMethodInfoPtr_get_depthAttachment_Public_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664553);
			ScriptableRenderPass.NativeMethodInfoPtr_get_colorStoreActions_Public_get_Il2CppStructArray_1_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664554);
			ScriptableRenderPass.NativeMethodInfoPtr_get_depthStoreAction_Public_get_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664555);
			ScriptableRenderPass.NativeMethodInfoPtr_get_overriddenColorStoreActions_Internal_get_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664556);
			ScriptableRenderPass.NativeMethodInfoPtr_get_overriddenDepthStoreAction_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664557);
			ScriptableRenderPass.NativeMethodInfoPtr_get_input_Public_get_ScriptableRenderPassInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664558);
			ScriptableRenderPass.NativeMethodInfoPtr_get_clearFlag_Public_get_ClearFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664559);
			ScriptableRenderPass.NativeMethodInfoPtr_get_clearColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664560);
			ScriptableRenderPass.NativeMethodInfoPtr_get_profilingSampler_FamOrAssem_get_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664561);
			ScriptableRenderPass.NativeMethodInfoPtr_set_profilingSampler_FamOrAssem_set_Void_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664562);
			ScriptableRenderPass.NativeMethodInfoPtr_get_overrideCameraTarget_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664563);
			ScriptableRenderPass.NativeMethodInfoPtr_set_overrideCameraTarget_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664564);
			ScriptableRenderPass.NativeMethodInfoPtr_get_isBlitRenderPass_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664565);
			ScriptableRenderPass.NativeMethodInfoPtr_set_isBlitRenderPass_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664566);
			ScriptableRenderPass.NativeMethodInfoPtr_get_useNativeRenderPass_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664567);
			ScriptableRenderPass.NativeMethodInfoPtr_set_useNativeRenderPass_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664568);
			ScriptableRenderPass.NativeMethodInfoPtr_get_renderTargetWidth_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664569);
			ScriptableRenderPass.NativeMethodInfoPtr_set_renderTargetWidth_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664570);
			ScriptableRenderPass.NativeMethodInfoPtr_get_renderTargetHeight_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664571);
			ScriptableRenderPass.NativeMethodInfoPtr_set_renderTargetHeight_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664572);
			ScriptableRenderPass.NativeMethodInfoPtr_get_renderTargetSampleCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664573);
			ScriptableRenderPass.NativeMethodInfoPtr_set_renderTargetSampleCount_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664574);
			ScriptableRenderPass.NativeMethodInfoPtr_get_depthOnly_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664575);
			ScriptableRenderPass.NativeMethodInfoPtr_set_depthOnly_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664576);
			ScriptableRenderPass.NativeMethodInfoPtr_get_isLastPass_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664577);
			ScriptableRenderPass.NativeMethodInfoPtr_set_isLastPass_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664578);
			ScriptableRenderPass.NativeMethodInfoPtr_get_renderPassQueueIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664579);
			ScriptableRenderPass.NativeMethodInfoPtr_set_renderPassQueueIndex_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664580);
			ScriptableRenderPass.NativeMethodInfoPtr_get_renderTargetFormat_Internal_get_Il2CppStructArray_1_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664581);
			ScriptableRenderPass.NativeMethodInfoPtr_set_renderTargetFormat_Internal_set_Void_Il2CppStructArray_1_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664582);
			ScriptableRenderPass.NativeMethodInfoPtr_GetActiveDebugHandler_Internal_DebugHandler_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664583);
			ScriptableRenderPass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664584);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureInput_Public_Void_ScriptableRenderPassInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664585);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureColorStoreAction_Public_Void_RenderBufferStoreAction_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664586);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureColorStoreActions_Public_Void_Il2CppStructArray_1_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664587);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureDepthStoreAction_Public_Void_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664588);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureInputAttachments_Internal_Void_RenderTargetIdentifier_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664589);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureInputAttachments_Internal_Void_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664590);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureInputAttachments_Internal_Void_Il2CppStructArray_1_RenderTargetIdentifier_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664591);
			ScriptableRenderPass.NativeMethodInfoPtr_SetInputAttachmentTransient_Internal_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664592);
			ScriptableRenderPass.NativeMethodInfoPtr_IsInputAttachmentTransient_Internal_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664593);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664594);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Internal_Void_RenderTargetIdentifier_RenderTargetIdentifier_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664595);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Public_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664596);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Internal_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_Il2CppStructArray_1_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664597);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Public_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664598);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Internal_Void_RenderTargetIdentifier_GraphicsFormat_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664599);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureTarget_Public_Void_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664600);
			ScriptableRenderPass.NativeMethodInfoPtr_ConfigureClear_Public_Void_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664601);
			ScriptableRenderPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_New_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664602);
			ScriptableRenderPass.NativeMethodInfoPtr_Configure_Public_Virtual_New_Void_CommandBuffer_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664603);
			ScriptableRenderPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_New_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664604);
			ScriptableRenderPass.NativeMethodInfoPtr_OnFinishCameraStackRendering_Public_Virtual_New_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664605);
			ScriptableRenderPass.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664606);
			ScriptableRenderPass.NativeMethodInfoPtr_Blit_Public_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664607);
			ScriptableRenderPass.NativeMethodInfoPtr_Blit_Public_Void_CommandBuffer_byref_RenderingData_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664608);
			ScriptableRenderPass.NativeMethodInfoPtr_CreateDrawingSettings_Public_DrawingSettings_ShaderTagId_byref_RenderingData_SortingCriteria_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664609);
			ScriptableRenderPass.NativeMethodInfoPtr_CreateDrawingSettings_Public_DrawingSettings_List_1_ShaderTagId_byref_RenderingData_SortingCriteria_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664610);
			ScriptableRenderPass.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_ScriptableRenderPass_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664611);
			ScriptableRenderPass.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_ScriptableRenderPass_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderPass>.NativeClassPtr, 100664612);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ScriptableRenderPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x0003C4A0 File Offset: 0x0003A6A0
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x0003C4C8 File Offset: 0x0003A6C8
		public unsafe RenderPassEvent field_Private_RenderPassEvent_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_RenderPassEvent_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_RenderPassEvent_0)) = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x0003C4EC File Offset: 0x0003A6EC
		// (set) Token: 0x06000CEF RID: 3311 RVA: 0x0003C520 File Offset: 0x0003A720
		public unsafe Il2CppStructArray<RenderBufferStoreAction> m_ColorStoreActions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ColorStoreActions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderBufferStoreAction>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ColorStoreActions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x0003C548 File Offset: 0x0003A748
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x0003C570 File Offset: 0x0003A770
		public unsafe RenderBufferStoreAction m_DepthStoreAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_DepthStoreAction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_DepthStoreAction)) = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0003C594 File Offset: 0x0003A794
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x0003C5C8 File Offset: 0x0003A7C8
		public unsafe Il2CppStructArray<bool> m_OverriddenColorStoreActions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_OverriddenColorStoreActions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_OverriddenColorStoreActions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0003C5F0 File Offset: 0x0003A7F0
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x0003C618 File Offset: 0x0003A818
		public unsafe bool m_OverriddenDepthStoreAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_OverriddenDepthStoreAction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_OverriddenDepthStoreAction)) = value;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x0003C63C File Offset: 0x0003A83C
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x0003C670 File Offset: 0x0003A870
		public unsafe ProfilingSampler field_Private_ProfilingSampler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_ProfilingSampler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_ProfilingSampler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x0003C698 File Offset: 0x0003A898
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x0003C6C0 File Offset: 0x0003A8C0
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0003C6E4 File Offset: 0x0003A8E4
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x0003C70C File Offset: 0x0003A90C
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x0003C730 File Offset: 0x0003A930
		// (set) Token: 0x06000CFD RID: 3325 RVA: 0x0003C758 File Offset: 0x0003A958
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0003C77C File Offset: 0x0003A97C
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x0003C7A4 File Offset: 0x0003A9A4
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0003C7C8 File Offset: 0x0003A9C8
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x0003C7F0 File Offset: 0x0003A9F0
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0003C814 File Offset: 0x0003AA14
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x0003C83C File Offset: 0x0003AA3C
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x0003C860 File Offset: 0x0003AA60
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x0003C888 File Offset: 0x0003AA88
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x0003C8AC File Offset: 0x0003AAAC
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x0003C8D4 File Offset: 0x0003AAD4
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0003C8F8 File Offset: 0x0003AAF8
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x0003C920 File Offset: 0x0003AB20
		public unsafe int field_Private_Int32_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x0003C944 File Offset: 0x0003AB44
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x0003C976 File Offset: 0x0003AB76
		public NativeArray<int> m_ColorAttachmentIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ColorAttachmentIndices);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ColorAttachmentIndices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0003C9AC File Offset: 0x0003ABAC
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x0003C9DE File Offset: 0x0003ABDE
		public NativeArray<int> m_InputAttachmentIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_InputAttachmentIndices);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_InputAttachmentIndices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x0003CA14 File Offset: 0x0003AC14
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x0003CA48 File Offset: 0x0003AC48
		public unsafe Il2CppStructArray<GraphicsFormat> field_Private_Il2CppStructArray_1_GraphicsFormat_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsFormat_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GraphicsFormat>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsFormat_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0003CA70 File Offset: 0x0003AC70
		// (set) Token: 0x06000D11 RID: 3345 RVA: 0x0003CAA4 File Offset: 0x0003ACA4
		public unsafe Il2CppStructArray<RenderTargetIdentifier> m_ColorAttachments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ColorAttachments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ColorAttachments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0003CACC File Offset: 0x0003ACCC
		// (set) Token: 0x06000D13 RID: 3347 RVA: 0x0003CB00 File Offset: 0x0003AD00
		public unsafe Il2CppStructArray<RenderTargetIdentifier> m_InputAttachments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_InputAttachments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_InputAttachments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0003CB28 File Offset: 0x0003AD28
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x0003CB5C File Offset: 0x0003AD5C
		public unsafe Il2CppStructArray<bool> m_InputAttachmentIsTransient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_InputAttachmentIsTransient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_InputAttachmentIsTransient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0003CB84 File Offset: 0x0003AD84
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x0003CBAC File Offset: 0x0003ADAC
		public unsafe RenderTargetIdentifier m_DepthAttachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_DepthAttachment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_DepthAttachment)) = value;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x0003CBD0 File Offset: 0x0003ADD0
		// (set) Token: 0x06000D19 RID: 3353 RVA: 0x0003CBF8 File Offset: 0x0003ADF8
		public unsafe ScriptableRenderPassInput m_Input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_Input);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_Input)) = value;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x0003CC1C File Offset: 0x0003AE1C
		// (set) Token: 0x06000D1B RID: 3355 RVA: 0x0003CC44 File Offset: 0x0003AE44
		public unsafe ClearFlag m_ClearFlag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ClearFlag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ClearFlag)) = value;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0003CC68 File Offset: 0x0003AE68
		// (set) Token: 0x06000D1D RID: 3357 RVA: 0x0003CC90 File Offset: 0x0003AE90
		public unsafe Color m_ClearColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ClearColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderPass.NativeFieldInfoPtr_m_ClearColor)) = value;
			}
		}

		// Token: 0x04000926 RID: 2342
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderPassEvent_0;

		// Token: 0x04000927 RID: 2343
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorStoreActions;

		// Token: 0x04000928 RID: 2344
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthStoreAction;

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeFieldInfoPtr_m_OverriddenColorStoreActions;

		// Token: 0x0400092A RID: 2346
		private static readonly IntPtr NativeFieldInfoPtr_m_OverriddenDepthStoreAction;

		// Token: 0x0400092B RID: 2347
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ProfilingSampler_0;

		// Token: 0x0400092C RID: 2348
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400092D RID: 2349
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400092E RID: 2350
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x0400092F RID: 2351
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000930 RID: 2352
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04000931 RID: 2353
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x04000932 RID: 2354
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x04000933 RID: 2355
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x04000934 RID: 2356
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

		// Token: 0x04000935 RID: 2357
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorAttachmentIndices;

		// Token: 0x04000936 RID: 2358
		private static readonly IntPtr NativeFieldInfoPtr_m_InputAttachmentIndices;

		// Token: 0x04000937 RID: 2359
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsFormat_0;

		// Token: 0x04000938 RID: 2360
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorAttachments;

		// Token: 0x04000939 RID: 2361
		private static readonly IntPtr NativeFieldInfoPtr_m_InputAttachments;

		// Token: 0x0400093A RID: 2362
		private static readonly IntPtr NativeFieldInfoPtr_m_InputAttachmentIsTransient;

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthAttachment;

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeFieldInfoPtr_m_Input;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearFlag;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearColor;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeMethodInfoPtr_FrameCleanup_Public_Virtual_New_Void_CommandBuffer_0;

		// Token: 0x04000940 RID: 2368
		private static readonly IntPtr NativeMethodInfoPtr_get_renderPassEvent_Public_get_RenderPassEvent_0;

		// Token: 0x04000941 RID: 2369
		private static readonly IntPtr NativeMethodInfoPtr_set_renderPassEvent_Public_set_Void_RenderPassEvent_0;

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeMethodInfoPtr_get_colorAttachments_Public_get_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeMethodInfoPtr_get_colorAttachment_Public_get_RenderTargetIdentifier_0;

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeMethodInfoPtr_get_depthAttachment_Public_get_RenderTargetIdentifier_0;

		// Token: 0x04000945 RID: 2373
		private static readonly IntPtr NativeMethodInfoPtr_get_colorStoreActions_Public_get_Il2CppStructArray_1_RenderBufferStoreAction_0;

		// Token: 0x04000946 RID: 2374
		private static readonly IntPtr NativeMethodInfoPtr_get_depthStoreAction_Public_get_RenderBufferStoreAction_0;

		// Token: 0x04000947 RID: 2375
		private static readonly IntPtr NativeMethodInfoPtr_get_overriddenColorStoreActions_Internal_get_Il2CppStructArray_1_Boolean_0;

		// Token: 0x04000948 RID: 2376
		private static readonly IntPtr NativeMethodInfoPtr_get_overriddenDepthStoreAction_Internal_get_Boolean_0;

		// Token: 0x04000949 RID: 2377
		private static readonly IntPtr NativeMethodInfoPtr_get_input_Public_get_ScriptableRenderPassInput_0;

		// Token: 0x0400094A RID: 2378
		private static readonly IntPtr NativeMethodInfoPtr_get_clearFlag_Public_get_ClearFlag_0;

		// Token: 0x0400094B RID: 2379
		private static readonly IntPtr NativeMethodInfoPtr_get_clearColor_Public_get_Color_0;

		// Token: 0x0400094C RID: 2380
		private static readonly IntPtr NativeMethodInfoPtr_get_profilingSampler_FamOrAssem_get_ProfilingSampler_0;

		// Token: 0x0400094D RID: 2381
		private static readonly IntPtr NativeMethodInfoPtr_set_profilingSampler_FamOrAssem_set_Void_ProfilingSampler_0;

		// Token: 0x0400094E RID: 2382
		private static readonly IntPtr NativeMethodInfoPtr_get_overrideCameraTarget_Internal_get_Boolean_0;

		// Token: 0x0400094F RID: 2383
		private static readonly IntPtr NativeMethodInfoPtr_set_overrideCameraTarget_Internal_set_Void_Boolean_0;

		// Token: 0x04000950 RID: 2384
		private static readonly IntPtr NativeMethodInfoPtr_get_isBlitRenderPass_Internal_get_Boolean_0;

		// Token: 0x04000951 RID: 2385
		private static readonly IntPtr NativeMethodInfoPtr_set_isBlitRenderPass_Internal_set_Void_Boolean_0;

		// Token: 0x04000952 RID: 2386
		private static readonly IntPtr NativeMethodInfoPtr_get_useNativeRenderPass_Internal_get_Boolean_0;

		// Token: 0x04000953 RID: 2387
		private static readonly IntPtr NativeMethodInfoPtr_set_useNativeRenderPass_Internal_set_Void_Boolean_0;

		// Token: 0x04000954 RID: 2388
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTargetWidth_Internal_get_Int32_0;

		// Token: 0x04000955 RID: 2389
		private static readonly IntPtr NativeMethodInfoPtr_set_renderTargetWidth_Internal_set_Void_Int32_0;

		// Token: 0x04000956 RID: 2390
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTargetHeight_Internal_get_Int32_0;

		// Token: 0x04000957 RID: 2391
		private static readonly IntPtr NativeMethodInfoPtr_set_renderTargetHeight_Internal_set_Void_Int32_0;

		// Token: 0x04000958 RID: 2392
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTargetSampleCount_Internal_get_Int32_0;

		// Token: 0x04000959 RID: 2393
		private static readonly IntPtr NativeMethodInfoPtr_set_renderTargetSampleCount_Internal_set_Void_Int32_0;

		// Token: 0x0400095A RID: 2394
		private static readonly IntPtr NativeMethodInfoPtr_get_depthOnly_Internal_get_Boolean_0;

		// Token: 0x0400095B RID: 2395
		private static readonly IntPtr NativeMethodInfoPtr_set_depthOnly_Internal_set_Void_Boolean_0;

		// Token: 0x0400095C RID: 2396
		private static readonly IntPtr NativeMethodInfoPtr_get_isLastPass_Internal_get_Boolean_0;

		// Token: 0x0400095D RID: 2397
		private static readonly IntPtr NativeMethodInfoPtr_set_isLastPass_Internal_set_Void_Boolean_0;

		// Token: 0x0400095E RID: 2398
		private static readonly IntPtr NativeMethodInfoPtr_get_renderPassQueueIndex_Internal_get_Int32_0;

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeMethodInfoPtr_set_renderPassQueueIndex_Internal_set_Void_Int32_0;

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeMethodInfoPtr_get_renderTargetFormat_Internal_get_Il2CppStructArray_1_GraphicsFormat_0;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeMethodInfoPtr_set_renderTargetFormat_Internal_set_Void_Il2CppStructArray_1_GraphicsFormat_0;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveDebugHandler_Internal_DebugHandler_RenderingData_0;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureInput_Public_Void_ScriptableRenderPassInput_0;

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureColorStoreAction_Public_Void_RenderBufferStoreAction_UInt32_0;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureColorStoreActions_Public_Void_Il2CppStructArray_1_RenderBufferStoreAction_0;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureDepthStoreAction_Public_Void_RenderBufferStoreAction_0;

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureInputAttachments_Internal_Void_RenderTargetIdentifier_Boolean_0;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureInputAttachments_Internal_Void_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureInputAttachments_Internal_Void_Il2CppStructArray_1_RenderTargetIdentifier_Il2CppStructArray_1_Boolean_0;

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeMethodInfoPtr_SetInputAttachmentTransient_Internal_Void_Int32_Boolean_0;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeMethodInfoPtr_IsInputAttachmentTransient_Internal_Boolean_Int32_0;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureTarget_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureTarget_Internal_Void_RenderTargetIdentifier_RenderTargetIdentifier_GraphicsFormat_0;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureTarget_Public_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureTarget_Internal_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_Il2CppStructArray_1_GraphicsFormat_0;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureTarget_Public_Void_RenderTargetIdentifier_0;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureTarget_Internal_Void_RenderTargetIdentifier_GraphicsFormat_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureTarget_Public_Void_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureClear_Public_Void_ClearFlag_Color_0;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_New_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Virtual_New_Void_CommandBuffer_RenderTextureDescriptor_0;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_New_Void_CommandBuffer_0;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeMethodInfoPtr_OnFinishCameraStackRendering_Public_Virtual_New_Void_CommandBuffer_0;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_0;

		// Token: 0x0400097B RID: 2427
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Void_CommandBuffer_byref_RenderingData_Material_Int32_0;

		// Token: 0x0400097C RID: 2428
		private static readonly IntPtr NativeMethodInfoPtr_CreateDrawingSettings_Public_DrawingSettings_ShaderTagId_byref_RenderingData_SortingCriteria_0;

		// Token: 0x0400097D RID: 2429
		private static readonly IntPtr NativeMethodInfoPtr_CreateDrawingSettings_Public_DrawingSettings_List_1_ShaderTagId_byref_RenderingData_SortingCriteria_0;

		// Token: 0x0400097E RID: 2430
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_ScriptableRenderPass_ScriptableRenderPass_0;

		// Token: 0x0400097F RID: 2431
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_ScriptableRenderPass_ScriptableRenderPass_0;
	}
}
