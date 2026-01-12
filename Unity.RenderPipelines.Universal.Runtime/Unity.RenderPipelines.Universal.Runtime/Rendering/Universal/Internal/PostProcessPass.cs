using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001C5 RID: 453
	public class PostProcessPass : ScriptableRenderPass
	{
		// Token: 0x06001DED RID: 7661 RVA: 0x000816A8 File Offset: 0x0007F8A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 745808, RefRangeEnd = 745810, XrefRangeStart = 745749, XrefRangeEnd = 745808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PostProcessPass(RenderPassEvent evt, PostProcessData data, Material blitMaterial)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(blitMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_PostProcessData_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x00081738 File Offset: 0x0007F938
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 745812, RefRangeEnd = 745818, XrefRangeStart = 745810, XrefRangeEnd = 745812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_Cleanup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DEF RID: 7663 RVA: 0x0008177C File Offset: 0x0007F97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745818, XrefRangeEnd = 745825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup([In] ref RenderTextureDescriptor baseDescriptor, [In] ref RenderTargetHandle source, bool resolveToScreen, [In] ref RenderTargetHandle depth, [In] ref RenderTargetHandle internalLut, bool hasFinalPass, bool enableSRGBConversion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &baseDescriptor;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &source;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolveToScreen;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &depth;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &internalLut;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasFinalPass;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableSRGBConversion;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_Setup_Public_Void_byref_RenderTextureDescriptor_byref_RenderTargetHandle_Boolean_byref_RenderTargetHandle_byref_RenderTargetHandle_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x00081848 File Offset: 0x0007FA48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 745831, RefRangeEnd = 745832, XrefRangeStart = 745825, XrefRangeEnd = 745831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup([In] ref RenderTextureDescriptor baseDescriptor, [In] ref RenderTargetHandle source, RenderTargetHandle destination, [In] ref RenderTargetHandle depth, [In] ref RenderTargetHandle internalLut, bool hasFinalPass, bool enableSRGBConversion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &baseDescriptor;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &source;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &depth;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &internalLut;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasFinalPass;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableSRGBConversion;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_Setup_Public_Void_byref_RenderTextureDescriptor_byref_RenderTargetHandle_RenderTargetHandle_byref_RenderTargetHandle_byref_RenderTargetHandle_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x00081914 File Offset: 0x0007FB14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 745837, RefRangeEnd = 745838, XrefRangeStart = 745832, XrefRangeEnd = 745837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupFinalPass([In] ref RenderTargetHandle source, bool useSwapBuffer = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useSwapBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_SetupFinalPass_Public_Void_byref_RenderTargetHandle_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x0008197C File Offset: 0x0007FB7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745838, XrefRangeEnd = 745851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PostProcessPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x000819FC File Offset: 0x0007FBFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745851, XrefRangeEnd = 745862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PostProcessPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x00081A60 File Offset: 0x0007FC60
		[CallerCount(0)]
		public unsafe void ResetHistory()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_ResetHistory_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x00081AA4 File Offset: 0x0007FCA4
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanRunOnTile()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_CanRunOnTile_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x00081AF4 File Offset: 0x0007FCF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745862, XrefRangeEnd = 745942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PostProcessPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x00081B6C File Offset: 0x0007FD6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 745945, RefRangeEnd = 745947, XrefRangeStart = 745942, XrefRangeEnd = 745945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTextureDescriptor GetCompatibleDescriptor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_GetCompatibleDescriptor_Private_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x00081BBC File Offset: 0x0007FDBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745947, XrefRangeEnd = 745949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTextureDescriptor GetCompatibleDescriptor(int width, int height, GraphicsFormat format, int depthBufferBits = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBufferBits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_GetCompatibleDescriptor_Private_RenderTextureDescriptor_Int32_Int32_GraphicsFormat_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x00081C58 File Offset: 0x0007FE58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745949, XrefRangeEnd = 745950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequireSRGBConversionBlitToBackBuffer(CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_RequireSRGBConversionBlitToBackBuffer_Private_Boolean_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x00081CC4 File Offset: 0x0007FEC4
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 745956, RefRangeEnd = 745973, XrefRangeStart = 745950, XrefRangeEnd = 745956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Blit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int passIndex = 0)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_Blit_Private_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x00081D70 File Offset: 0x0007FF70
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 745981, RefRangeEnd = 745985, XrefRangeStart = 745973, XrefRangeEnd = 745981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawFullscreenMesh(CommandBuffer cmd, Material material, int passIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_DrawFullscreenMesh_Private_Void_CommandBuffer_Material_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x00081DF4 File Offset: 0x0007FFF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746232, RefRangeEnd = 746233, XrefRangeStart = 745985, XrefRangeEnd = 746232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Render(CommandBuffer cmd, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_Render_Private_Void_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x00081E68 File Offset: 0x00080068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746235, RefRangeEnd = 746236, XrefRangeStart = 746233, XrefRangeEnd = 746235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BuiltinRenderTextureType BlitDstDiscardContent(CommandBuffer cmd, RenderTargetIdentifier rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_BlitDstDiscardContent_Private_BuiltinRenderTextureType_CommandBuffer_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x00081EE4 File Offset: 0x000800E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746318, RefRangeEnd = 746319, XrefRangeStart = 746236, XrefRangeEnd = 746318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoSubpixelMorphologicalAntialiasing(ref CameraData cameraData, CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_DoSubpixelMorphologicalAntialiasing_Private_Void_byref_CameraData_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x00081F7C File Offset: 0x0008017C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 746319, XrefRangeEnd = 746320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoDepthOfField(Camera camera, CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Rect pixelRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_DoDepthOfField_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x00082028 File Offset: 0x00080228
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746411, RefRangeEnd = 746412, XrefRangeStart = 746320, XrefRangeEnd = 746411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoGaussianDepthOfField(Camera camera, CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Rect pixelRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_DoGaussianDepthOfField_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x000820D4 File Offset: 0x000802D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746424, RefRangeEnd = 746425, XrefRangeStart = 746412, XrefRangeEnd = 746424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareBokehKernel(float maxRadius, float rcpAspect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxRadius;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rcpAspect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_PrepareBokehKernel_Private_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x0008213C File Offset: 0x0008033C
		[CallerCount(0)]
		public unsafe static float GetMaxBokehRadiusInPixels(float viewportHeight)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewportHeight;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_GetMaxBokehRadiusInPixels_Private_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x00082190 File Offset: 0x00080390
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 746497, RefRangeEnd = 746499, XrefRangeStart = 746425, XrefRangeEnd = 746497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoBokehDepthOfField(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Rect pixelRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_DoBokehDepthOfField_Private_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x00082224 File Offset: 0x00080424
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746504, RefRangeEnd = 746505, XrefRangeStart = 746499, XrefRangeEnd = 746504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetLensFlareLightAttenuation(Light light, Camera cam, Vector3 wo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_GetLensFlareLightAttenuation_Private_Static_Single_Light_Camera_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x000822A8 File Offset: 0x000804A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746539, RefRangeEnd = 746540, XrefRangeStart = 746505, XrefRangeEnd = 746539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoLensFlareDatadriven(Camera camera, CommandBuffer cmd, RenderTargetIdentifier source, bool usePanini, float paniniDistance, float paniniCropToFit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref usePanini;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paniniDistance;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paniniCropToFit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_DoLensFlareDatadriven_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_Boolean_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x00082368 File Offset: 0x00080568
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746554, RefRangeEnd = 746555, XrefRangeStart = 746540, XrefRangeEnd = 746554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateMotionBlurMatrices(ref Material material, Camera camera, XRPass xr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(material);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xr);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_UpdateMotionBlurMatrices_Private_Void_byref_Material_Camera_XRPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			material = ((intPtr4 == 0) ? null : new Material(intPtr4));
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x00082414 File Offset: 0x00080614
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746567, RefRangeEnd = 746568, XrefRangeStart = 746555, XrefRangeEnd = 746567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoMotionBlur(CameraData cameraData, CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_DoMotionBlur_Private_Void_CameraData_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x000824B0 File Offset: 0x000806B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746590, RefRangeEnd = 746591, XrefRangeStart = 746568, XrefRangeEnd = 746590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoPaniniProjection(Camera camera, CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_DoPaniniProjection_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x00082548 File Offset: 0x00080748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 746591, XrefRangeEnd = 746593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 CalcViewExtents(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_CalcViewExtents_Private_Vector2_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x000825B0 File Offset: 0x000807B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 746593, XrefRangeEnd = 746597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 CalcCropExtents(Camera camera, float d)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_CalcCropExtents_Private_Vector2_Camera_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x0008262C File Offset: 0x0008082C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746710, RefRangeEnd = 746711, XrefRangeStart = 746597, XrefRangeEnd = 746710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupBloom(CommandBuffer cmd, RenderTargetIdentifier source, Material uberMaterial)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uberMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_SetupBloom_Private_Void_CommandBuffer_RenderTargetIdentifier_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x000826B0 File Offset: 0x000808B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746725, RefRangeEnd = 746726, XrefRangeStart = 746711, XrefRangeEnd = 746725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupLensDistortion(Material material, bool isSceneView)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSceneView;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_SetupLensDistortion_Private_Void_Material_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x0008271C File Offset: 0x0008091C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 746726, XrefRangeEnd = 746735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupChromaticAberration(Material material)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_SetupChromaticAberration_Private_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x00082778 File Offset: 0x00080978
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746743, RefRangeEnd = 746744, XrefRangeStart = 746735, XrefRangeEnd = 746743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupVignette(Material material)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_SetupVignette_Private_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x000827D4 File Offset: 0x000809D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746769, RefRangeEnd = 746770, XrefRangeStart = 746744, XrefRangeEnd = 746769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupColorGrading(CommandBuffer cmd, ref RenderingData renderingData, Material material)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_SetupColorGrading_Private_Void_CommandBuffer_byref_RenderingData_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x00082860 File Offset: 0x00080A60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 746775, RefRangeEnd = 746777, XrefRangeStart = 746770, XrefRangeEnd = 746775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupGrain([In] ref CameraData cameraData, Material material)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_SetupGrain_Private_Void_byref_CameraData_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x000828D4 File Offset: 0x00080AD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 746777, XrefRangeEnd = 746781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupDithering([In] ref CameraData cameraData, Material material)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_SetupDithering_Private_Void_byref_CameraData_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x00082948 File Offset: 0x00080B48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 746920, RefRangeEnd = 746921, XrefRangeStart = 746781, XrefRangeEnd = 746920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderFinalPass(CommandBuffer cmd, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr_RenderFinalPass_Private_Void_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x000829BC File Offset: 0x00080BBC
		[CallerCount(0)]
		public unsafe RenderTargetIdentifier _Render_g__GetSource_57_0(ref PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique A_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr__Render_g__GetSource_57_0_Private_RenderTargetIdentifier_byref_ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x00082A24 File Offset: 0x00080C24
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 746932, RefRangeEnd = 746937, XrefRangeStart = 746921, XrefRangeEnd = 746932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetIdentifier _Render_g__GetDestination_57_1(ref PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique A_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr__Render_g__GetDestination_57_1_Private_RenderTargetIdentifier_byref_ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x00082A8C File Offset: 0x00080C8C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 746944, RefRangeEnd = 746949, XrefRangeStart = 746937, XrefRangeEnd = 746944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Render_g__Swap_57_2(ref ScriptableRenderer r, ref PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique A_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(r);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_2);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.NativeMethodInfoPtr__Render_g__Swap_57_2_Private_Void_byref_ScriptableRenderer_byref_ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			r = ((intPtr4 == 0) ? null : new ScriptableRenderer(intPtr4));
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x00082B20 File Offset: 0x00080D20
		// Note: this type is marked as 'beforefieldinit'.
		static PostProcessPass()
		{
			Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "PostProcessPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr);
			PostProcessPass.NativeFieldInfoPtr_m_Descriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_Descriptor");
			PostProcessPass.NativeFieldInfoPtr_m_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_Source");
			PostProcessPass.NativeFieldInfoPtr_m_Destination = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_Destination");
			PostProcessPass.NativeFieldInfoPtr_m_Depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_Depth");
			PostProcessPass.NativeFieldInfoPtr_m_InternalLut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_InternalLut");
			PostProcessPass.NativeFieldInfoPtr_k_RenderPostProcessingTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "k_RenderPostProcessingTag");
			PostProcessPass.NativeFieldInfoPtr_k_RenderFinalPostProcessingTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "k_RenderFinalPostProcessingTag");
			PostProcessPass.NativeFieldInfoPtr_m_ProfilingRenderPostProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_ProfilingRenderPostProcessing");
			PostProcessPass.NativeFieldInfoPtr_m_ProfilingRenderFinalPostProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_ProfilingRenderFinalPostProcessing");
			PostProcessPass.NativeFieldInfoPtr_m_Materials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_Materials");
			PostProcessPass.NativeFieldInfoPtr_m_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_Data");
			PostProcessPass.NativeFieldInfoPtr_m_DepthOfField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_DepthOfField");
			PostProcessPass.NativeFieldInfoPtr_m_MotionBlur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_MotionBlur");
			PostProcessPass.NativeFieldInfoPtr_m_PaniniProjection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_PaniniProjection");
			PostProcessPass.NativeFieldInfoPtr_m_Bloom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_Bloom");
			PostProcessPass.NativeFieldInfoPtr_m_LensDistortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_LensDistortion");
			PostProcessPass.NativeFieldInfoPtr_m_ChromaticAberration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_ChromaticAberration");
			PostProcessPass.NativeFieldInfoPtr_m_Vignette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_Vignette");
			PostProcessPass.NativeFieldInfoPtr_m_ColorLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_ColorLookup");
			PostProcessPass.NativeFieldInfoPtr_m_ColorAdjustments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_ColorAdjustments");
			PostProcessPass.NativeFieldInfoPtr_m_Tonemapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_Tonemapping");
			PostProcessPass.NativeFieldInfoPtr_m_FilmGrain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_FilmGrain");
			PostProcessPass.NativeFieldInfoPtr_k_MaxPyramidSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "k_MaxPyramidSize");
			PostProcessPass.NativeFieldInfoPtr_m_DefaultHDRFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_DefaultHDRFormat");
			PostProcessPass.NativeFieldInfoPtr_m_UseRGBM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_UseRGBM");
			PostProcessPass.NativeFieldInfoPtr_m_SMAAEdgeFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_SMAAEdgeFormat");
			PostProcessPass.NativeFieldInfoPtr_m_GaussianCoCFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_GaussianCoCFormat");
			PostProcessPass.NativeFieldInfoPtr_m_ResetHistory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_ResetHistory");
			PostProcessPass.NativeFieldInfoPtr_m_DitheringTextureIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_DitheringTextureIndex");
			PostProcessPass.NativeFieldInfoPtr_m_MRT2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_MRT2");
			PostProcessPass.NativeFieldInfoPtr_m_BokehKernel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_BokehKernel");
			PostProcessPass.NativeFieldInfoPtr_m_BokehHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_BokehHash");
			PostProcessPass.NativeFieldInfoPtr_m_BokehMaxRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_BokehMaxRadius");
			PostProcessPass.NativeFieldInfoPtr_m_BokehRCPAspect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_BokehRCPAspect");
			PostProcessPass.NativeFieldInfoPtr_m_IsFinalPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_IsFinalPass");
			PostProcessPass.NativeFieldInfoPtr_m_HasFinalPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_HasFinalPass");
			PostProcessPass.NativeFieldInfoPtr_m_EnableSRGBConversionIfNeeded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_EnableSRGBConversionIfNeeded");
			PostProcessPass.NativeFieldInfoPtr_m_UseDrawProcedural = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_UseDrawProcedural");
			PostProcessPass.NativeFieldInfoPtr_m_UseFastSRGBLinearConversion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_UseFastSRGBLinearConversion");
			PostProcessPass.NativeFieldInfoPtr_m_ResolveToScreen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_ResolveToScreen");
			PostProcessPass.NativeFieldInfoPtr_m_UseSwapBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_UseSwapBuffer");
			PostProcessPass.NativeFieldInfoPtr_m_BlitMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "m_BlitMaterial");
			PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_ViewProjM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "kShaderPropertyId_ViewProjM");
			PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_PrevViewProjM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "kShaderPropertyId_PrevViewProjM");
			PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_ViewProjMStereo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "kShaderPropertyId_ViewProjMStereo");
			PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_PrevViewProjMStereo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "kShaderPropertyId_PrevViewProjMStereo");
			PostProcessPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_PostProcessData_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665864);
			PostProcessPass.NativeMethodInfoPtr_Cleanup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665865);
			PostProcessPass.NativeMethodInfoPtr_Setup_Public_Void_byref_RenderTextureDescriptor_byref_RenderTargetHandle_Boolean_byref_RenderTargetHandle_byref_RenderTargetHandle_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665866);
			PostProcessPass.NativeMethodInfoPtr_Setup_Public_Void_byref_RenderTextureDescriptor_byref_RenderTargetHandle_RenderTargetHandle_byref_RenderTargetHandle_byref_RenderTargetHandle_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665867);
			PostProcessPass.NativeMethodInfoPtr_SetupFinalPass_Public_Void_byref_RenderTargetHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665868);
			PostProcessPass.NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665869);
			PostProcessPass.NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665870);
			PostProcessPass.NativeMethodInfoPtr_ResetHistory_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665871);
			PostProcessPass.NativeMethodInfoPtr_CanRunOnTile_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665872);
			PostProcessPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665873);
			PostProcessPass.NativeMethodInfoPtr_GetCompatibleDescriptor_Private_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665874);
			PostProcessPass.NativeMethodInfoPtr_GetCompatibleDescriptor_Private_RenderTextureDescriptor_Int32_Int32_GraphicsFormat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665875);
			PostProcessPass.NativeMethodInfoPtr_RequireSRGBConversionBlitToBackBuffer_Private_Boolean_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665876);
			PostProcessPass.NativeMethodInfoPtr_Blit_Private_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665877);
			PostProcessPass.NativeMethodInfoPtr_DrawFullscreenMesh_Private_Void_CommandBuffer_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665878);
			PostProcessPass.NativeMethodInfoPtr_Render_Private_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665879);
			PostProcessPass.NativeMethodInfoPtr_BlitDstDiscardContent_Private_BuiltinRenderTextureType_CommandBuffer_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665880);
			PostProcessPass.NativeMethodInfoPtr_DoSubpixelMorphologicalAntialiasing_Private_Void_byref_CameraData_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665881);
			PostProcessPass.NativeMethodInfoPtr_DoDepthOfField_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665882);
			PostProcessPass.NativeMethodInfoPtr_DoGaussianDepthOfField_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665883);
			PostProcessPass.NativeMethodInfoPtr_PrepareBokehKernel_Private_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665884);
			PostProcessPass.NativeMethodInfoPtr_GetMaxBokehRadiusInPixels_Private_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665885);
			PostProcessPass.NativeMethodInfoPtr_DoBokehDepthOfField_Private_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665886);
			PostProcessPass.NativeMethodInfoPtr_GetLensFlareLightAttenuation_Private_Static_Single_Light_Camera_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665887);
			PostProcessPass.NativeMethodInfoPtr_DoLensFlareDatadriven_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_Boolean_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665888);
			PostProcessPass.NativeMethodInfoPtr_UpdateMotionBlurMatrices_Private_Void_byref_Material_Camera_XRPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665889);
			PostProcessPass.NativeMethodInfoPtr_DoMotionBlur_Private_Void_CameraData_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665890);
			PostProcessPass.NativeMethodInfoPtr_DoPaniniProjection_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665891);
			PostProcessPass.NativeMethodInfoPtr_CalcViewExtents_Private_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665892);
			PostProcessPass.NativeMethodInfoPtr_CalcCropExtents_Private_Vector2_Camera_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665893);
			PostProcessPass.NativeMethodInfoPtr_SetupBloom_Private_Void_CommandBuffer_RenderTargetIdentifier_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665894);
			PostProcessPass.NativeMethodInfoPtr_SetupLensDistortion_Private_Void_Material_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665895);
			PostProcessPass.NativeMethodInfoPtr_SetupChromaticAberration_Private_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665896);
			PostProcessPass.NativeMethodInfoPtr_SetupVignette_Private_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665897);
			PostProcessPass.NativeMethodInfoPtr_SetupColorGrading_Private_Void_CommandBuffer_byref_RenderingData_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665898);
			PostProcessPass.NativeMethodInfoPtr_SetupGrain_Private_Void_byref_CameraData_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665899);
			PostProcessPass.NativeMethodInfoPtr_SetupDithering_Private_Void_byref_CameraData_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665900);
			PostProcessPass.NativeMethodInfoPtr_RenderFinalPass_Private_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665901);
			PostProcessPass.NativeMethodInfoPtr__Render_g__GetSource_57_0_Private_RenderTargetIdentifier_byref_ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665903);
			PostProcessPass.NativeMethodInfoPtr__Render_g__GetDestination_57_1_Private_RenderTargetIdentifier_byref_ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665904);
			PostProcessPass.NativeMethodInfoPtr__Render_g__Swap_57_2_Private_Void_byref_ScriptableRenderer_byref_ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, 100665905);
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x00003854 File Offset: 0x00001A54
		public PostProcessPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x0008321C File Offset: 0x0008141C
		// (set) Token: 0x06001E19 RID: 7705 RVA: 0x00083244 File Offset: 0x00081444
		public unsafe RenderTextureDescriptor m_Descriptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Descriptor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Descriptor)) = value;
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x00083268 File Offset: 0x00081468
		// (set) Token: 0x06001E1B RID: 7707 RVA: 0x00083290 File Offset: 0x00081490
		public unsafe RenderTargetIdentifier m_Source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Source);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Source)) = value;
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x000832B4 File Offset: 0x000814B4
		// (set) Token: 0x06001E1D RID: 7709 RVA: 0x000832DC File Offset: 0x000814DC
		public unsafe RenderTargetHandle m_Destination
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Destination);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Destination)) = value;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x00083300 File Offset: 0x00081500
		// (set) Token: 0x06001E1F RID: 7711 RVA: 0x00083328 File Offset: 0x00081528
		public unsafe RenderTargetHandle m_Depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Depth)) = value;
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x0008334C File Offset: 0x0008154C
		// (set) Token: 0x06001E21 RID: 7713 RVA: 0x00083374 File Offset: 0x00081574
		public unsafe RenderTargetHandle m_InternalLut
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_InternalLut);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_InternalLut)) = value;
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x00083398 File Offset: 0x00081598
		// (set) Token: 0x06001E23 RID: 7715 RVA: 0x000833B8 File Offset: 0x000815B8
		public unsafe static string k_RenderPostProcessingTag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PostProcessPass.NativeFieldInfoPtr_k_RenderPostProcessingTag, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PostProcessPass.NativeFieldInfoPtr_k_RenderPostProcessingTag, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x000833D0 File Offset: 0x000815D0
		// (set) Token: 0x06001E25 RID: 7717 RVA: 0x000833F0 File Offset: 0x000815F0
		public unsafe static string k_RenderFinalPostProcessingTag
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PostProcessPass.NativeFieldInfoPtr_k_RenderFinalPostProcessingTag, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PostProcessPass.NativeFieldInfoPtr_k_RenderFinalPostProcessingTag, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x00083408 File Offset: 0x00081608
		// (set) Token: 0x06001E27 RID: 7719 RVA: 0x00083433 File Offset: 0x00081633
		public unsafe static ProfilingSampler m_ProfilingRenderPostProcessing
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PostProcessPass.NativeFieldInfoPtr_m_ProfilingRenderPostProcessing, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PostProcessPass.NativeFieldInfoPtr_m_ProfilingRenderPostProcessing, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06001E28 RID: 7720 RVA: 0x00083448 File Offset: 0x00081648
		// (set) Token: 0x06001E29 RID: 7721 RVA: 0x00083473 File Offset: 0x00081673
		public unsafe static ProfilingSampler m_ProfilingRenderFinalPostProcessing
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PostProcessPass.NativeFieldInfoPtr_m_ProfilingRenderFinalPostProcessing, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PostProcessPass.NativeFieldInfoPtr_m_ProfilingRenderFinalPostProcessing, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06001E2A RID: 7722 RVA: 0x00083488 File Offset: 0x00081688
		// (set) Token: 0x06001E2B RID: 7723 RVA: 0x000834BC File Offset: 0x000816BC
		public unsafe PostProcessPass.MaterialLibrary m_Materials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Materials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessPass.MaterialLibrary>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Materials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x000834E4 File Offset: 0x000816E4
		// (set) Token: 0x06001E2D RID: 7725 RVA: 0x00083518 File Offset: 0x00081718
		public unsafe PostProcessData m_Data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x00083540 File Offset: 0x00081740
		// (set) Token: 0x06001E2F RID: 7727 RVA: 0x00083574 File Offset: 0x00081774
		public unsafe DepthOfField m_DepthOfField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_DepthOfField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DepthOfField>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_DepthOfField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x0008359C File Offset: 0x0008179C
		// (set) Token: 0x06001E31 RID: 7729 RVA: 0x000835D0 File Offset: 0x000817D0
		public unsafe MotionBlur m_MotionBlur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_MotionBlur);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MotionBlur>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_MotionBlur), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x000835F8 File Offset: 0x000817F8
		// (set) Token: 0x06001E33 RID: 7731 RVA: 0x0008362C File Offset: 0x0008182C
		public unsafe PaniniProjection m_PaniniProjection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_PaniniProjection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaniniProjection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_PaniniProjection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x00083654 File Offset: 0x00081854
		// (set) Token: 0x06001E35 RID: 7733 RVA: 0x00083688 File Offset: 0x00081888
		public unsafe Bloom m_Bloom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Bloom);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Bloom>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Bloom), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x000836B0 File Offset: 0x000818B0
		// (set) Token: 0x06001E37 RID: 7735 RVA: 0x000836E4 File Offset: 0x000818E4
		public unsafe LensDistortion m_LensDistortion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_LensDistortion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LensDistortion>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_LensDistortion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x0008370C File Offset: 0x0008190C
		// (set) Token: 0x06001E39 RID: 7737 RVA: 0x00083740 File Offset: 0x00081940
		public unsafe ChromaticAberration m_ChromaticAberration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ChromaticAberration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ChromaticAberration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ChromaticAberration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x00083768 File Offset: 0x00081968
		// (set) Token: 0x06001E3B RID: 7739 RVA: 0x0008379C File Offset: 0x0008199C
		public unsafe Vignette m_Vignette
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Vignette);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vignette>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Vignette), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x000837C4 File Offset: 0x000819C4
		// (set) Token: 0x06001E3D RID: 7741 RVA: 0x000837F8 File Offset: 0x000819F8
		public unsafe ColorLookup m_ColorLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ColorLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorLookup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ColorLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x00083820 File Offset: 0x00081A20
		// (set) Token: 0x06001E3F RID: 7743 RVA: 0x00083854 File Offset: 0x00081A54
		public unsafe ColorAdjustments m_ColorAdjustments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ColorAdjustments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorAdjustments>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ColorAdjustments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x0008387C File Offset: 0x00081A7C
		// (set) Token: 0x06001E41 RID: 7745 RVA: 0x000838B0 File Offset: 0x00081AB0
		public unsafe Tonemapping m_Tonemapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Tonemapping);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Tonemapping>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_Tonemapping), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x000838D8 File Offset: 0x00081AD8
		// (set) Token: 0x06001E43 RID: 7747 RVA: 0x0008390C File Offset: 0x00081B0C
		public unsafe FilmGrain m_FilmGrain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_FilmGrain);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FilmGrain>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_FilmGrain), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x00083934 File Offset: 0x00081B34
		// (set) Token: 0x06001E45 RID: 7749 RVA: 0x00083952 File Offset: 0x00081B52
		public unsafe static int k_MaxPyramidSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PostProcessPass.NativeFieldInfoPtr_k_MaxPyramidSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PostProcessPass.NativeFieldInfoPtr_k_MaxPyramidSize, (void*)(&value));
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x00083964 File Offset: 0x00081B64
		// (set) Token: 0x06001E47 RID: 7751 RVA: 0x0008398C File Offset: 0x00081B8C
		public unsafe GraphicsFormat m_DefaultHDRFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_DefaultHDRFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_DefaultHDRFormat)) = value;
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x000839B0 File Offset: 0x00081BB0
		// (set) Token: 0x06001E49 RID: 7753 RVA: 0x000839D8 File Offset: 0x00081BD8
		public unsafe bool m_UseRGBM
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_UseRGBM);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_UseRGBM)) = value;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x000839FC File Offset: 0x00081BFC
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x00083A24 File Offset: 0x00081C24
		public unsafe GraphicsFormat m_SMAAEdgeFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_SMAAEdgeFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_SMAAEdgeFormat)) = value;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x00083A48 File Offset: 0x00081C48
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x00083A70 File Offset: 0x00081C70
		public unsafe GraphicsFormat m_GaussianCoCFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_GaussianCoCFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_GaussianCoCFormat)) = value;
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x00083A94 File Offset: 0x00081C94
		// (set) Token: 0x06001E4F RID: 7759 RVA: 0x00083ABC File Offset: 0x00081CBC
		public unsafe bool m_ResetHistory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ResetHistory);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ResetHistory)) = value;
			}
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x00083AE0 File Offset: 0x00081CE0
		// (set) Token: 0x06001E51 RID: 7761 RVA: 0x00083B08 File Offset: 0x00081D08
		public unsafe int m_DitheringTextureIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_DitheringTextureIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_DitheringTextureIndex)) = value;
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x00083B2C File Offset: 0x00081D2C
		// (set) Token: 0x06001E53 RID: 7763 RVA: 0x00083B60 File Offset: 0x00081D60
		public unsafe Il2CppStructArray<RenderTargetIdentifier> m_MRT2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_MRT2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_MRT2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x00083B88 File Offset: 0x00081D88
		// (set) Token: 0x06001E55 RID: 7765 RVA: 0x00083BBC File Offset: 0x00081DBC
		public unsafe Il2CppStructArray<Vector4> m_BokehKernel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BokehKernel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BokehKernel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x00083BE4 File Offset: 0x00081DE4
		// (set) Token: 0x06001E57 RID: 7767 RVA: 0x00083C0C File Offset: 0x00081E0C
		public unsafe int m_BokehHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BokehHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BokehHash)) = value;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x00083C30 File Offset: 0x00081E30
		// (set) Token: 0x06001E59 RID: 7769 RVA: 0x00083C58 File Offset: 0x00081E58
		public unsafe float m_BokehMaxRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BokehMaxRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BokehMaxRadius)) = value;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x00083C7C File Offset: 0x00081E7C
		// (set) Token: 0x06001E5B RID: 7771 RVA: 0x00083CA4 File Offset: 0x00081EA4
		public unsafe float m_BokehRCPAspect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BokehRCPAspect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BokehRCPAspect)) = value;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06001E5C RID: 7772 RVA: 0x00083CC8 File Offset: 0x00081EC8
		// (set) Token: 0x06001E5D RID: 7773 RVA: 0x00083CF0 File Offset: 0x00081EF0
		public unsafe bool m_IsFinalPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_IsFinalPass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_IsFinalPass)) = value;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06001E5E RID: 7774 RVA: 0x00083D14 File Offset: 0x00081F14
		// (set) Token: 0x06001E5F RID: 7775 RVA: 0x00083D3C File Offset: 0x00081F3C
		public unsafe bool m_HasFinalPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_HasFinalPass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_HasFinalPass)) = value;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06001E60 RID: 7776 RVA: 0x00083D60 File Offset: 0x00081F60
		// (set) Token: 0x06001E61 RID: 7777 RVA: 0x00083D88 File Offset: 0x00081F88
		public unsafe bool m_EnableSRGBConversionIfNeeded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_EnableSRGBConversionIfNeeded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_EnableSRGBConversionIfNeeded)) = value;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06001E62 RID: 7778 RVA: 0x00083DAC File Offset: 0x00081FAC
		// (set) Token: 0x06001E63 RID: 7779 RVA: 0x00083DD4 File Offset: 0x00081FD4
		public unsafe bool m_UseDrawProcedural
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_UseDrawProcedural);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_UseDrawProcedural)) = value;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06001E64 RID: 7780 RVA: 0x00083DF8 File Offset: 0x00081FF8
		// (set) Token: 0x06001E65 RID: 7781 RVA: 0x00083E20 File Offset: 0x00082020
		public unsafe bool m_UseFastSRGBLinearConversion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_UseFastSRGBLinearConversion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_UseFastSRGBLinearConversion)) = value;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06001E66 RID: 7782 RVA: 0x00083E44 File Offset: 0x00082044
		// (set) Token: 0x06001E67 RID: 7783 RVA: 0x00083E6C File Offset: 0x0008206C
		public unsafe bool m_ResolveToScreen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ResolveToScreen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_ResolveToScreen)) = value;
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06001E68 RID: 7784 RVA: 0x00083E90 File Offset: 0x00082090
		// (set) Token: 0x06001E69 RID: 7785 RVA: 0x00083EB8 File Offset: 0x000820B8
		public unsafe bool m_UseSwapBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_UseSwapBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_UseSwapBuffer)) = value;
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x00083EDC File Offset: 0x000820DC
		// (set) Token: 0x06001E6B RID: 7787 RVA: 0x00083F10 File Offset: 0x00082110
		public unsafe Material m_BlitMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BlitMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.NativeFieldInfoPtr_m_BlitMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06001E6C RID: 7788 RVA: 0x00083F38 File Offset: 0x00082138
		// (set) Token: 0x06001E6D RID: 7789 RVA: 0x00083F56 File Offset: 0x00082156
		public unsafe static int kShaderPropertyId_ViewProjM
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_ViewProjM, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_ViewProjM, (void*)(&value));
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06001E6E RID: 7790 RVA: 0x00083F68 File Offset: 0x00082168
		// (set) Token: 0x06001E6F RID: 7791 RVA: 0x00083F86 File Offset: 0x00082186
		public unsafe static int kShaderPropertyId_PrevViewProjM
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_PrevViewProjM, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_PrevViewProjM, (void*)(&value));
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06001E70 RID: 7792 RVA: 0x00083F98 File Offset: 0x00082198
		// (set) Token: 0x06001E71 RID: 7793 RVA: 0x00083FB6 File Offset: 0x000821B6
		public unsafe static int kShaderPropertyId_ViewProjMStereo
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_ViewProjMStereo, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_ViewProjMStereo, (void*)(&value));
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x00083FC8 File Offset: 0x000821C8
		// (set) Token: 0x06001E73 RID: 7795 RVA: 0x00083FE6 File Offset: 0x000821E6
		public unsafe static int kShaderPropertyId_PrevViewProjMStereo
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_PrevViewProjMStereo, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PostProcessPass.NativeFieldInfoPtr_kShaderPropertyId_PrevViewProjMStereo, (void*)(&value));
			}
		}

		// Token: 0x040014F8 RID: 5368
		private static readonly IntPtr NativeFieldInfoPtr_m_Descriptor;

		// Token: 0x040014F9 RID: 5369
		private static readonly IntPtr NativeFieldInfoPtr_m_Source;

		// Token: 0x040014FA RID: 5370
		private static readonly IntPtr NativeFieldInfoPtr_m_Destination;

		// Token: 0x040014FB RID: 5371
		private static readonly IntPtr NativeFieldInfoPtr_m_Depth;

		// Token: 0x040014FC RID: 5372
		private static readonly IntPtr NativeFieldInfoPtr_m_InternalLut;

		// Token: 0x040014FD RID: 5373
		private static readonly IntPtr NativeFieldInfoPtr_k_RenderPostProcessingTag;

		// Token: 0x040014FE RID: 5374
		private static readonly IntPtr NativeFieldInfoPtr_k_RenderFinalPostProcessingTag;

		// Token: 0x040014FF RID: 5375
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingRenderPostProcessing;

		// Token: 0x04001500 RID: 5376
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingRenderFinalPostProcessing;

		// Token: 0x04001501 RID: 5377
		private static readonly IntPtr NativeFieldInfoPtr_m_Materials;

		// Token: 0x04001502 RID: 5378
		private static readonly IntPtr NativeFieldInfoPtr_m_Data;

		// Token: 0x04001503 RID: 5379
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthOfField;

		// Token: 0x04001504 RID: 5380
		private static readonly IntPtr NativeFieldInfoPtr_m_MotionBlur;

		// Token: 0x04001505 RID: 5381
		private static readonly IntPtr NativeFieldInfoPtr_m_PaniniProjection;

		// Token: 0x04001506 RID: 5382
		private static readonly IntPtr NativeFieldInfoPtr_m_Bloom;

		// Token: 0x04001507 RID: 5383
		private static readonly IntPtr NativeFieldInfoPtr_m_LensDistortion;

		// Token: 0x04001508 RID: 5384
		private static readonly IntPtr NativeFieldInfoPtr_m_ChromaticAberration;

		// Token: 0x04001509 RID: 5385
		private static readonly IntPtr NativeFieldInfoPtr_m_Vignette;

		// Token: 0x0400150A RID: 5386
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorLookup;

		// Token: 0x0400150B RID: 5387
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorAdjustments;

		// Token: 0x0400150C RID: 5388
		private static readonly IntPtr NativeFieldInfoPtr_m_Tonemapping;

		// Token: 0x0400150D RID: 5389
		private static readonly IntPtr NativeFieldInfoPtr_m_FilmGrain;

		// Token: 0x0400150E RID: 5390
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxPyramidSize;

		// Token: 0x0400150F RID: 5391
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultHDRFormat;

		// Token: 0x04001510 RID: 5392
		private static readonly IntPtr NativeFieldInfoPtr_m_UseRGBM;

		// Token: 0x04001511 RID: 5393
		private static readonly IntPtr NativeFieldInfoPtr_m_SMAAEdgeFormat;

		// Token: 0x04001512 RID: 5394
		private static readonly IntPtr NativeFieldInfoPtr_m_GaussianCoCFormat;

		// Token: 0x04001513 RID: 5395
		private static readonly IntPtr NativeFieldInfoPtr_m_ResetHistory;

		// Token: 0x04001514 RID: 5396
		private static readonly IntPtr NativeFieldInfoPtr_m_DitheringTextureIndex;

		// Token: 0x04001515 RID: 5397
		private static readonly IntPtr NativeFieldInfoPtr_m_MRT2;

		// Token: 0x04001516 RID: 5398
		private static readonly IntPtr NativeFieldInfoPtr_m_BokehKernel;

		// Token: 0x04001517 RID: 5399
		private static readonly IntPtr NativeFieldInfoPtr_m_BokehHash;

		// Token: 0x04001518 RID: 5400
		private static readonly IntPtr NativeFieldInfoPtr_m_BokehMaxRadius;

		// Token: 0x04001519 RID: 5401
		private static readonly IntPtr NativeFieldInfoPtr_m_BokehRCPAspect;

		// Token: 0x0400151A RID: 5402
		private static readonly IntPtr NativeFieldInfoPtr_m_IsFinalPass;

		// Token: 0x0400151B RID: 5403
		private static readonly IntPtr NativeFieldInfoPtr_m_HasFinalPass;

		// Token: 0x0400151C RID: 5404
		private static readonly IntPtr NativeFieldInfoPtr_m_EnableSRGBConversionIfNeeded;

		// Token: 0x0400151D RID: 5405
		private static readonly IntPtr NativeFieldInfoPtr_m_UseDrawProcedural;

		// Token: 0x0400151E RID: 5406
		private static readonly IntPtr NativeFieldInfoPtr_m_UseFastSRGBLinearConversion;

		// Token: 0x0400151F RID: 5407
		private static readonly IntPtr NativeFieldInfoPtr_m_ResolveToScreen;

		// Token: 0x04001520 RID: 5408
		private static readonly IntPtr NativeFieldInfoPtr_m_UseSwapBuffer;

		// Token: 0x04001521 RID: 5409
		private static readonly IntPtr NativeFieldInfoPtr_m_BlitMaterial;

		// Token: 0x04001522 RID: 5410
		private static readonly IntPtr NativeFieldInfoPtr_kShaderPropertyId_ViewProjM;

		// Token: 0x04001523 RID: 5411
		private static readonly IntPtr NativeFieldInfoPtr_kShaderPropertyId_PrevViewProjM;

		// Token: 0x04001524 RID: 5412
		private static readonly IntPtr NativeFieldInfoPtr_kShaderPropertyId_ViewProjMStereo;

		// Token: 0x04001525 RID: 5413
		private static readonly IntPtr NativeFieldInfoPtr_kShaderPropertyId_PrevViewProjMStereo;

		// Token: 0x04001526 RID: 5414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_PostProcessData_Material_0;

		// Token: 0x04001527 RID: 5415
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Void_0;

		// Token: 0x04001528 RID: 5416
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_byref_RenderTextureDescriptor_byref_RenderTargetHandle_Boolean_byref_RenderTargetHandle_byref_RenderTargetHandle_Boolean_Boolean_0;

		// Token: 0x04001529 RID: 5417
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_byref_RenderTextureDescriptor_byref_RenderTargetHandle_RenderTargetHandle_byref_RenderTargetHandle_byref_RenderTargetHandle_Boolean_Boolean_0;

		// Token: 0x0400152A RID: 5418
		private static readonly IntPtr NativeMethodInfoPtr_SetupFinalPass_Public_Void_byref_RenderTargetHandle_Boolean_0;

		// Token: 0x0400152B RID: 5419
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraSetup_Public_Virtual_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x0400152C RID: 5420
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Virtual_Void_CommandBuffer_0;

		// Token: 0x0400152D RID: 5421
		private static readonly IntPtr NativeMethodInfoPtr_ResetHistory_Public_Void_0;

		// Token: 0x0400152E RID: 5422
		private static readonly IntPtr NativeMethodInfoPtr_CanRunOnTile_Public_Boolean_0;

		// Token: 0x0400152F RID: 5423
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x04001530 RID: 5424
		private static readonly IntPtr NativeMethodInfoPtr_GetCompatibleDescriptor_Private_RenderTextureDescriptor_0;

		// Token: 0x04001531 RID: 5425
		private static readonly IntPtr NativeMethodInfoPtr_GetCompatibleDescriptor_Private_RenderTextureDescriptor_Int32_Int32_GraphicsFormat_Int32_0;

		// Token: 0x04001532 RID: 5426
		private static readonly IntPtr NativeMethodInfoPtr_RequireSRGBConversionBlitToBackBuffer_Private_Boolean_CameraData_0;

		// Token: 0x04001533 RID: 5427
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Private_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_0;

		// Token: 0x04001534 RID: 5428
		private static readonly IntPtr NativeMethodInfoPtr_DrawFullscreenMesh_Private_Void_CommandBuffer_Material_Int32_0;

		// Token: 0x04001535 RID: 5429
		private static readonly IntPtr NativeMethodInfoPtr_Render_Private_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x04001536 RID: 5430
		private static readonly IntPtr NativeMethodInfoPtr_BlitDstDiscardContent_Private_BuiltinRenderTextureType_CommandBuffer_RenderTargetIdentifier_0;

		// Token: 0x04001537 RID: 5431
		private static readonly IntPtr NativeMethodInfoPtr_DoSubpixelMorphologicalAntialiasing_Private_Void_byref_CameraData_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x04001538 RID: 5432
		private static readonly IntPtr NativeMethodInfoPtr_DoDepthOfField_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Rect_0;

		// Token: 0x04001539 RID: 5433
		private static readonly IntPtr NativeMethodInfoPtr_DoGaussianDepthOfField_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Rect_0;

		// Token: 0x0400153A RID: 5434
		private static readonly IntPtr NativeMethodInfoPtr_PrepareBokehKernel_Private_Void_Single_Single_0;

		// Token: 0x0400153B RID: 5435
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxBokehRadiusInPixels_Private_Static_Single_Single_0;

		// Token: 0x0400153C RID: 5436
		private static readonly IntPtr NativeMethodInfoPtr_DoBokehDepthOfField_Private_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Rect_0;

		// Token: 0x0400153D RID: 5437
		private static readonly IntPtr NativeMethodInfoPtr_GetLensFlareLightAttenuation_Private_Static_Single_Light_Camera_Vector3_0;

		// Token: 0x0400153E RID: 5438
		private static readonly IntPtr NativeMethodInfoPtr_DoLensFlareDatadriven_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_Boolean_Single_Single_0;

		// Token: 0x0400153F RID: 5439
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMotionBlurMatrices_Private_Void_byref_Material_Camera_XRPass_0;

		// Token: 0x04001540 RID: 5440
		private static readonly IntPtr NativeMethodInfoPtr_DoMotionBlur_Private_Void_CameraData_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x04001541 RID: 5441
		private static readonly IntPtr NativeMethodInfoPtr_DoPaniniProjection_Private_Void_Camera_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x04001542 RID: 5442
		private static readonly IntPtr NativeMethodInfoPtr_CalcViewExtents_Private_Vector2_Camera_0;

		// Token: 0x04001543 RID: 5443
		private static readonly IntPtr NativeMethodInfoPtr_CalcCropExtents_Private_Vector2_Camera_Single_0;

		// Token: 0x04001544 RID: 5444
		private static readonly IntPtr NativeMethodInfoPtr_SetupBloom_Private_Void_CommandBuffer_RenderTargetIdentifier_Material_0;

		// Token: 0x04001545 RID: 5445
		private static readonly IntPtr NativeMethodInfoPtr_SetupLensDistortion_Private_Void_Material_Boolean_0;

		// Token: 0x04001546 RID: 5446
		private static readonly IntPtr NativeMethodInfoPtr_SetupChromaticAberration_Private_Void_Material_0;

		// Token: 0x04001547 RID: 5447
		private static readonly IntPtr NativeMethodInfoPtr_SetupVignette_Private_Void_Material_0;

		// Token: 0x04001548 RID: 5448
		private static readonly IntPtr NativeMethodInfoPtr_SetupColorGrading_Private_Void_CommandBuffer_byref_RenderingData_Material_0;

		// Token: 0x04001549 RID: 5449
		private static readonly IntPtr NativeMethodInfoPtr_SetupGrain_Private_Void_byref_CameraData_Material_0;

		// Token: 0x0400154A RID: 5450
		private static readonly IntPtr NativeMethodInfoPtr_SetupDithering_Private_Void_byref_CameraData_Material_0;

		// Token: 0x0400154B RID: 5451
		private static readonly IntPtr NativeMethodInfoPtr_RenderFinalPass_Private_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x0400154C RID: 5452
		private static readonly IntPtr NativeMethodInfoPtr__Render_g__GetSource_57_0_Private_RenderTargetIdentifier_byref_ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique_0;

		// Token: 0x0400154D RID: 5453
		private static readonly IntPtr NativeMethodInfoPtr__Render_g__GetDestination_57_1_Private_RenderTargetIdentifier_byref_ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique_0;

		// Token: 0x0400154E RID: 5454
		private static readonly IntPtr NativeMethodInfoPtr__Render_g__Swap_57_2_Private_Void_byref_ScriptableRenderer_byref_ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique_0;

		// Token: 0x020001C6 RID: 454
		public class MaterialLibrary : Object
		{
			// Token: 0x06001E74 RID: 7796 RVA: 0x00083FF8 File Offset: 0x000821F8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 745692, RefRangeEnd = 745693, XrefRangeStart = 745666, XrefRangeEnd = 745692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MaterialLibrary(PostProcessData data)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.MaterialLibrary.NativeMethodInfoPtr__ctor_Public_Void_PostProcessData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001E75 RID: 7797 RVA: 0x0008405C File Offset: 0x0008225C
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 745717, RefRangeEnd = 745729, XrefRangeStart = 745693, XrefRangeEnd = 745717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Material Load(Shader shader)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(shader);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.MaterialLibrary.NativeMethodInfoPtr_Load_Private_Material_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
				}
			}

			// Token: 0x06001E76 RID: 7798 RVA: 0x000840CC File Offset: 0x000822CC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 745744, RefRangeEnd = 745745, XrefRangeStart = 745729, XrefRangeEnd = 745744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Cleanup()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.MaterialLibrary.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E77 RID: 7799 RVA: 0x00084110 File Offset: 0x00082310
			// Note: this type is marked as 'beforefieldinit'.
			static MaterialLibrary()
			{
				Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "MaterialLibrary");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr);
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_stopNaN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "stopNaN");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_subpixelMorphologicalAntialiasing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "subpixelMorphologicalAntialiasing");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_gaussianDepthOfField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "gaussianDepthOfField");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_bokehDepthOfField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "bokehDepthOfField");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_cameraMotionBlur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "cameraMotionBlur");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_paniniProjection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "paniniProjection");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_bloom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "bloom");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_scalingSetup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "scalingSetup");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_easu = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "easu");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_uber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "uber");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_finalPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "finalPass");
				PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_lensFlareDataDriven = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, "lensFlareDataDriven");
				PostProcessPass.MaterialLibrary.NativeMethodInfoPtr__ctor_Public_Void_PostProcessData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, 100665906);
				PostProcessPass.MaterialLibrary.NativeMethodInfoPtr_Load_Private_Material_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, 100665907);
				PostProcessPass.MaterialLibrary.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass.MaterialLibrary>.NativeClassPtr, 100665908);
			}

			// Token: 0x06001E78 RID: 7800 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public MaterialLibrary(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000AFC RID: 2812
			// (get) Token: 0x06001E79 RID: 7801 RVA: 0x00084268 File Offset: 0x00082468
			// (set) Token: 0x06001E7A RID: 7802 RVA: 0x0008429C File Offset: 0x0008249C
			public unsafe Material stopNaN
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_stopNaN);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_stopNaN), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AFD RID: 2813
			// (get) Token: 0x06001E7B RID: 7803 RVA: 0x000842C4 File Offset: 0x000824C4
			// (set) Token: 0x06001E7C RID: 7804 RVA: 0x000842F8 File Offset: 0x000824F8
			public unsafe Material subpixelMorphologicalAntialiasing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_subpixelMorphologicalAntialiasing);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_subpixelMorphologicalAntialiasing), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AFE RID: 2814
			// (get) Token: 0x06001E7D RID: 7805 RVA: 0x00084320 File Offset: 0x00082520
			// (set) Token: 0x06001E7E RID: 7806 RVA: 0x00084354 File Offset: 0x00082554
			public unsafe Material gaussianDepthOfField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_gaussianDepthOfField);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_gaussianDepthOfField), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AFF RID: 2815
			// (get) Token: 0x06001E7F RID: 7807 RVA: 0x0008437C File Offset: 0x0008257C
			// (set) Token: 0x06001E80 RID: 7808 RVA: 0x000843B0 File Offset: 0x000825B0
			public unsafe Material bokehDepthOfField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_bokehDepthOfField);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_bokehDepthOfField), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B00 RID: 2816
			// (get) Token: 0x06001E81 RID: 7809 RVA: 0x000843D8 File Offset: 0x000825D8
			// (set) Token: 0x06001E82 RID: 7810 RVA: 0x0008440C File Offset: 0x0008260C
			public unsafe Material cameraMotionBlur
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_cameraMotionBlur);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_cameraMotionBlur), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B01 RID: 2817
			// (get) Token: 0x06001E83 RID: 7811 RVA: 0x00084434 File Offset: 0x00082634
			// (set) Token: 0x06001E84 RID: 7812 RVA: 0x00084468 File Offset: 0x00082668
			public unsafe Material paniniProjection
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_paniniProjection);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_paniniProjection), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B02 RID: 2818
			// (get) Token: 0x06001E85 RID: 7813 RVA: 0x00084490 File Offset: 0x00082690
			// (set) Token: 0x06001E86 RID: 7814 RVA: 0x000844C4 File Offset: 0x000826C4
			public unsafe Material bloom
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_bloom);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_bloom), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B03 RID: 2819
			// (get) Token: 0x06001E87 RID: 7815 RVA: 0x000844EC File Offset: 0x000826EC
			// (set) Token: 0x06001E88 RID: 7816 RVA: 0x00084520 File Offset: 0x00082720
			public unsafe Material scalingSetup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_scalingSetup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_scalingSetup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B04 RID: 2820
			// (get) Token: 0x06001E89 RID: 7817 RVA: 0x00084548 File Offset: 0x00082748
			// (set) Token: 0x06001E8A RID: 7818 RVA: 0x0008457C File Offset: 0x0008277C
			public unsafe Material easu
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_easu);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_easu), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B05 RID: 2821
			// (get) Token: 0x06001E8B RID: 7819 RVA: 0x000845A4 File Offset: 0x000827A4
			// (set) Token: 0x06001E8C RID: 7820 RVA: 0x000845D8 File Offset: 0x000827D8
			public unsafe Material uber
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_uber);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_uber), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B06 RID: 2822
			// (get) Token: 0x06001E8D RID: 7821 RVA: 0x00084600 File Offset: 0x00082800
			// (set) Token: 0x06001E8E RID: 7822 RVA: 0x00084634 File Offset: 0x00082834
			public unsafe Material finalPass
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_finalPass);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_finalPass), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B07 RID: 2823
			// (get) Token: 0x06001E8F RID: 7823 RVA: 0x0008465C File Offset: 0x0008285C
			// (set) Token: 0x06001E90 RID: 7824 RVA: 0x00084690 File Offset: 0x00082890
			public unsafe Material lensFlareDataDriven
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_lensFlareDataDriven);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.MaterialLibrary.NativeFieldInfoPtr_lensFlareDataDriven), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400154F RID: 5455
			private static readonly IntPtr NativeFieldInfoPtr_stopNaN;

			// Token: 0x04001550 RID: 5456
			private static readonly IntPtr NativeFieldInfoPtr_subpixelMorphologicalAntialiasing;

			// Token: 0x04001551 RID: 5457
			private static readonly IntPtr NativeFieldInfoPtr_gaussianDepthOfField;

			// Token: 0x04001552 RID: 5458
			private static readonly IntPtr NativeFieldInfoPtr_bokehDepthOfField;

			// Token: 0x04001553 RID: 5459
			private static readonly IntPtr NativeFieldInfoPtr_cameraMotionBlur;

			// Token: 0x04001554 RID: 5460
			private static readonly IntPtr NativeFieldInfoPtr_paniniProjection;

			// Token: 0x04001555 RID: 5461
			private static readonly IntPtr NativeFieldInfoPtr_bloom;

			// Token: 0x04001556 RID: 5462
			private static readonly IntPtr NativeFieldInfoPtr_scalingSetup;

			// Token: 0x04001557 RID: 5463
			private static readonly IntPtr NativeFieldInfoPtr_easu;

			// Token: 0x04001558 RID: 5464
			private static readonly IntPtr NativeFieldInfoPtr_uber;

			// Token: 0x04001559 RID: 5465
			private static readonly IntPtr NativeFieldInfoPtr_finalPass;

			// Token: 0x0400155A RID: 5466
			private static readonly IntPtr NativeFieldInfoPtr_lensFlareDataDriven;

			// Token: 0x0400155B RID: 5467
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PostProcessData_0;

			// Token: 0x0400155C RID: 5468
			private static readonly IntPtr NativeMethodInfoPtr_Load_Private_Material_Shader_0;

			// Token: 0x0400155D RID: 5469
			private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;
		}

		// Token: 0x020001C7 RID: 455
		public static class ShaderConstants : Object
		{
			// Token: 0x06001E91 RID: 7825 RVA: 0x000846B8 File Offset: 0x000828B8
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderConstants()
			{
				Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "ShaderConstants");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr);
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__TempTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_TempTarget");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__TempTarget2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_TempTarget2");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__StencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_StencilRef");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__StencilMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_StencilMask");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FullCoCTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FullCoCTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__HalfCoCTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_HalfCoCTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__DofTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_DofTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__CoCParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_CoCParams");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BokehKernel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_BokehKernel");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BokehConstants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_BokehConstants");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__PongTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_PongTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__PingTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_PingTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Metrics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Metrics");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__AreaTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_AreaTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__SearchTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_SearchTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__EdgeTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_EdgeTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BlendTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_BlendTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__ColorTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_ColorTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Params");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__SourceTexLowMip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_SourceTexLowMip");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Bloom_Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Bloom_Params");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Bloom_RGBM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Bloom_RGBM");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Bloom_Texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Bloom_Texture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__LensDirt_Texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_LensDirt_Texture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__LensDirt_Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_LensDirt_Params");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__LensDirt_Intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_LensDirt_Intensity");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Distortion_Params1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Distortion_Params1");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Distortion_Params2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Distortion_Params2");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Chroma_Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Chroma_Params");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Vignette_Params1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Vignette_Params1");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Vignette_Params2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Vignette_Params2");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Lut_Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_Lut_Params");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__UserLut_Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_UserLut_Params");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__InternalLut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_InternalLut");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__UserLut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_UserLut");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__DownSampleScaleFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_DownSampleScaleFactor");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareOcclusionTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareOcclusionTex");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareOcclusionIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareOcclusionIndex");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareTex");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareColorValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareColorValue");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareData0");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareData1");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareData2");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareData3");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareData4");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FlareData5");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FullscreenProjMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_FullscreenProjMat");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__ScalingSetupTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_ScalingSetupTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__UpscaledTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_UpscaledTexture");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BloomMipUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_BloomMipUp");
				PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BloomMipDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ShaderConstants>.NativeClassPtr, "_BloomMipDown");
			}

			// Token: 0x06001E92 RID: 7826 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderConstants(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B08 RID: 2824
			// (get) Token: 0x06001E93 RID: 7827 RVA: 0x00084AE0 File Offset: 0x00082CE0
			// (set) Token: 0x06001E94 RID: 7828 RVA: 0x00084AFE File Offset: 0x00082CFE
			public unsafe static int _TempTarget
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__TempTarget, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__TempTarget, (void*)(&value));
				}
			}

			// Token: 0x17000B09 RID: 2825
			// (get) Token: 0x06001E95 RID: 7829 RVA: 0x00084B10 File Offset: 0x00082D10
			// (set) Token: 0x06001E96 RID: 7830 RVA: 0x00084B2E File Offset: 0x00082D2E
			public unsafe static int _TempTarget2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__TempTarget2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__TempTarget2, (void*)(&value));
				}
			}

			// Token: 0x17000B0A RID: 2826
			// (get) Token: 0x06001E97 RID: 7831 RVA: 0x00084B40 File Offset: 0x00082D40
			// (set) Token: 0x06001E98 RID: 7832 RVA: 0x00084B5E File Offset: 0x00082D5E
			public unsafe static int _StencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__StencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__StencilRef, (void*)(&value));
				}
			}

			// Token: 0x17000B0B RID: 2827
			// (get) Token: 0x06001E99 RID: 7833 RVA: 0x00084B70 File Offset: 0x00082D70
			// (set) Token: 0x06001E9A RID: 7834 RVA: 0x00084B8E File Offset: 0x00082D8E
			public unsafe static int _StencilMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__StencilMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__StencilMask, (void*)(&value));
				}
			}

			// Token: 0x17000B0C RID: 2828
			// (get) Token: 0x06001E9B RID: 7835 RVA: 0x00084BA0 File Offset: 0x00082DA0
			// (set) Token: 0x06001E9C RID: 7836 RVA: 0x00084BBE File Offset: 0x00082DBE
			public unsafe static int _FullCoCTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FullCoCTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FullCoCTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B0D RID: 2829
			// (get) Token: 0x06001E9D RID: 7837 RVA: 0x00084BD0 File Offset: 0x00082DD0
			// (set) Token: 0x06001E9E RID: 7838 RVA: 0x00084BEE File Offset: 0x00082DEE
			public unsafe static int _HalfCoCTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__HalfCoCTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__HalfCoCTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B0E RID: 2830
			// (get) Token: 0x06001E9F RID: 7839 RVA: 0x00084C00 File Offset: 0x00082E00
			// (set) Token: 0x06001EA0 RID: 7840 RVA: 0x00084C1E File Offset: 0x00082E1E
			public unsafe static int _DofTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__DofTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__DofTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B0F RID: 2831
			// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x00084C30 File Offset: 0x00082E30
			// (set) Token: 0x06001EA2 RID: 7842 RVA: 0x00084C4E File Offset: 0x00082E4E
			public unsafe static int _CoCParams
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__CoCParams, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__CoCParams, (void*)(&value));
				}
			}

			// Token: 0x17000B10 RID: 2832
			// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x00084C60 File Offset: 0x00082E60
			// (set) Token: 0x06001EA4 RID: 7844 RVA: 0x00084C7E File Offset: 0x00082E7E
			public unsafe static int _BokehKernel
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BokehKernel, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BokehKernel, (void*)(&value));
				}
			}

			// Token: 0x17000B11 RID: 2833
			// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x00084C90 File Offset: 0x00082E90
			// (set) Token: 0x06001EA6 RID: 7846 RVA: 0x00084CAE File Offset: 0x00082EAE
			public unsafe static int _BokehConstants
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BokehConstants, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BokehConstants, (void*)(&value));
				}
			}

			// Token: 0x17000B12 RID: 2834
			// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x00084CC0 File Offset: 0x00082EC0
			// (set) Token: 0x06001EA8 RID: 7848 RVA: 0x00084CDE File Offset: 0x00082EDE
			public unsafe static int _PongTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__PongTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__PongTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B13 RID: 2835
			// (get) Token: 0x06001EA9 RID: 7849 RVA: 0x00084CF0 File Offset: 0x00082EF0
			// (set) Token: 0x06001EAA RID: 7850 RVA: 0x00084D0E File Offset: 0x00082F0E
			public unsafe static int _PingTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__PingTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__PingTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B14 RID: 2836
			// (get) Token: 0x06001EAB RID: 7851 RVA: 0x00084D20 File Offset: 0x00082F20
			// (set) Token: 0x06001EAC RID: 7852 RVA: 0x00084D3E File Offset: 0x00082F3E
			public unsafe static int _Metrics
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Metrics, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Metrics, (void*)(&value));
				}
			}

			// Token: 0x17000B15 RID: 2837
			// (get) Token: 0x06001EAD RID: 7853 RVA: 0x00084D50 File Offset: 0x00082F50
			// (set) Token: 0x06001EAE RID: 7854 RVA: 0x00084D6E File Offset: 0x00082F6E
			public unsafe static int _AreaTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__AreaTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__AreaTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B16 RID: 2838
			// (get) Token: 0x06001EAF RID: 7855 RVA: 0x00084D80 File Offset: 0x00082F80
			// (set) Token: 0x06001EB0 RID: 7856 RVA: 0x00084D9E File Offset: 0x00082F9E
			public unsafe static int _SearchTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__SearchTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__SearchTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B17 RID: 2839
			// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x00084DB0 File Offset: 0x00082FB0
			// (set) Token: 0x06001EB2 RID: 7858 RVA: 0x00084DCE File Offset: 0x00082FCE
			public unsafe static int _EdgeTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__EdgeTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__EdgeTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B18 RID: 2840
			// (get) Token: 0x06001EB3 RID: 7859 RVA: 0x00084DE0 File Offset: 0x00082FE0
			// (set) Token: 0x06001EB4 RID: 7860 RVA: 0x00084DFE File Offset: 0x00082FFE
			public unsafe static int _BlendTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BlendTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BlendTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B19 RID: 2841
			// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x00084E10 File Offset: 0x00083010
			// (set) Token: 0x06001EB6 RID: 7862 RVA: 0x00084E2E File Offset: 0x0008302E
			public unsafe static int _ColorTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__ColorTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__ColorTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B1A RID: 2842
			// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x00084E40 File Offset: 0x00083040
			// (set) Token: 0x06001EB8 RID: 7864 RVA: 0x00084E5E File Offset: 0x0008305E
			public unsafe static int _Params
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Params, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Params, (void*)(&value));
				}
			}

			// Token: 0x17000B1B RID: 2843
			// (get) Token: 0x06001EB9 RID: 7865 RVA: 0x00084E70 File Offset: 0x00083070
			// (set) Token: 0x06001EBA RID: 7866 RVA: 0x00084E8E File Offset: 0x0008308E
			public unsafe static int _SourceTexLowMip
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__SourceTexLowMip, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__SourceTexLowMip, (void*)(&value));
				}
			}

			// Token: 0x17000B1C RID: 2844
			// (get) Token: 0x06001EBB RID: 7867 RVA: 0x00084EA0 File Offset: 0x000830A0
			// (set) Token: 0x06001EBC RID: 7868 RVA: 0x00084EBE File Offset: 0x000830BE
			public unsafe static int _Bloom_Params
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Bloom_Params, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Bloom_Params, (void*)(&value));
				}
			}

			// Token: 0x17000B1D RID: 2845
			// (get) Token: 0x06001EBD RID: 7869 RVA: 0x00084ED0 File Offset: 0x000830D0
			// (set) Token: 0x06001EBE RID: 7870 RVA: 0x00084EEE File Offset: 0x000830EE
			public unsafe static int _Bloom_RGBM
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Bloom_RGBM, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Bloom_RGBM, (void*)(&value));
				}
			}

			// Token: 0x17000B1E RID: 2846
			// (get) Token: 0x06001EBF RID: 7871 RVA: 0x00084F00 File Offset: 0x00083100
			// (set) Token: 0x06001EC0 RID: 7872 RVA: 0x00084F1E File Offset: 0x0008311E
			public unsafe static int _Bloom_Texture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Bloom_Texture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Bloom_Texture, (void*)(&value));
				}
			}

			// Token: 0x17000B1F RID: 2847
			// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x00084F30 File Offset: 0x00083130
			// (set) Token: 0x06001EC2 RID: 7874 RVA: 0x00084F4E File Offset: 0x0008314E
			public unsafe static int _LensDirt_Texture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__LensDirt_Texture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__LensDirt_Texture, (void*)(&value));
				}
			}

			// Token: 0x17000B20 RID: 2848
			// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x00084F60 File Offset: 0x00083160
			// (set) Token: 0x06001EC4 RID: 7876 RVA: 0x00084F7E File Offset: 0x0008317E
			public unsafe static int _LensDirt_Params
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__LensDirt_Params, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__LensDirt_Params, (void*)(&value));
				}
			}

			// Token: 0x17000B21 RID: 2849
			// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x00084F90 File Offset: 0x00083190
			// (set) Token: 0x06001EC6 RID: 7878 RVA: 0x00084FAE File Offset: 0x000831AE
			public unsafe static int _LensDirt_Intensity
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__LensDirt_Intensity, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__LensDirt_Intensity, (void*)(&value));
				}
			}

			// Token: 0x17000B22 RID: 2850
			// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x00084FC0 File Offset: 0x000831C0
			// (set) Token: 0x06001EC8 RID: 7880 RVA: 0x00084FDE File Offset: 0x000831DE
			public unsafe static int _Distortion_Params1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Distortion_Params1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Distortion_Params1, (void*)(&value));
				}
			}

			// Token: 0x17000B23 RID: 2851
			// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x00084FF0 File Offset: 0x000831F0
			// (set) Token: 0x06001ECA RID: 7882 RVA: 0x0008500E File Offset: 0x0008320E
			public unsafe static int _Distortion_Params2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Distortion_Params2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Distortion_Params2, (void*)(&value));
				}
			}

			// Token: 0x17000B24 RID: 2852
			// (get) Token: 0x06001ECB RID: 7883 RVA: 0x00085020 File Offset: 0x00083220
			// (set) Token: 0x06001ECC RID: 7884 RVA: 0x0008503E File Offset: 0x0008323E
			public unsafe static int _Chroma_Params
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Chroma_Params, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Chroma_Params, (void*)(&value));
				}
			}

			// Token: 0x17000B25 RID: 2853
			// (get) Token: 0x06001ECD RID: 7885 RVA: 0x00085050 File Offset: 0x00083250
			// (set) Token: 0x06001ECE RID: 7886 RVA: 0x0008506E File Offset: 0x0008326E
			public unsafe static int _Vignette_Params1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Vignette_Params1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Vignette_Params1, (void*)(&value));
				}
			}

			// Token: 0x17000B26 RID: 2854
			// (get) Token: 0x06001ECF RID: 7887 RVA: 0x00085080 File Offset: 0x00083280
			// (set) Token: 0x06001ED0 RID: 7888 RVA: 0x0008509E File Offset: 0x0008329E
			public unsafe static int _Vignette_Params2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Vignette_Params2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Vignette_Params2, (void*)(&value));
				}
			}

			// Token: 0x17000B27 RID: 2855
			// (get) Token: 0x06001ED1 RID: 7889 RVA: 0x000850B0 File Offset: 0x000832B0
			// (set) Token: 0x06001ED2 RID: 7890 RVA: 0x000850CE File Offset: 0x000832CE
			public unsafe static int _Lut_Params
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Lut_Params, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__Lut_Params, (void*)(&value));
				}
			}

			// Token: 0x17000B28 RID: 2856
			// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x000850E0 File Offset: 0x000832E0
			// (set) Token: 0x06001ED4 RID: 7892 RVA: 0x000850FE File Offset: 0x000832FE
			public unsafe static int _UserLut_Params
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__UserLut_Params, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__UserLut_Params, (void*)(&value));
				}
			}

			// Token: 0x17000B29 RID: 2857
			// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x00085110 File Offset: 0x00083310
			// (set) Token: 0x06001ED6 RID: 7894 RVA: 0x0008512E File Offset: 0x0008332E
			public unsafe static int _InternalLut
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__InternalLut, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__InternalLut, (void*)(&value));
				}
			}

			// Token: 0x17000B2A RID: 2858
			// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x00085140 File Offset: 0x00083340
			// (set) Token: 0x06001ED8 RID: 7896 RVA: 0x0008515E File Offset: 0x0008335E
			public unsafe static int _UserLut
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__UserLut, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__UserLut, (void*)(&value));
				}
			}

			// Token: 0x17000B2B RID: 2859
			// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x00085170 File Offset: 0x00083370
			// (set) Token: 0x06001EDA RID: 7898 RVA: 0x0008518E File Offset: 0x0008338E
			public unsafe static int _DownSampleScaleFactor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__DownSampleScaleFactor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__DownSampleScaleFactor, (void*)(&value));
				}
			}

			// Token: 0x17000B2C RID: 2860
			// (get) Token: 0x06001EDB RID: 7899 RVA: 0x000851A0 File Offset: 0x000833A0
			// (set) Token: 0x06001EDC RID: 7900 RVA: 0x000851BE File Offset: 0x000833BE
			public unsafe static int _FlareOcclusionTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareOcclusionTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareOcclusionTex, (void*)(&value));
				}
			}

			// Token: 0x17000B2D RID: 2861
			// (get) Token: 0x06001EDD RID: 7901 RVA: 0x000851D0 File Offset: 0x000833D0
			// (set) Token: 0x06001EDE RID: 7902 RVA: 0x000851EE File Offset: 0x000833EE
			public unsafe static int _FlareOcclusionIndex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareOcclusionIndex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareOcclusionIndex, (void*)(&value));
				}
			}

			// Token: 0x17000B2E RID: 2862
			// (get) Token: 0x06001EDF RID: 7903 RVA: 0x00085200 File Offset: 0x00083400
			// (set) Token: 0x06001EE0 RID: 7904 RVA: 0x0008521E File Offset: 0x0008341E
			public unsafe static int _FlareTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareTex, (void*)(&value));
				}
			}

			// Token: 0x17000B2F RID: 2863
			// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x00085230 File Offset: 0x00083430
			// (set) Token: 0x06001EE2 RID: 7906 RVA: 0x0008524E File Offset: 0x0008344E
			public unsafe static int _FlareColorValue
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareColorValue, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareColorValue, (void*)(&value));
				}
			}

			// Token: 0x17000B30 RID: 2864
			// (get) Token: 0x06001EE3 RID: 7907 RVA: 0x00085260 File Offset: 0x00083460
			// (set) Token: 0x06001EE4 RID: 7908 RVA: 0x0008527E File Offset: 0x0008347E
			public unsafe static int _FlareData0
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData0, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData0, (void*)(&value));
				}
			}

			// Token: 0x17000B31 RID: 2865
			// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x00085290 File Offset: 0x00083490
			// (set) Token: 0x06001EE6 RID: 7910 RVA: 0x000852AE File Offset: 0x000834AE
			public unsafe static int _FlareData1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData1, (void*)(&value));
				}
			}

			// Token: 0x17000B32 RID: 2866
			// (get) Token: 0x06001EE7 RID: 7911 RVA: 0x000852C0 File Offset: 0x000834C0
			// (set) Token: 0x06001EE8 RID: 7912 RVA: 0x000852DE File Offset: 0x000834DE
			public unsafe static int _FlareData2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData2, (void*)(&value));
				}
			}

			// Token: 0x17000B33 RID: 2867
			// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x000852F0 File Offset: 0x000834F0
			// (set) Token: 0x06001EEA RID: 7914 RVA: 0x0008530E File Offset: 0x0008350E
			public unsafe static int _FlareData3
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData3, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData3, (void*)(&value));
				}
			}

			// Token: 0x17000B34 RID: 2868
			// (get) Token: 0x06001EEB RID: 7915 RVA: 0x00085320 File Offset: 0x00083520
			// (set) Token: 0x06001EEC RID: 7916 RVA: 0x0008533E File Offset: 0x0008353E
			public unsafe static int _FlareData4
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData4, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData4, (void*)(&value));
				}
			}

			// Token: 0x17000B35 RID: 2869
			// (get) Token: 0x06001EED RID: 7917 RVA: 0x00085350 File Offset: 0x00083550
			// (set) Token: 0x06001EEE RID: 7918 RVA: 0x0008536E File Offset: 0x0008356E
			public unsafe static int _FlareData5
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData5, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FlareData5, (void*)(&value));
				}
			}

			// Token: 0x17000B36 RID: 2870
			// (get) Token: 0x06001EEF RID: 7919 RVA: 0x00085380 File Offset: 0x00083580
			// (set) Token: 0x06001EF0 RID: 7920 RVA: 0x0008539E File Offset: 0x0008359E
			public unsafe static int _FullscreenProjMat
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FullscreenProjMat, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__FullscreenProjMat, (void*)(&value));
				}
			}

			// Token: 0x17000B37 RID: 2871
			// (get) Token: 0x06001EF1 RID: 7921 RVA: 0x000853B0 File Offset: 0x000835B0
			// (set) Token: 0x06001EF2 RID: 7922 RVA: 0x000853CE File Offset: 0x000835CE
			public unsafe static int _ScalingSetupTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__ScalingSetupTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__ScalingSetupTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B38 RID: 2872
			// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x000853E0 File Offset: 0x000835E0
			// (set) Token: 0x06001EF4 RID: 7924 RVA: 0x000853FE File Offset: 0x000835FE
			public unsafe static int _UpscaledTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__UpscaledTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__UpscaledTexture, (void*)(&value));
				}
			}

			// Token: 0x17000B39 RID: 2873
			// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x00085410 File Offset: 0x00083610
			// (set) Token: 0x06001EF6 RID: 7926 RVA: 0x0008543B File Offset: 0x0008363B
			public unsafe static Il2CppStructArray<int> _BloomMipUp
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BloomMipUp, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BloomMipUp, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B3A RID: 2874
			// (get) Token: 0x06001EF7 RID: 7927 RVA: 0x00085450 File Offset: 0x00083650
			// (set) Token: 0x06001EF8 RID: 7928 RVA: 0x0008547B File Offset: 0x0008367B
			public unsafe static Il2CppStructArray<int> _BloomMipDown
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BloomMipDown, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ShaderConstants.NativeFieldInfoPtr__BloomMipDown, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400155E RID: 5470
			private static readonly IntPtr NativeFieldInfoPtr__TempTarget;

			// Token: 0x0400155F RID: 5471
			private static readonly IntPtr NativeFieldInfoPtr__TempTarget2;

			// Token: 0x04001560 RID: 5472
			private static readonly IntPtr NativeFieldInfoPtr__StencilRef;

			// Token: 0x04001561 RID: 5473
			private static readonly IntPtr NativeFieldInfoPtr__StencilMask;

			// Token: 0x04001562 RID: 5474
			private static readonly IntPtr NativeFieldInfoPtr__FullCoCTexture;

			// Token: 0x04001563 RID: 5475
			private static readonly IntPtr NativeFieldInfoPtr__HalfCoCTexture;

			// Token: 0x04001564 RID: 5476
			private static readonly IntPtr NativeFieldInfoPtr__DofTexture;

			// Token: 0x04001565 RID: 5477
			private static readonly IntPtr NativeFieldInfoPtr__CoCParams;

			// Token: 0x04001566 RID: 5478
			private static readonly IntPtr NativeFieldInfoPtr__BokehKernel;

			// Token: 0x04001567 RID: 5479
			private static readonly IntPtr NativeFieldInfoPtr__BokehConstants;

			// Token: 0x04001568 RID: 5480
			private static readonly IntPtr NativeFieldInfoPtr__PongTexture;

			// Token: 0x04001569 RID: 5481
			private static readonly IntPtr NativeFieldInfoPtr__PingTexture;

			// Token: 0x0400156A RID: 5482
			private static readonly IntPtr NativeFieldInfoPtr__Metrics;

			// Token: 0x0400156B RID: 5483
			private static readonly IntPtr NativeFieldInfoPtr__AreaTexture;

			// Token: 0x0400156C RID: 5484
			private static readonly IntPtr NativeFieldInfoPtr__SearchTexture;

			// Token: 0x0400156D RID: 5485
			private static readonly IntPtr NativeFieldInfoPtr__EdgeTexture;

			// Token: 0x0400156E RID: 5486
			private static readonly IntPtr NativeFieldInfoPtr__BlendTexture;

			// Token: 0x0400156F RID: 5487
			private static readonly IntPtr NativeFieldInfoPtr__ColorTexture;

			// Token: 0x04001570 RID: 5488
			private static readonly IntPtr NativeFieldInfoPtr__Params;

			// Token: 0x04001571 RID: 5489
			private static readonly IntPtr NativeFieldInfoPtr__SourceTexLowMip;

			// Token: 0x04001572 RID: 5490
			private static readonly IntPtr NativeFieldInfoPtr__Bloom_Params;

			// Token: 0x04001573 RID: 5491
			private static readonly IntPtr NativeFieldInfoPtr__Bloom_RGBM;

			// Token: 0x04001574 RID: 5492
			private static readonly IntPtr NativeFieldInfoPtr__Bloom_Texture;

			// Token: 0x04001575 RID: 5493
			private static readonly IntPtr NativeFieldInfoPtr__LensDirt_Texture;

			// Token: 0x04001576 RID: 5494
			private static readonly IntPtr NativeFieldInfoPtr__LensDirt_Params;

			// Token: 0x04001577 RID: 5495
			private static readonly IntPtr NativeFieldInfoPtr__LensDirt_Intensity;

			// Token: 0x04001578 RID: 5496
			private static readonly IntPtr NativeFieldInfoPtr__Distortion_Params1;

			// Token: 0x04001579 RID: 5497
			private static readonly IntPtr NativeFieldInfoPtr__Distortion_Params2;

			// Token: 0x0400157A RID: 5498
			private static readonly IntPtr NativeFieldInfoPtr__Chroma_Params;

			// Token: 0x0400157B RID: 5499
			private static readonly IntPtr NativeFieldInfoPtr__Vignette_Params1;

			// Token: 0x0400157C RID: 5500
			private static readonly IntPtr NativeFieldInfoPtr__Vignette_Params2;

			// Token: 0x0400157D RID: 5501
			private static readonly IntPtr NativeFieldInfoPtr__Lut_Params;

			// Token: 0x0400157E RID: 5502
			private static readonly IntPtr NativeFieldInfoPtr__UserLut_Params;

			// Token: 0x0400157F RID: 5503
			private static readonly IntPtr NativeFieldInfoPtr__InternalLut;

			// Token: 0x04001580 RID: 5504
			private static readonly IntPtr NativeFieldInfoPtr__UserLut;

			// Token: 0x04001581 RID: 5505
			private static readonly IntPtr NativeFieldInfoPtr__DownSampleScaleFactor;

			// Token: 0x04001582 RID: 5506
			private static readonly IntPtr NativeFieldInfoPtr__FlareOcclusionTex;

			// Token: 0x04001583 RID: 5507
			private static readonly IntPtr NativeFieldInfoPtr__FlareOcclusionIndex;

			// Token: 0x04001584 RID: 5508
			private static readonly IntPtr NativeFieldInfoPtr__FlareTex;

			// Token: 0x04001585 RID: 5509
			private static readonly IntPtr NativeFieldInfoPtr__FlareColorValue;

			// Token: 0x04001586 RID: 5510
			private static readonly IntPtr NativeFieldInfoPtr__FlareData0;

			// Token: 0x04001587 RID: 5511
			private static readonly IntPtr NativeFieldInfoPtr__FlareData1;

			// Token: 0x04001588 RID: 5512
			private static readonly IntPtr NativeFieldInfoPtr__FlareData2;

			// Token: 0x04001589 RID: 5513
			private static readonly IntPtr NativeFieldInfoPtr__FlareData3;

			// Token: 0x0400158A RID: 5514
			private static readonly IntPtr NativeFieldInfoPtr__FlareData4;

			// Token: 0x0400158B RID: 5515
			private static readonly IntPtr NativeFieldInfoPtr__FlareData5;

			// Token: 0x0400158C RID: 5516
			private static readonly IntPtr NativeFieldInfoPtr__FullscreenProjMat;

			// Token: 0x0400158D RID: 5517
			private static readonly IntPtr NativeFieldInfoPtr__ScalingSetupTexture;

			// Token: 0x0400158E RID: 5518
			private static readonly IntPtr NativeFieldInfoPtr__UpscaledTexture;

			// Token: 0x0400158F RID: 5519
			private static readonly IntPtr NativeFieldInfoPtr__BloomMipUp;

			// Token: 0x04001590 RID: 5520
			private static readonly IntPtr NativeFieldInfoPtr__BloomMipDown;
		}

		// Token: 0x020001C8 RID: 456
		[ObfuscatedName("UnityEngine.Rendering.Universal.Internal.PostProcessPass/<>c__DisplayClass57_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique : ValueType
		{
			// Token: 0x06001EF9 RID: 7929 RVA: 0x00085490 File Offset: 0x00083690
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique()
			{
				Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "<>c__DisplayClass57_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr);
				PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr, "source");
				PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_field_Public_PostProcessPass_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr, "<>4__this");
				PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_destination = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr, "destination");
				PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_cmd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr, "cmd");
				PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_tempTargetUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr, "tempTargetUsed");
				PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_tempTarget2Used = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr, "tempTarget2Used");
				PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_amountOfPassesRemaining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr, "amountOfPassesRemaining");
			}

			// Token: 0x06001EFA RID: 7930 RVA: 0x0001105C File Offset: 0x0000F25C
			public ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001EFB RID: 7931 RVA: 0x00085547 File Offset: 0x00083747
			public ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique>.NativeClassPtr))
			{
			}

			// Token: 0x17000B3B RID: 2875
			// (get) Token: 0x06001EFC RID: 7932 RVA: 0x0008555C File Offset: 0x0008375C
			// (set) Token: 0x06001EFD RID: 7933 RVA: 0x00085584 File Offset: 0x00083784
			public unsafe RenderTargetIdentifier source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_source);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_source)) = value;
				}
			}

			// Token: 0x17000B3C RID: 2876
			// (get) Token: 0x06001EFE RID: 7934 RVA: 0x000855A8 File Offset: 0x000837A8
			// (set) Token: 0x06001EFF RID: 7935 RVA: 0x000855DC File Offset: 0x000837DC
			public unsafe PostProcessPass field_Public_PostProcessPass_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_field_Public_PostProcessPass_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessPass>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_field_Public_PostProcessPass_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B3D RID: 2877
			// (get) Token: 0x06001F00 RID: 7936 RVA: 0x00085604 File Offset: 0x00083804
			// (set) Token: 0x06001F01 RID: 7937 RVA: 0x0008562C File Offset: 0x0008382C
			public unsafe RenderTargetIdentifier destination
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_destination);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_destination)) = value;
				}
			}

			// Token: 0x17000B3E RID: 2878
			// (get) Token: 0x06001F02 RID: 7938 RVA: 0x00085650 File Offset: 0x00083850
			// (set) Token: 0x06001F03 RID: 7939 RVA: 0x00085684 File Offset: 0x00083884
			public unsafe CommandBuffer cmd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_cmd);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_cmd), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B3F RID: 2879
			// (get) Token: 0x06001F04 RID: 7940 RVA: 0x000856AC File Offset: 0x000838AC
			// (set) Token: 0x06001F05 RID: 7941 RVA: 0x000856D4 File Offset: 0x000838D4
			public unsafe bool tempTargetUsed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_tempTargetUsed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_tempTargetUsed)) = value;
				}
			}

			// Token: 0x17000B40 RID: 2880
			// (get) Token: 0x06001F06 RID: 7942 RVA: 0x000856F8 File Offset: 0x000838F8
			// (set) Token: 0x06001F07 RID: 7943 RVA: 0x00085720 File Offset: 0x00083920
			public unsafe bool tempTarget2Used
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_tempTarget2Used);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_tempTarget2Used)) = value;
				}
			}

			// Token: 0x17000B41 RID: 2881
			// (get) Token: 0x06001F08 RID: 7944 RVA: 0x00085744 File Offset: 0x00083944
			// (set) Token: 0x06001F09 RID: 7945 RVA: 0x0008576C File Offset: 0x0008396C
			public unsafe int amountOfPassesRemaining
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_amountOfPassesRemaining);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPass.ValueTypeCompilerGeneratedNPrivateSealedResoPodeReCocmBoteInUnique.NativeFieldInfoPtr_amountOfPassesRemaining)) = value;
				}
			}

			// Token: 0x04001591 RID: 5521
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x04001592 RID: 5522
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_PostProcessPass_0;

			// Token: 0x04001593 RID: 5523
			private static readonly IntPtr NativeFieldInfoPtr_destination;

			// Token: 0x04001594 RID: 5524
			private static readonly IntPtr NativeFieldInfoPtr_cmd;

			// Token: 0x04001595 RID: 5525
			private static readonly IntPtr NativeFieldInfoPtr_tempTargetUsed;

			// Token: 0x04001596 RID: 5526
			private static readonly IntPtr NativeFieldInfoPtr_tempTarget2Used;

			// Token: 0x04001597 RID: 5527
			private static readonly IntPtr NativeFieldInfoPtr_amountOfPassesRemaining;
		}

		// Token: 0x020001C9 RID: 457
		[ObfuscatedName("UnityEngine.Rendering.Universal.Internal.PostProcessPass/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique : Object
		{
			// Token: 0x06001F0A RID: 7946 RVA: 0x00085790 File Offset: 0x00083990
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F0B RID: 7947 RVA: 0x000857DC File Offset: 0x000839DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 745745, XrefRangeEnd = 745749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _DoLensFlareDatadriven_b__66_0(Light light, Camera cam, Vector3 wo)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeMethodInfoPtr__DoLensFlareDatadriven_b__66_0_Internal_Single_Light_Camera_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001F0C RID: 7948 RVA: 0x00085870 File Offset: 0x00083A70
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique()
			{
				Il2CppClassPointerStore<PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PostProcessPass>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique>.NativeClassPtr);
				PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique>.NativeClassPtr, "<>9");
				PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeFieldInfoPtr___9__66_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique>.NativeClassPtr, "<>9__66_0");
				PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique>.NativeClassPtr, 100665911);
				PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeMethodInfoPtr__DoLensFlareDatadriven_b__66_0_Internal_Single_Light_Camera_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique>.NativeClassPtr, 100665912);
			}

			// Token: 0x06001F0D RID: 7949 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B42 RID: 2882
			// (get) Token: 0x06001F0E RID: 7950 RVA: 0x000858EC File Offset: 0x00083AEC
			// (set) Token: 0x06001F0F RID: 7951 RVA: 0x00085917 File Offset: 0x00083B17
			public unsafe static PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B43 RID: 2883
			// (get) Token: 0x06001F10 RID: 7952 RVA: 0x0008592C File Offset: 0x00083B2C
			// (set) Token: 0x06001F11 RID: 7953 RVA: 0x00085957 File Offset: 0x00083B57
			public unsafe static Func<Light, Camera, Vector3, float> __9__66_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeFieldInfoPtr___9__66_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Light, Camera, Vector3, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessPass.ObjectCompilerGeneratedNPrivateSealedObFu4LiCaVeSiUnique.NativeFieldInfoPtr___9__66_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001598 RID: 5528
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001599 RID: 5529
			private static readonly IntPtr NativeFieldInfoPtr___9__66_0;

			// Token: 0x0400159A RID: 5530
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400159B RID: 5531
			private static readonly IntPtr NativeMethodInfoPtr__DoLensFlareDatadriven_b__66_0_Internal_Single_Light_Camera_Vector3_0;
		}
	}
}
