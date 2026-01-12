using System;
using System.Runtime.InteropServices;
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
	// Token: 0x020000DB RID: 219
	public class ScriptableRenderer : Object
	{
		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x0003D090 File Offset: 0x0003B290
		public unsafe RenderTargetIdentifier cameraDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_cameraDepth_Public_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0003D0E0 File Offset: 0x0003B2E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 731401, RefRangeEnd = 731403, XrefRangeStart = 731392, XrefRangeEnd = 731401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetNativeRenderPassFrameData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ResetNativeRenderPassFrameData_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0003D124 File Offset: 0x0003B324
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731485, RefRangeEnd = 731486, XrefRangeStart = 731403, XrefRangeEnd = 731485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupNativeRenderPassFrameData(CameraData cameraData, bool isRenderPassEnabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRenderPassEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetupNativeRenderPassFrameData_Internal_Void_CameraData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0003D198 File Offset: 0x0003B398
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 731497, RefRangeEnd = 731499, XrefRangeStart = 731486, XrefRangeEnd = 731497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFinalStoreActions(Il2CppStructArray<int> currentMergeablePasses, CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentMergeablePasses);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_UpdateFinalStoreActions_Internal_Void_Il2CppStructArray_1_Int32_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0003D210 File Offset: 0x0003B410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731499, XrefRangeEnd = 731581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNativeRenderPassMRTAttachmentList(ScriptableRenderPass renderPass, ref CameraData cameraData, bool needCustomCameraColorClear, ClearFlag clearFlag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needCustomCameraColorClear;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetNativeRenderPassMRTAttachmentList_Internal_Void_ScriptableRenderPass_byref_CameraData_Boolean_ClearFlag_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0003D2A8 File Offset: 0x0003B4A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731581, XrefRangeEnd = 731584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDepthOnlyRenderTexture(RenderTexture t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_IsDepthOnlyRenderTexture_Private_Boolean_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x0003D310 File Offset: 0x0003B510
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731676, RefRangeEnd = 731677, XrefRangeStart = 731584, XrefRangeEnd = 731676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNativeRenderPassAttachmentList(ScriptableRenderPass renderPass, ref CameraData cameraData, RenderTargetIdentifier passColorAttachment, RenderTargetIdentifier passDepthAttachment, ClearFlag finalClearFlag, Color finalClearColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passColorAttachment;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passDepthAttachment;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref finalClearFlag;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref finalClearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetNativeRenderPassAttachmentList_Internal_Void_ScriptableRenderPass_byref_CameraData_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0003D3D0 File Offset: 0x0003B5D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731697, RefRangeEnd = 731698, XrefRangeStart = 731677, XrefRangeEnd = 731697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureNativeRenderPass(CommandBuffer cmd, ScriptableRenderPass renderPass, CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ConfigureNativeRenderPass_Internal_Void_CommandBuffer_ScriptableRenderPass_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x0003D460 File Offset: 0x0003B660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731840, RefRangeEnd = 731841, XrefRangeStart = 731698, XrefRangeEnd = 731840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteNativeRenderPass(ScriptableRenderContext context, ScriptableRenderPass renderPass, CameraData cameraData, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ExecuteNativeRenderPass_Internal_Void_ScriptableRenderContext_ScriptableRenderPass_CameraData_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0003D504 File Offset: 0x0003B704
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 731859, RefRangeEnd = 731861, XrefRangeStart = 731841, XrefRangeEnd = 731859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupInputAttachmentIndices(ScriptableRenderPass pass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetupInputAttachmentIndices_Internal_Void_ScriptableRenderPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0003D560 File Offset: 0x0003B760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731861, XrefRangeEnd = 731865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupTransientInputAttachments(int attachmentCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attachmentCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetupTransientInputAttachments_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0003D5B4 File Offset: 0x0003B7B4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 731880, RefRangeEnd = 731885, XrefRangeStart = 731865, XrefRangeEnd = 731880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetSubPassAttachmentIndicesCount(ScriptableRenderPass pass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_GetSubPassAttachmentIndicesCount_Internal_Static_UInt32_ScriptableRenderPass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0003D60C File Offset: 0x0003B80C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731885, XrefRangeEnd = 731890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreAttachmentIndicesCompatible(ScriptableRenderPass lastSubPass, ScriptableRenderPass currentSubPass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lastSubPass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currentSubPass);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_AreAttachmentIndicesCompatible_Internal_Static_Boolean_ScriptableRenderPass_ScriptableRenderPass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0003D67C File Offset: 0x0003B87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731890, XrefRangeEnd = 731899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetValidColorAttachmentCount(Il2CppStructArray<AttachmentDescriptor> colorAttachments)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colorAttachments);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_GetValidColorAttachmentCount_Internal_Static_UInt32_Il2CppStructArray_1_AttachmentDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0003D6D4 File Offset: 0x0003B8D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731899, XrefRangeEnd = 731901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetValidInputAttachmentCount(ScriptableRenderPass renderPass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_GetValidInputAttachmentCount_Internal_Static_Int32_ScriptableRenderPass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0003D72C File Offset: 0x0003B92C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731906, RefRangeEnd = 731907, XrefRangeStart = 731901, XrefRangeEnd = 731906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindAttachmentDescriptorIndexInList(int attachmentIdx, AttachmentDescriptor attachmentDescriptor, Il2CppStructArray<AttachmentDescriptor> attachmentDescriptors)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attachmentIdx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attachmentDescriptor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attachmentDescriptors);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_FindAttachmentDescriptorIndexInList_Internal_Static_Int32_Int32_AttachmentDescriptor_Il2CppStructArray_1_AttachmentDescriptor_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0003D7AC File Offset: 0x0003B9AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 731910, RefRangeEnd = 731912, XrefRangeStart = 731907, XrefRangeEnd = 731910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindAttachmentDescriptorIndexInList(RenderTargetIdentifier target, Il2CppStructArray<AttachmentDescriptor> attachmentDescriptors)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref target;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attachmentDescriptors);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_FindAttachmentDescriptorIndexInList_Internal_Static_Int32_RenderTargetIdentifier_Il2CppStructArray_1_AttachmentDescriptor_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0003D818 File Offset: 0x0003BA18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731912, XrefRangeEnd = 731913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetValidPassIndexCount(Il2CppStructArray<int> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_GetValidPassIndexCount_Internal_Static_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0003D870 File Offset: 0x0003BA70
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 731913, RefRangeEnd = 731917, XrefRangeStart = 731913, XrefRangeEnd = 731913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PassHasInputAttachments(ScriptableRenderPass renderPass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_PassHasInputAttachments_Internal_Static_Boolean_ScriptableRenderPass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0003D8C8 File Offset: 0x0003BAC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731917, XrefRangeEnd = 731918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Hash128 CreateRenderPassHash(int width, int height, int depthID, int sample, uint hashIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sample;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_CreateRenderPassHash_Internal_Static_Hash128_Int32_Int32_Int32_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0003D968 File Offset: 0x0003BB68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731918, XrefRangeEnd = 731922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Hash128 CreateRenderPassHash(ScriptableRenderer.RenderPassDescriptor desc, uint hashIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref desc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_CreateRenderPassHash_Internal_Static_Hash128_RenderPassDescriptor_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0003D9D0 File Offset: 0x0003BBD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731922, XrefRangeEnd = 731925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptableRenderer.RenderPassDescriptor InitializeRenderPassDescriptor(CameraData cameraData, ScriptableRenderPass renderPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_InitializeRenderPassDescriptor_Private_RenderPassDescriptor_CameraData_ScriptableRenderPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0003DA54 File Offset: 0x0003BC54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 731938, RefRangeEnd = 731940, XrefRangeStart = 731925, XrefRangeEnd = 731938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetDefaultGraphicsFormat(CameraData cameraData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_GetDefaultGraphicsFormat_Private_Static_GraphicsFormat_CameraData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0003DAB4 File Offset: 0x0003BCB4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int SupportedCameraStackingTypes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderer.NativeMethodInfoPtr_SupportedCameraStackingTypes_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0003DB10 File Offset: 0x0003BD10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 731940, RefRangeEnd = 731942, XrefRangeStart = 731940, XrefRangeEnd = 731940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SupportsCameraStackingType(CameraRenderType cameraRenderType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cameraRenderType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SupportsCameraStackingType_Public_Boolean_CameraRenderType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0003DB74 File Offset: 0x0003BD74
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x0003DBCC File Offset: 0x0003BDCC
		public unsafe ProfilingSampler profilingExecute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_profilingExecute_Protected_get_ProfilingSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_set_profilingExecute_Protected_set_Void_ProfilingSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0003DC28 File Offset: 0x0003BE28
		public unsafe DebugHandler DebugHandler
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127531, RefRangeEnd = 127532, XrefRangeStart = 127531, XrefRangeEnd = 127532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_DebugHandler_Internal_get_DebugHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugHandler>(intPtr3) : null;
			}
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0003DC80 File Offset: 0x0003BE80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731967, RefRangeEnd = 731968, XrefRangeStart = 731942, XrefRangeEnd = 731967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetCameraMatrices(CommandBuffer cmd, ref CameraData cameraData, bool setInverseMatrices)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref setInverseMatrices;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetCameraMatrices_Public_Static_Void_CommandBuffer_byref_CameraData_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0003DCF8 File Offset: 0x0003BEF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 732028, RefRangeEnd = 732030, XrefRangeStart = 731968, XrefRangeEnd = 732028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPerCameraShaderVariables(CommandBuffer cmd, ref CameraData cameraData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetPerCameraShaderVariables_Private_Void_CommandBuffer_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0003DD6C File Offset: 0x0003BF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732030, XrefRangeEnd = 732051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPerCameraBillboardProperties(CommandBuffer cmd, ref CameraData cameraData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetPerCameraBillboardProperties_Private_Void_CommandBuffer_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0003DDE0 File Offset: 0x0003BFE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 732061, RefRangeEnd = 732063, XrefRangeStart = 732051, XrefRangeEnd = 732061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CalculateBillboardProperties([In] ref Matrix4x4 worldToCameraMatrix, out Vector3 billboardTangent, out Vector3 billboardNormal, out float cameraXZAngle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &worldToCameraMatrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &billboardTangent;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &billboardNormal;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cameraXZAngle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_CalculateBillboardProperties_Private_Static_Void_byref_Matrix4x4_byref_Vector3_byref_Vector3_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0003DE64 File Offset: 0x0003C064
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732083, RefRangeEnd = 732084, XrefRangeStart = 732063, XrefRangeEnd = 732083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPerCameraClippingPlaneProperties(CommandBuffer cmd, [In] ref CameraData cameraData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetPerCameraClippingPlaneProperties_Private_Void_CommandBuffer_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0003DED8 File Offset: 0x0003C0D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 732105, RefRangeEnd = 732107, XrefRangeStart = 732084, XrefRangeEnd = 732105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetShaderTimeValues(CommandBuffer cmd, float time, float deltaTime, float smoothDeltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref smoothDeltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetShaderTimeValues_Private_Void_CommandBuffer_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0003DF6C File Offset: 0x0003C16C
		public unsafe RenderTargetIdentifier cameraColorTarget
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 732113, RefRangeEnd = 732122, XrefRangeStart = 732107, XrefRangeEnd = 732113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_cameraColorTarget_Public_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0003DFBC File Offset: 0x0003C1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732122, XrefRangeEnd = 732123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual RenderTargetIdentifier GetCameraColorFrontBuffer(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderer.NativeMethodInfoPtr_GetCameraColorFrontBuffer_Internal_Virtual_New_RenderTargetIdentifier_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0003E030 File Offset: 0x0003C230
		public unsafe RenderTargetIdentifier cameraDepthTarget
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 732129, RefRangeEnd = 732131, XrefRangeStart = 732123, XrefRangeEnd = 732129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_cameraDepthTarget_Public_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0003E080 File Offset: 0x0003C280
		public unsafe List<ScriptableRendererFeature> rendererFeatures
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_rendererFeatures_Protected_get_List_1_ScriptableRendererFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ScriptableRendererFeature>>(intPtr3) : null;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0003E0D8 File Offset: 0x0003C2D8
		public unsafe List<ScriptableRenderPass> activeRenderPassQueue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_activeRenderPassQueue_Protected_get_List_1_ScriptableRenderPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ScriptableRenderPass>>(intPtr3) : null;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x0003E130 File Offset: 0x0003C330
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x0003E188 File Offset: 0x0003C388
		public unsafe ScriptableRenderer.RenderingFeatures supportedRenderingFeatures
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_supportedRenderingFeatures_Public_get_RenderingFeatures_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer.RenderingFeatures>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_set_supportedRenderingFeatures_Public_set_Void_RenderingFeatures_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0003E1E4 File Offset: 0x0003C3E4
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x0003E23C File Offset: 0x0003C43C
		public unsafe Il2CppStructArray<GraphicsDeviceType> unsupportedGraphicsDeviceTypes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_unsupportedGraphicsDeviceTypes_Public_get_Il2CppStructArray_1_GraphicsDeviceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GraphicsDeviceType>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_set_unsupportedGraphicsDeviceTypes_Public_set_Void_Il2CppStructArray_1_GraphicsDeviceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x0003E298 File Offset: 0x0003C498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732131, XrefRangeEnd = 732144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConfigureActiveTarget(RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorAttachment;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ConfigureActiveTarget_Internal_Static_Void_RenderTargetIdentifier_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0003E2F0 File Offset: 0x0003C4F0
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x0003E340 File Offset: 0x0003C540
		public unsafe bool useDepthPriming
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_useDepthPriming_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_set_useDepthPriming_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x0003E394 File Offset: 0x0003C594
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x0003E3E4 File Offset: 0x0003C5E4
		public unsafe bool stripShadowsOffVariants
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_stripShadowsOffVariants_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_set_stripShadowsOffVariants_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x0003E438 File Offset: 0x0003C638
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x0003E488 File Offset: 0x0003C688
		public unsafe bool stripAdditionalLightOffVariants
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_get_stripAdditionalLightOffVariants_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_set_stripAdditionalLightOffVariants_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0003E4DC File Offset: 0x0003C6DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 732300, RefRangeEnd = 732303, XrefRangeStart = 732144, XrefRangeEnd = 732300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptableRenderer(ScriptableRendererData data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr__ctor_Public_Void_ScriptableRendererData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0003E540 File Offset: 0x0003C740
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 732320, RefRangeEnd = 732323, XrefRangeStart = 732303, XrefRangeEnd = 732320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0003E584 File Offset: 0x0003C784
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732324, RefRangeEnd = 732325, XrefRangeStart = 732323, XrefRangeEnd = 732324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderer.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0003E5E4 File Offset: 0x0003C7E4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 732325, RefRangeEnd = 732333, XrefRangeStart = 732325, XrefRangeEnd = 732325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureCameraTarget(RenderTargetIdentifier colorTarget, RenderTargetIdentifier depthTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorTarget;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthTarget;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ConfigureCameraTarget_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0003E64C File Offset: 0x0003C84C
		[CallerCount(0)]
		public unsafe void ConfigureCameraTarget(RenderTargetIdentifier colorTarget, RenderTargetIdentifier depthTarget, RenderTargetIdentifier resolveTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorTarget;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthTarget;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolveTarget;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ConfigureCameraTarget_Internal_Void_RenderTargetIdentifier_RenderTargetIdentifier_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0003E6C8 File Offset: 0x0003C8C8
		[CallerCount(0)]
		public unsafe void ConfigureCameraColorTarget(RenderTargetIdentifier colorTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorTarget;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ConfigureCameraColorTarget_Internal_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0003E71C File Offset: 0x0003C91C
		[CallerCount(0)]
		public unsafe virtual void Setup(ScriptableRenderContext context, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderer.NativeMethodInfoPtr_Setup_Public_Abstract_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0003E794 File Offset: 0x0003C994
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderer.NativeMethodInfoPtr_SetupLights_Public_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0003E80C File Offset: 0x0003CA0C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cullingParameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderer.NativeMethodInfoPtr_SetupCullingParameters_Public_Virtual_New_Void_byref_ScriptableCullingParameters_byref_CameraData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0003E888 File Offset: 0x0003CA88
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FinishRendering(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderer.NativeMethodInfoPtr_FinishRendering_Public_Virtual_New_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0003E8EC File Offset: 0x0003CAEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732548, RefRangeEnd = 732549, XrefRangeStart = 732333, XrefRangeEnd = 732548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_Execute_Public_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0003E95C File Offset: 0x0003CB5C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 732552, RefRangeEnd = 732572, XrefRangeStart = 732549, XrefRangeEnd = 732552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnqueuePass(ScriptableRenderPass pass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_EnqueuePass_Public_Void_ScriptableRenderPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0003E9B8 File Offset: 0x0003CBB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732572, XrefRangeEnd = 732581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ClearFlag GetCameraClearFlag(ref CameraData cameraData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_GetCameraClearFlag_Protected_Static_ClearFlag_byref_CameraData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0003EA14 File Offset: 0x0003CC14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732588, RefRangeEnd = 732589, XrefRangeStart = 732581, XrefRangeEnd = 732588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPreCullRenderPasses([In] ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_OnPreCullRenderPasses_Internal_Void_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0003EA70 File Offset: 0x0003CC70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 732623, RefRangeEnd = 732625, XrefRangeStart = 732589, XrefRangeEnd = 732623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRenderPasses(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_AddRenderPasses_Protected_Void_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0003EACC File Offset: 0x0003CCCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732675, RefRangeEnd = 732676, XrefRangeStart = 732625, XrefRangeEnd = 732675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRenderingState(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ClearRenderingState_Private_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0003EB28 File Offset: 0x0003CD28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732694, RefRangeEnd = 732695, XrefRangeStart = 732676, XrefRangeEnd = 732694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(CameraRenderType cameraType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cameraType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_Clear_Internal_Void_CameraRenderType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0003EB7C File Offset: 0x0003CD7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 732705, RefRangeEnd = 732709, XrefRangeStart = 732695, XrefRangeEnd = 732705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteBlock(int blockIndex, [In] ref ScriptableRenderer.RenderBlocks renderBlocks, ScriptableRenderContext context, ref RenderingData renderingData, bool submit = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref blockIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderBlocks);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ExecuteBlock_Private_Void_Int32_byref_RenderBlocks_ScriptableRenderContext_byref_RenderingData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0003EC28 File Offset: 0x0003CE28
		[CallerCount(0)]
		public unsafe bool IsRenderPassEnabled(ScriptableRenderPass renderPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_IsRenderPassEnabled_Private_Boolean_ScriptableRenderPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0003EC90 File Offset: 0x0003CE90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732741, RefRangeEnd = 732742, XrefRangeStart = 732709, XrefRangeEnd = 732741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteRenderPass(ScriptableRenderContext context, ScriptableRenderPass renderPass, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_ExecuteRenderPass_Private_Void_ScriptableRenderContext_ScriptableRenderPass_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0003ED18 File Offset: 0x0003CF18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732810, RefRangeEnd = 732811, XrefRangeStart = 732742, XrefRangeEnd = 732810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderPassAttachments(CommandBuffer cmd, ScriptableRenderPass renderPass, ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetRenderPassAttachments_Private_Void_CommandBuffer_ScriptableRenderPass_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0003EDA4 File Offset: 0x0003CFA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732811, XrefRangeEnd = 732821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginXRRendering(CommandBuffer cmd, ScriptableRenderContext context, ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_BeginXRRendering_Private_Void_CommandBuffer_ScriptableRenderContext_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0003EE2C File Offset: 0x0003D02C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732821, XrefRangeEnd = 732831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndXRRendering(CommandBuffer cmd, ScriptableRenderContext context, ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_EndXRRendering_Private_Void_CommandBuffer_ScriptableRenderContext_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0003EEB4 File Offset: 0x0003D0B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 732856, RefRangeEnd = 732859, XrefRangeStart = 732831, XrefRangeEnd = 732856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorAttachment;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Internal_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0003EF4C File Offset: 0x0003D14C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732886, RefRangeEnd = 732887, XrefRangeStart = 732859, XrefRangeEnd = 732886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor, RenderBufferStoreAction colorStoreAction, RenderBufferStoreAction depthStoreAction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorAttachment;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Internal_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_RenderBufferStoreAction_RenderBufferStoreAction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0003F008 File Offset: 0x0003D208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732887, XrefRangeEnd = 732891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, ClearFlag clearFlags, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorAttachment;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Private_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0003F0B4 File Offset: 0x0003D2B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 732900, RefRangeEnd = 732902, XrefRangeStart = 732891, XrefRangeEnd = 732900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthAttachment, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlags, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorAttachment;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlags;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Private_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0003F198 File Offset: 0x0003D398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732902, XrefRangeEnd = 732913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(CommandBuffer cmd, Il2CppStructArray<RenderTargetIdentifier> colorAttachments, RenderTargetIdentifier depthAttachment, ClearFlag clearFlag, Color clearColor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorAttachments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearFlag;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Private_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0003F234 File Offset: 0x0003D434
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SwapColorBuffer(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderer.NativeMethodInfoPtr_SwapColorBuffer_Internal_Virtual_New_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0003F298 File Offset: 0x0003D498
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void EnableSwapBufferMSAA(bool enable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptableRenderer.NativeMethodInfoPtr_EnableSwapBufferMSAA_Internal_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0003F2F8 File Offset: 0x0003D4F8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawGizmos(ScriptableRenderContext context, Camera camera, GizmoSubset gizmoSubset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gizmoSubset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_DrawGizmos_Private_Void_ScriptableRenderContext_Camera_GizmoSubset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0003F378 File Offset: 0x0003D578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732913, XrefRangeEnd = 732917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawWireOverlay(ScriptableRenderContext context, Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_DrawWireOverlay_Private_Void_ScriptableRenderContext_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0003F3E4 File Offset: 0x0003D5E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732941, RefRangeEnd = 732942, XrefRangeStart = 732917, XrefRangeEnd = 732941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalStartRendering(ScriptableRenderContext context, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_InternalStartRendering_Private_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0003F454 File Offset: 0x0003D654
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 732972, RefRangeEnd = 732973, XrefRangeStart = 732942, XrefRangeEnd = 732972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalFinishRendering(ScriptableRenderContext context, bool resolveFinalTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolveFinalTarget;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_InternalFinishRendering_Private_Void_ScriptableRenderContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0003F4BC File Offset: 0x0003D6BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 732973, XrefRangeEnd = 732987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SortStable(List<ScriptableRenderPass> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.NativeMethodInfoPtr_SortStable_Internal_Static_Void_List_1_ScriptableRenderPass_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0003F508 File Offset: 0x0003D708
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptableRenderer()
		{
			Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ScriptableRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr);
			ScriptableRenderer.NativeFieldInfoPtr_kRenderPassMapSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "kRenderPassMapSize");
			ScriptableRenderer.NativeFieldInfoPtr_kRenderPassMaxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "kRenderPassMaxCount");
			ScriptableRenderer.NativeFieldInfoPtr_m_LastBeginSubpassPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_LastBeginSubpassPassIndex");
			ScriptableRenderer.NativeFieldInfoPtr_m_MergeableRenderPassesMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_MergeableRenderPassesMap");
			ScriptableRenderer.NativeFieldInfoPtr_m_MergeableRenderPassesMapArrays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_MergeableRenderPassesMapArrays");
			ScriptableRenderer.NativeFieldInfoPtr_m_PassIndexToPassHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_PassIndexToPassHash");
			ScriptableRenderer.NativeFieldInfoPtr_m_RenderPassesAttachmentCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_RenderPassesAttachmentCount");
			ScriptableRenderer.NativeFieldInfoPtr_m_ActiveColorAttachmentDescriptors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_ActiveColorAttachmentDescriptors");
			ScriptableRenderer.NativeFieldInfoPtr_m_ActiveDepthAttachmentDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_ActiveDepthAttachmentDescriptor");
			ScriptableRenderer.NativeFieldInfoPtr_m_IsActiveColorAttachmentTransient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_IsActiveColorAttachmentTransient");
			ScriptableRenderer.NativeFieldInfoPtr_m_FinalColorStoreAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_FinalColorStoreAction");
			ScriptableRenderer.NativeFieldInfoPtr_m_FinalDepthStoreAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_FinalDepthStoreAction");
			ScriptableRenderer.NativeFieldInfoPtr_field_Private_ProfilingSampler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "<profilingExecute>k__BackingField");
			ScriptableRenderer.NativeFieldInfoPtr_field_Private_DebugHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "<DebugHandler>k__BackingField");
			ScriptableRenderer.NativeFieldInfoPtr_current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "current");
			ScriptableRenderer.NativeFieldInfoPtr_field_Private_RenderingFeatures_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "<supportedRenderingFeatures>k__BackingField");
			ScriptableRenderer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsDeviceType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "<unsupportedGraphicsDeviceTypes>k__BackingField");
			ScriptableRenderer.NativeFieldInfoPtr_m_StoreActionsOptimizationSetting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_StoreActionsOptimizationSetting");
			ScriptableRenderer.NativeFieldInfoPtr_m_UseOptimizedStoreActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_UseOptimizedStoreActions");
			ScriptableRenderer.NativeFieldInfoPtr_k_RenderPassBlockCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "k_RenderPassBlockCount");
			ScriptableRenderer.NativeFieldInfoPtr_m_ActiveRenderPassQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_ActiveRenderPassQueue");
			ScriptableRenderer.NativeFieldInfoPtr_m_RendererFeatures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_RendererFeatures");
			ScriptableRenderer.NativeFieldInfoPtr_m_CameraColorTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_CameraColorTarget");
			ScriptableRenderer.NativeFieldInfoPtr_m_CameraDepthTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_CameraDepthTarget");
			ScriptableRenderer.NativeFieldInfoPtr_m_CameraResolveTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_CameraResolveTarget");
			ScriptableRenderer.NativeFieldInfoPtr_m_FirstTimeCameraColorTargetIsBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_FirstTimeCameraColorTargetIsBound");
			ScriptableRenderer.NativeFieldInfoPtr_m_FirstTimeCameraDepthTargetIsBound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_FirstTimeCameraDepthTargetIsBound");
			ScriptableRenderer.NativeFieldInfoPtr_m_IsPipelineExecuting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_IsPipelineExecuting");
			ScriptableRenderer.NativeFieldInfoPtr_isCameraColorTargetValid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "isCameraColorTargetValid");
			ScriptableRenderer.NativeFieldInfoPtr_disableNativeRenderPassInFeatures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "disableNativeRenderPassInFeatures");
			ScriptableRenderer.NativeFieldInfoPtr_useRenderPassEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "useRenderPassEnabled");
			ScriptableRenderer.NativeFieldInfoPtr_m_ActiveColorAttachments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_ActiveColorAttachments");
			ScriptableRenderer.NativeFieldInfoPtr_m_ActiveDepthAttachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_ActiveDepthAttachment");
			ScriptableRenderer.NativeFieldInfoPtr_m_ActiveColorStoreActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_ActiveColorStoreActions");
			ScriptableRenderer.NativeFieldInfoPtr_m_ActiveDepthStoreAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_ActiveDepthStoreAction");
			ScriptableRenderer.NativeFieldInfoPtr_m_TrimmedColorAttachmentCopies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "m_TrimmedColorAttachmentCopies");
			ScriptableRenderer.NativeFieldInfoPtr_s_Planes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "s_Planes");
			ScriptableRenderer.NativeFieldInfoPtr_s_VectorPlanes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "s_VectorPlanes");
			ScriptableRenderer.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "<useDepthPriming>k__BackingField");
			ScriptableRenderer.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "<stripShadowsOffVariants>k__BackingField");
			ScriptableRenderer.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "<stripAdditionalLightOffVariants>k__BackingField");
			ScriptableRenderer.NativeMethodInfoPtr_get_cameraDepth_Public_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664621);
			ScriptableRenderer.NativeMethodInfoPtr_ResetNativeRenderPassFrameData_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664622);
			ScriptableRenderer.NativeMethodInfoPtr_SetupNativeRenderPassFrameData_Internal_Void_CameraData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664623);
			ScriptableRenderer.NativeMethodInfoPtr_UpdateFinalStoreActions_Internal_Void_Il2CppStructArray_1_Int32_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664624);
			ScriptableRenderer.NativeMethodInfoPtr_SetNativeRenderPassMRTAttachmentList_Internal_Void_ScriptableRenderPass_byref_CameraData_Boolean_ClearFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664625);
			ScriptableRenderer.NativeMethodInfoPtr_IsDepthOnlyRenderTexture_Private_Boolean_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664626);
			ScriptableRenderer.NativeMethodInfoPtr_SetNativeRenderPassAttachmentList_Internal_Void_ScriptableRenderPass_byref_CameraData_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664627);
			ScriptableRenderer.NativeMethodInfoPtr_ConfigureNativeRenderPass_Internal_Void_CommandBuffer_ScriptableRenderPass_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664628);
			ScriptableRenderer.NativeMethodInfoPtr_ExecuteNativeRenderPass_Internal_Void_ScriptableRenderContext_ScriptableRenderPass_CameraData_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664629);
			ScriptableRenderer.NativeMethodInfoPtr_SetupInputAttachmentIndices_Internal_Void_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664630);
			ScriptableRenderer.NativeMethodInfoPtr_SetupTransientInputAttachments_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664631);
			ScriptableRenderer.NativeMethodInfoPtr_GetSubPassAttachmentIndicesCount_Internal_Static_UInt32_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664632);
			ScriptableRenderer.NativeMethodInfoPtr_AreAttachmentIndicesCompatible_Internal_Static_Boolean_ScriptableRenderPass_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664633);
			ScriptableRenderer.NativeMethodInfoPtr_GetValidColorAttachmentCount_Internal_Static_UInt32_Il2CppStructArray_1_AttachmentDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664634);
			ScriptableRenderer.NativeMethodInfoPtr_GetValidInputAttachmentCount_Internal_Static_Int32_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664635);
			ScriptableRenderer.NativeMethodInfoPtr_FindAttachmentDescriptorIndexInList_Internal_Static_Int32_Int32_AttachmentDescriptor_Il2CppStructArray_1_AttachmentDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664636);
			ScriptableRenderer.NativeMethodInfoPtr_FindAttachmentDescriptorIndexInList_Internal_Static_Int32_RenderTargetIdentifier_Il2CppStructArray_1_AttachmentDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664637);
			ScriptableRenderer.NativeMethodInfoPtr_GetValidPassIndexCount_Internal_Static_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664638);
			ScriptableRenderer.NativeMethodInfoPtr_PassHasInputAttachments_Internal_Static_Boolean_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664639);
			ScriptableRenderer.NativeMethodInfoPtr_CreateRenderPassHash_Internal_Static_Hash128_Int32_Int32_Int32_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664640);
			ScriptableRenderer.NativeMethodInfoPtr_CreateRenderPassHash_Internal_Static_Hash128_RenderPassDescriptor_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664641);
			ScriptableRenderer.NativeMethodInfoPtr_InitializeRenderPassDescriptor_Private_RenderPassDescriptor_CameraData_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664642);
			ScriptableRenderer.NativeMethodInfoPtr_GetDefaultGraphicsFormat_Private_Static_GraphicsFormat_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664643);
			ScriptableRenderer.NativeMethodInfoPtr_SupportedCameraStackingTypes_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664644);
			ScriptableRenderer.NativeMethodInfoPtr_SupportsCameraStackingType_Public_Boolean_CameraRenderType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664645);
			ScriptableRenderer.NativeMethodInfoPtr_get_profilingExecute_Protected_get_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664646);
			ScriptableRenderer.NativeMethodInfoPtr_set_profilingExecute_Protected_set_Void_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664647);
			ScriptableRenderer.NativeMethodInfoPtr_get_DebugHandler_Internal_get_DebugHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664648);
			ScriptableRenderer.NativeMethodInfoPtr_SetCameraMatrices_Public_Static_Void_CommandBuffer_byref_CameraData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664649);
			ScriptableRenderer.NativeMethodInfoPtr_SetPerCameraShaderVariables_Private_Void_CommandBuffer_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664650);
			ScriptableRenderer.NativeMethodInfoPtr_SetPerCameraBillboardProperties_Private_Void_CommandBuffer_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664651);
			ScriptableRenderer.NativeMethodInfoPtr_CalculateBillboardProperties_Private_Static_Void_byref_Matrix4x4_byref_Vector3_byref_Vector3_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664652);
			ScriptableRenderer.NativeMethodInfoPtr_SetPerCameraClippingPlaneProperties_Private_Void_CommandBuffer_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664653);
			ScriptableRenderer.NativeMethodInfoPtr_SetShaderTimeValues_Private_Void_CommandBuffer_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664654);
			ScriptableRenderer.NativeMethodInfoPtr_get_cameraColorTarget_Public_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664655);
			ScriptableRenderer.NativeMethodInfoPtr_GetCameraColorFrontBuffer_Internal_Virtual_New_RenderTargetIdentifier_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664656);
			ScriptableRenderer.NativeMethodInfoPtr_get_cameraDepthTarget_Public_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664657);
			ScriptableRenderer.NativeMethodInfoPtr_get_rendererFeatures_Protected_get_List_1_ScriptableRendererFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664658);
			ScriptableRenderer.NativeMethodInfoPtr_get_activeRenderPassQueue_Protected_get_List_1_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664659);
			ScriptableRenderer.NativeMethodInfoPtr_get_supportedRenderingFeatures_Public_get_RenderingFeatures_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664660);
			ScriptableRenderer.NativeMethodInfoPtr_set_supportedRenderingFeatures_Public_set_Void_RenderingFeatures_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664661);
			ScriptableRenderer.NativeMethodInfoPtr_get_unsupportedGraphicsDeviceTypes_Public_get_Il2CppStructArray_1_GraphicsDeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664662);
			ScriptableRenderer.NativeMethodInfoPtr_set_unsupportedGraphicsDeviceTypes_Public_set_Void_Il2CppStructArray_1_GraphicsDeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664663);
			ScriptableRenderer.NativeMethodInfoPtr_ConfigureActiveTarget_Internal_Static_Void_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664664);
			ScriptableRenderer.NativeMethodInfoPtr_get_useDepthPriming_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664665);
			ScriptableRenderer.NativeMethodInfoPtr_set_useDepthPriming_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664666);
			ScriptableRenderer.NativeMethodInfoPtr_get_stripShadowsOffVariants_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664667);
			ScriptableRenderer.NativeMethodInfoPtr_set_stripShadowsOffVariants_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664668);
			ScriptableRenderer.NativeMethodInfoPtr_get_stripAdditionalLightOffVariants_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664669);
			ScriptableRenderer.NativeMethodInfoPtr_set_stripAdditionalLightOffVariants_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664670);
			ScriptableRenderer.NativeMethodInfoPtr__ctor_Public_Void_ScriptableRendererData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664671);
			ScriptableRenderer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664672);
			ScriptableRenderer.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664673);
			ScriptableRenderer.NativeMethodInfoPtr_ConfigureCameraTarget_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664674);
			ScriptableRenderer.NativeMethodInfoPtr_ConfigureCameraTarget_Internal_Void_RenderTargetIdentifier_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664675);
			ScriptableRenderer.NativeMethodInfoPtr_ConfigureCameraColorTarget_Internal_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664676);
			ScriptableRenderer.NativeMethodInfoPtr_Setup_Public_Abstract_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664677);
			ScriptableRenderer.NativeMethodInfoPtr_SetupLights_Public_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664678);
			ScriptableRenderer.NativeMethodInfoPtr_SetupCullingParameters_Public_Virtual_New_Void_byref_ScriptableCullingParameters_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664679);
			ScriptableRenderer.NativeMethodInfoPtr_FinishRendering_Public_Virtual_New_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664680);
			ScriptableRenderer.NativeMethodInfoPtr_Execute_Public_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664681);
			ScriptableRenderer.NativeMethodInfoPtr_EnqueuePass_Public_Void_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664682);
			ScriptableRenderer.NativeMethodInfoPtr_GetCameraClearFlag_Protected_Static_ClearFlag_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664683);
			ScriptableRenderer.NativeMethodInfoPtr_OnPreCullRenderPasses_Internal_Void_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664684);
			ScriptableRenderer.NativeMethodInfoPtr_AddRenderPasses_Protected_Void_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664685);
			ScriptableRenderer.NativeMethodInfoPtr_ClearRenderingState_Private_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664686);
			ScriptableRenderer.NativeMethodInfoPtr_Clear_Internal_Void_CameraRenderType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664687);
			ScriptableRenderer.NativeMethodInfoPtr_ExecuteBlock_Private_Void_Int32_byref_RenderBlocks_ScriptableRenderContext_byref_RenderingData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664688);
			ScriptableRenderer.NativeMethodInfoPtr_IsRenderPassEnabled_Private_Boolean_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664689);
			ScriptableRenderer.NativeMethodInfoPtr_ExecuteRenderPass_Private_Void_ScriptableRenderContext_ScriptableRenderPass_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664690);
			ScriptableRenderer.NativeMethodInfoPtr_SetRenderPassAttachments_Private_Void_CommandBuffer_ScriptableRenderPass_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664691);
			ScriptableRenderer.NativeMethodInfoPtr_BeginXRRendering_Private_Void_CommandBuffer_ScriptableRenderContext_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664692);
			ScriptableRenderer.NativeMethodInfoPtr_EndXRRendering_Private_Void_CommandBuffer_ScriptableRenderContext_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664693);
			ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Internal_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664694);
			ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Internal_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_RenderBufferStoreAction_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664695);
			ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Private_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664696);
			ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Private_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664697);
			ScriptableRenderer.NativeMethodInfoPtr_SetRenderTarget_Private_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664698);
			ScriptableRenderer.NativeMethodInfoPtr_SwapColorBuffer_Internal_Virtual_New_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664699);
			ScriptableRenderer.NativeMethodInfoPtr_EnableSwapBufferMSAA_Internal_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664700);
			ScriptableRenderer.NativeMethodInfoPtr_DrawGizmos_Private_Void_ScriptableRenderContext_Camera_GizmoSubset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664701);
			ScriptableRenderer.NativeMethodInfoPtr_DrawWireOverlay_Private_Void_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664702);
			ScriptableRenderer.NativeMethodInfoPtr_InternalStartRendering_Private_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664703);
			ScriptableRenderer.NativeMethodInfoPtr_InternalFinishRendering_Private_Void_ScriptableRenderContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664704);
			ScriptableRenderer.NativeMethodInfoPtr_SortStable_Internal_Static_Void_List_1_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, 100664705);
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ScriptableRenderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0003FF10 File Offset: 0x0003E110
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x0003FF2E File Offset: 0x0003E12E
		public unsafe static int kRenderPassMapSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_kRenderPassMapSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_kRenderPassMapSize, (void*)(&value));
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0003FF40 File Offset: 0x0003E140
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x0003FF5E File Offset: 0x0003E15E
		public unsafe static int kRenderPassMaxCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_kRenderPassMaxCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_kRenderPassMaxCount, (void*)(&value));
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x0003FF70 File Offset: 0x0003E170
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x0003FF98 File Offset: 0x0003E198
		public unsafe int m_LastBeginSubpassPassIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_LastBeginSubpassPassIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_LastBeginSubpassPassIndex)) = value;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x0003FFBC File Offset: 0x0003E1BC
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x0003FFF0 File Offset: 0x0003E1F0
		public unsafe Dictionary<Hash128, Il2CppStructArray<int>> m_MergeableRenderPassesMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_MergeableRenderPassesMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Hash128, Il2CppStructArray<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_MergeableRenderPassesMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00040018 File Offset: 0x0003E218
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x0004004C File Offset: 0x0003E24C
		public unsafe Il2CppReferenceArray<Il2CppStructArray<int>> m_MergeableRenderPassesMapArrays
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_MergeableRenderPassesMapArrays);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_MergeableRenderPassesMapArrays), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00040074 File Offset: 0x0003E274
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x000400A8 File Offset: 0x0003E2A8
		public unsafe Il2CppStructArray<Hash128> m_PassIndexToPassHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_PassIndexToPassHash);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Hash128>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_PassIndexToPassHash), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x000400D0 File Offset: 0x0003E2D0
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x00040104 File Offset: 0x0003E304
		public unsafe Dictionary<Hash128, int> m_RenderPassesAttachmentCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_RenderPassesAttachmentCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Hash128, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_RenderPassesAttachmentCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x0004012C File Offset: 0x0003E32C
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00040160 File Offset: 0x0003E360
		public unsafe Il2CppStructArray<AttachmentDescriptor> m_ActiveColorAttachmentDescriptors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveColorAttachmentDescriptors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<AttachmentDescriptor>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveColorAttachmentDescriptors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00040188 File Offset: 0x0003E388
		// (set) Token: 0x06000D91 RID: 3473 RVA: 0x000401B0 File Offset: 0x0003E3B0
		public unsafe AttachmentDescriptor m_ActiveDepthAttachmentDescriptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveDepthAttachmentDescriptor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveDepthAttachmentDescriptor)) = value;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x000401D4 File Offset: 0x0003E3D4
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x00040208 File Offset: 0x0003E408
		public unsafe Il2CppStructArray<bool> m_IsActiveColorAttachmentTransient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_IsActiveColorAttachmentTransient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_IsActiveColorAttachmentTransient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00040230 File Offset: 0x0003E430
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x00040264 File Offset: 0x0003E464
		public unsafe Il2CppStructArray<RenderBufferStoreAction> m_FinalColorStoreAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_FinalColorStoreAction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderBufferStoreAction>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_FinalColorStoreAction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0004028C File Offset: 0x0003E48C
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x000402B4 File Offset: 0x0003E4B4
		public unsafe RenderBufferStoreAction m_FinalDepthStoreAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_FinalDepthStoreAction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_FinalDepthStoreAction)) = value;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x000402D8 File Offset: 0x0003E4D8
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x0004030C File Offset: 0x0003E50C
		public unsafe ProfilingSampler field_Private_ProfilingSampler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_ProfilingSampler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_ProfilingSampler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x00040334 File Offset: 0x0003E534
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x00040368 File Offset: 0x0003E568
		public unsafe DebugHandler field_Private_DebugHandler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_DebugHandler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_DebugHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00040390 File Offset: 0x0003E590
		// (set) Token: 0x06000D9D RID: 3485 RVA: 0x000403BB File Offset: 0x0003E5BB
		public unsafe static ScriptableRenderer current
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_current, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_current, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x000403D0 File Offset: 0x0003E5D0
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x00040404 File Offset: 0x0003E604
		public unsafe ScriptableRenderer.RenderingFeatures field_Private_RenderingFeatures_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_RenderingFeatures_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer.RenderingFeatures>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_RenderingFeatures_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0004042C File Offset: 0x0003E62C
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x00040460 File Offset: 0x0003E660
		public unsafe Il2CppStructArray<GraphicsDeviceType> field_Private_Il2CppStructArray_1_GraphicsDeviceType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsDeviceType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GraphicsDeviceType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsDeviceType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x00040488 File Offset: 0x0003E688
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x000404B0 File Offset: 0x0003E6B0
		public unsafe StoreActionsOptimization m_StoreActionsOptimizationSetting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_StoreActionsOptimizationSetting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_StoreActionsOptimizationSetting)) = value;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x000404D4 File Offset: 0x0003E6D4
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x000404F2 File Offset: 0x0003E6F2
		public unsafe static bool m_UseOptimizedStoreActions
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_m_UseOptimizedStoreActions, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_m_UseOptimizedStoreActions, (void*)(&value));
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00040504 File Offset: 0x0003E704
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x00040522 File Offset: 0x0003E722
		public unsafe static int k_RenderPassBlockCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_k_RenderPassBlockCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_k_RenderPassBlockCount, (void*)(&value));
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00040534 File Offset: 0x0003E734
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x00040568 File Offset: 0x0003E768
		public unsafe List<ScriptableRenderPass> m_ActiveRenderPassQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveRenderPassQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScriptableRenderPass>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveRenderPassQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00040590 File Offset: 0x0003E790
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x000405C4 File Offset: 0x0003E7C4
		public unsafe List<ScriptableRendererFeature> m_RendererFeatures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_RendererFeatures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScriptableRendererFeature>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_RendererFeatures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x000405EC File Offset: 0x0003E7EC
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x00040614 File Offset: 0x0003E814
		public unsafe RenderTargetIdentifier m_CameraColorTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_CameraColorTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_CameraColorTarget)) = value;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00040638 File Offset: 0x0003E838
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x00040660 File Offset: 0x0003E860
		public unsafe RenderTargetIdentifier m_CameraDepthTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_CameraDepthTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_CameraDepthTarget)) = value;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x00040684 File Offset: 0x0003E884
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x000406AC File Offset: 0x0003E8AC
		public unsafe RenderTargetIdentifier m_CameraResolveTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_CameraResolveTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_CameraResolveTarget)) = value;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x000406D0 File Offset: 0x0003E8D0
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x000406F8 File Offset: 0x0003E8F8
		public unsafe bool m_FirstTimeCameraColorTargetIsBound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_FirstTimeCameraColorTargetIsBound);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_FirstTimeCameraColorTargetIsBound)) = value;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0004071C File Offset: 0x0003E91C
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x00040744 File Offset: 0x0003E944
		public unsafe bool m_FirstTimeCameraDepthTargetIsBound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_FirstTimeCameraDepthTargetIsBound);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_FirstTimeCameraDepthTargetIsBound)) = value;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00040768 File Offset: 0x0003E968
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x00040790 File Offset: 0x0003E990
		public unsafe bool m_IsPipelineExecuting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_IsPipelineExecuting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_m_IsPipelineExecuting)) = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x000407B4 File Offset: 0x0003E9B4
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x000407DC File Offset: 0x0003E9DC
		public unsafe bool isCameraColorTargetValid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_isCameraColorTargetValid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_isCameraColorTargetValid)) = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00040800 File Offset: 0x0003EA00
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x00040828 File Offset: 0x0003EA28
		public unsafe bool disableNativeRenderPassInFeatures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_disableNativeRenderPassInFeatures);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_disableNativeRenderPassInFeatures)) = value;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x0004084C File Offset: 0x0003EA4C
		// (set) Token: 0x06000DBD RID: 3517 RVA: 0x00040874 File Offset: 0x0003EA74
		public unsafe bool useRenderPassEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_useRenderPassEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_useRenderPassEnabled)) = value;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x00040898 File Offset: 0x0003EA98
		// (set) Token: 0x06000DBF RID: 3519 RVA: 0x000408C3 File Offset: 0x0003EAC3
		public unsafe static Il2CppStructArray<RenderTargetIdentifier> m_ActiveColorAttachments
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveColorAttachments, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveColorAttachments, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x000408D8 File Offset: 0x0003EAD8
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x000408F6 File Offset: 0x0003EAF6
		public unsafe static RenderTargetIdentifier m_ActiveDepthAttachment
		{
			get
			{
				RenderTargetIdentifier renderTargetIdentifier;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveDepthAttachment, (void*)(&renderTargetIdentifier));
				return renderTargetIdentifier;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveDepthAttachment, (void*)(&value));
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00040908 File Offset: 0x0003EB08
		// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x00040933 File Offset: 0x0003EB33
		public unsafe static Il2CppStructArray<RenderBufferStoreAction> m_ActiveColorStoreActions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveColorStoreActions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderBufferStoreAction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveColorStoreActions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00040948 File Offset: 0x0003EB48
		// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x00040966 File Offset: 0x0003EB66
		public unsafe static RenderBufferStoreAction m_ActiveDepthStoreAction
		{
			get
			{
				RenderBufferStoreAction renderBufferStoreAction;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveDepthStoreAction, (void*)(&renderBufferStoreAction));
				return renderBufferStoreAction;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_m_ActiveDepthStoreAction, (void*)(&value));
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x00040978 File Offset: 0x0003EB78
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x000409A3 File Offset: 0x0003EBA3
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<RenderTargetIdentifier>> m_TrimmedColorAttachmentCopies
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_m_TrimmedColorAttachmentCopies, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<RenderTargetIdentifier>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_m_TrimmedColorAttachmentCopies, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x000409B8 File Offset: 0x0003EBB8
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x000409E3 File Offset: 0x0003EBE3
		public unsafe static Il2CppStructArray<Plane> s_Planes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_s_Planes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Plane>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_s_Planes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x000409F8 File Offset: 0x0003EBF8
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x00040A23 File Offset: 0x0003EC23
		public unsafe static Il2CppStructArray<Vector4> s_VectorPlanes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.NativeFieldInfoPtr_s_VectorPlanes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.NativeFieldInfoPtr_s_VectorPlanes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x00040A38 File Offset: 0x0003EC38
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x00040A60 File Offset: 0x0003EC60
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00040A84 File Offset: 0x0003EC84
		// (set) Token: 0x06000DCF RID: 3535 RVA: 0x00040AAC File Offset: 0x0003ECAC
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x00040AD0 File Offset: 0x0003ECD0
		// (set) Token: 0x06000DD1 RID: 3537 RVA: 0x00040AF8 File Offset: 0x0003ECF8
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeFieldInfoPtr_kRenderPassMapSize;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeFieldInfoPtr_kRenderPassMaxCount;

		// Token: 0x0400098E RID: 2446
		private static readonly IntPtr NativeFieldInfoPtr_m_LastBeginSubpassPassIndex;

		// Token: 0x0400098F RID: 2447
		private static readonly IntPtr NativeFieldInfoPtr_m_MergeableRenderPassesMap;

		// Token: 0x04000990 RID: 2448
		private static readonly IntPtr NativeFieldInfoPtr_m_MergeableRenderPassesMapArrays;

		// Token: 0x04000991 RID: 2449
		private static readonly IntPtr NativeFieldInfoPtr_m_PassIndexToPassHash;

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderPassesAttachmentCount;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveColorAttachmentDescriptors;

		// Token: 0x04000994 RID: 2452
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveDepthAttachmentDescriptor;

		// Token: 0x04000995 RID: 2453
		private static readonly IntPtr NativeFieldInfoPtr_m_IsActiveColorAttachmentTransient;

		// Token: 0x04000996 RID: 2454
		private static readonly IntPtr NativeFieldInfoPtr_m_FinalColorStoreAction;

		// Token: 0x04000997 RID: 2455
		private static readonly IntPtr NativeFieldInfoPtr_m_FinalDepthStoreAction;

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ProfilingSampler_0;

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugHandler_0;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeFieldInfoPtr_current;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderingFeatures_0;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsDeviceType_0;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreActionsOptimizationSetting;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeFieldInfoPtr_m_UseOptimizedStoreActions;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeFieldInfoPtr_k_RenderPassBlockCount;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveRenderPassQueue;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererFeatures;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraColorTarget;

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraDepthTarget;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraResolveTarget;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstTimeCameraColorTargetIsBound;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstTimeCameraDepthTargetIsBound;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeFieldInfoPtr_m_IsPipelineExecuting;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeFieldInfoPtr_isCameraColorTargetValid;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeFieldInfoPtr_disableNativeRenderPassInFeatures;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeFieldInfoPtr_useRenderPassEnabled;

		// Token: 0x040009AB RID: 2475
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveColorAttachments;

		// Token: 0x040009AC RID: 2476
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveDepthAttachment;

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveColorStoreActions;

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveDepthStoreAction;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeFieldInfoPtr_m_TrimmedColorAttachmentCopies;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeFieldInfoPtr_s_Planes;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeFieldInfoPtr_s_VectorPlanes;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x040009B4 RID: 2484
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x040009B5 RID: 2485
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraDepth_Public_get_RenderTargetIdentifier_0;

		// Token: 0x040009B6 RID: 2486
		private static readonly IntPtr NativeMethodInfoPtr_ResetNativeRenderPassFrameData_Internal_Void_0;

		// Token: 0x040009B7 RID: 2487
		private static readonly IntPtr NativeMethodInfoPtr_SetupNativeRenderPassFrameData_Internal_Void_CameraData_Boolean_0;

		// Token: 0x040009B8 RID: 2488
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFinalStoreActions_Internal_Void_Il2CppStructArray_1_Int32_CameraData_0;

		// Token: 0x040009B9 RID: 2489
		private static readonly IntPtr NativeMethodInfoPtr_SetNativeRenderPassMRTAttachmentList_Internal_Void_ScriptableRenderPass_byref_CameraData_Boolean_ClearFlag_0;

		// Token: 0x040009BA RID: 2490
		private static readonly IntPtr NativeMethodInfoPtr_IsDepthOnlyRenderTexture_Private_Boolean_RenderTexture_0;

		// Token: 0x040009BB RID: 2491
		private static readonly IntPtr NativeMethodInfoPtr_SetNativeRenderPassAttachmentList_Internal_Void_ScriptableRenderPass_byref_CameraData_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0;

		// Token: 0x040009BC RID: 2492
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureNativeRenderPass_Internal_Void_CommandBuffer_ScriptableRenderPass_CameraData_0;

		// Token: 0x040009BD RID: 2493
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteNativeRenderPass_Internal_Void_ScriptableRenderContext_ScriptableRenderPass_CameraData_byref_RenderingData_0;

		// Token: 0x040009BE RID: 2494
		private static readonly IntPtr NativeMethodInfoPtr_SetupInputAttachmentIndices_Internal_Void_ScriptableRenderPass_0;

		// Token: 0x040009BF RID: 2495
		private static readonly IntPtr NativeMethodInfoPtr_SetupTransientInputAttachments_Internal_Void_Int32_0;

		// Token: 0x040009C0 RID: 2496
		private static readonly IntPtr NativeMethodInfoPtr_GetSubPassAttachmentIndicesCount_Internal_Static_UInt32_ScriptableRenderPass_0;

		// Token: 0x040009C1 RID: 2497
		private static readonly IntPtr NativeMethodInfoPtr_AreAttachmentIndicesCompatible_Internal_Static_Boolean_ScriptableRenderPass_ScriptableRenderPass_0;

		// Token: 0x040009C2 RID: 2498
		private static readonly IntPtr NativeMethodInfoPtr_GetValidColorAttachmentCount_Internal_Static_UInt32_Il2CppStructArray_1_AttachmentDescriptor_0;

		// Token: 0x040009C3 RID: 2499
		private static readonly IntPtr NativeMethodInfoPtr_GetValidInputAttachmentCount_Internal_Static_Int32_ScriptableRenderPass_0;

		// Token: 0x040009C4 RID: 2500
		private static readonly IntPtr NativeMethodInfoPtr_FindAttachmentDescriptorIndexInList_Internal_Static_Int32_Int32_AttachmentDescriptor_Il2CppStructArray_1_AttachmentDescriptor_0;

		// Token: 0x040009C5 RID: 2501
		private static readonly IntPtr NativeMethodInfoPtr_FindAttachmentDescriptorIndexInList_Internal_Static_Int32_RenderTargetIdentifier_Il2CppStructArray_1_AttachmentDescriptor_0;

		// Token: 0x040009C6 RID: 2502
		private static readonly IntPtr NativeMethodInfoPtr_GetValidPassIndexCount_Internal_Static_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x040009C7 RID: 2503
		private static readonly IntPtr NativeMethodInfoPtr_PassHasInputAttachments_Internal_Static_Boolean_ScriptableRenderPass_0;

		// Token: 0x040009C8 RID: 2504
		private static readonly IntPtr NativeMethodInfoPtr_CreateRenderPassHash_Internal_Static_Hash128_Int32_Int32_Int32_Int32_UInt32_0;

		// Token: 0x040009C9 RID: 2505
		private static readonly IntPtr NativeMethodInfoPtr_CreateRenderPassHash_Internal_Static_Hash128_RenderPassDescriptor_UInt32_0;

		// Token: 0x040009CA RID: 2506
		private static readonly IntPtr NativeMethodInfoPtr_InitializeRenderPassDescriptor_Private_RenderPassDescriptor_CameraData_ScriptableRenderPass_0;

		// Token: 0x040009CB RID: 2507
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultGraphicsFormat_Private_Static_GraphicsFormat_CameraData_0;

		// Token: 0x040009CC RID: 2508
		private static readonly IntPtr NativeMethodInfoPtr_SupportedCameraStackingTypes_Public_Virtual_New_Int32_0;

		// Token: 0x040009CD RID: 2509
		private static readonly IntPtr NativeMethodInfoPtr_SupportsCameraStackingType_Public_Boolean_CameraRenderType_0;

		// Token: 0x040009CE RID: 2510
		private static readonly IntPtr NativeMethodInfoPtr_get_profilingExecute_Protected_get_ProfilingSampler_0;

		// Token: 0x040009CF RID: 2511
		private static readonly IntPtr NativeMethodInfoPtr_set_profilingExecute_Protected_set_Void_ProfilingSampler_0;

		// Token: 0x040009D0 RID: 2512
		private static readonly IntPtr NativeMethodInfoPtr_get_DebugHandler_Internal_get_DebugHandler_0;

		// Token: 0x040009D1 RID: 2513
		private static readonly IntPtr NativeMethodInfoPtr_SetCameraMatrices_Public_Static_Void_CommandBuffer_byref_CameraData_Boolean_0;

		// Token: 0x040009D2 RID: 2514
		private static readonly IntPtr NativeMethodInfoPtr_SetPerCameraShaderVariables_Private_Void_CommandBuffer_byref_CameraData_0;

		// Token: 0x040009D3 RID: 2515
		private static readonly IntPtr NativeMethodInfoPtr_SetPerCameraBillboardProperties_Private_Void_CommandBuffer_byref_CameraData_0;

		// Token: 0x040009D4 RID: 2516
		private static readonly IntPtr NativeMethodInfoPtr_CalculateBillboardProperties_Private_Static_Void_byref_Matrix4x4_byref_Vector3_byref_Vector3_byref_Single_0;

		// Token: 0x040009D5 RID: 2517
		private static readonly IntPtr NativeMethodInfoPtr_SetPerCameraClippingPlaneProperties_Private_Void_CommandBuffer_byref_CameraData_0;

		// Token: 0x040009D6 RID: 2518
		private static readonly IntPtr NativeMethodInfoPtr_SetShaderTimeValues_Private_Void_CommandBuffer_Single_Single_Single_0;

		// Token: 0x040009D7 RID: 2519
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraColorTarget_Public_get_RenderTargetIdentifier_0;

		// Token: 0x040009D8 RID: 2520
		private static readonly IntPtr NativeMethodInfoPtr_GetCameraColorFrontBuffer_Internal_Virtual_New_RenderTargetIdentifier_CommandBuffer_0;

		// Token: 0x040009D9 RID: 2521
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraDepthTarget_Public_get_RenderTargetIdentifier_0;

		// Token: 0x040009DA RID: 2522
		private static readonly IntPtr NativeMethodInfoPtr_get_rendererFeatures_Protected_get_List_1_ScriptableRendererFeature_0;

		// Token: 0x040009DB RID: 2523
		private static readonly IntPtr NativeMethodInfoPtr_get_activeRenderPassQueue_Protected_get_List_1_ScriptableRenderPass_0;

		// Token: 0x040009DC RID: 2524
		private static readonly IntPtr NativeMethodInfoPtr_get_supportedRenderingFeatures_Public_get_RenderingFeatures_0;

		// Token: 0x040009DD RID: 2525
		private static readonly IntPtr NativeMethodInfoPtr_set_supportedRenderingFeatures_Public_set_Void_RenderingFeatures_0;

		// Token: 0x040009DE RID: 2526
		private static readonly IntPtr NativeMethodInfoPtr_get_unsupportedGraphicsDeviceTypes_Public_get_Il2CppStructArray_1_GraphicsDeviceType_0;

		// Token: 0x040009DF RID: 2527
		private static readonly IntPtr NativeMethodInfoPtr_set_unsupportedGraphicsDeviceTypes_Public_set_Void_Il2CppStructArray_1_GraphicsDeviceType_0;

		// Token: 0x040009E0 RID: 2528
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureActiveTarget_Internal_Static_Void_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x040009E1 RID: 2529
		private static readonly IntPtr NativeMethodInfoPtr_get_useDepthPriming_Internal_get_Boolean_0;

		// Token: 0x040009E2 RID: 2530
		private static readonly IntPtr NativeMethodInfoPtr_set_useDepthPriming_Internal_set_Void_Boolean_0;

		// Token: 0x040009E3 RID: 2531
		private static readonly IntPtr NativeMethodInfoPtr_get_stripShadowsOffVariants_Internal_get_Boolean_0;

		// Token: 0x040009E4 RID: 2532
		private static readonly IntPtr NativeMethodInfoPtr_set_stripShadowsOffVariants_Internal_set_Void_Boolean_0;

		// Token: 0x040009E5 RID: 2533
		private static readonly IntPtr NativeMethodInfoPtr_get_stripAdditionalLightOffVariants_Internal_get_Boolean_0;

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeMethodInfoPtr_set_stripAdditionalLightOffVariants_Internal_set_Void_Boolean_0;

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ScriptableRendererData_0;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureCameraTarget_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureCameraTarget_Internal_Void_RenderTargetIdentifier_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureCameraColorTarget_Internal_Void_RenderTargetIdentifier_0;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Abstract_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeMethodInfoPtr_SetupLights_Public_Virtual_New_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeMethodInfoPtr_SetupCullingParameters_Public_Virtual_New_Void_byref_ScriptableCullingParameters_byref_CameraData_0;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeMethodInfoPtr_FinishRendering_Public_Virtual_New_Void_CommandBuffer_0;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeMethodInfoPtr_EnqueuePass_Public_Void_ScriptableRenderPass_0;

		// Token: 0x040009F3 RID: 2547
		private static readonly IntPtr NativeMethodInfoPtr_GetCameraClearFlag_Protected_Static_ClearFlag_byref_CameraData_0;

		// Token: 0x040009F4 RID: 2548
		private static readonly IntPtr NativeMethodInfoPtr_OnPreCullRenderPasses_Internal_Void_byref_CameraData_0;

		// Token: 0x040009F5 RID: 2549
		private static readonly IntPtr NativeMethodInfoPtr_AddRenderPasses_Protected_Void_byref_RenderingData_0;

		// Token: 0x040009F6 RID: 2550
		private static readonly IntPtr NativeMethodInfoPtr_ClearRenderingState_Private_Void_CommandBuffer_0;

		// Token: 0x040009F7 RID: 2551
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_CameraRenderType_0;

		// Token: 0x040009F8 RID: 2552
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteBlock_Private_Void_Int32_byref_RenderBlocks_ScriptableRenderContext_byref_RenderingData_Boolean_0;

		// Token: 0x040009F9 RID: 2553
		private static readonly IntPtr NativeMethodInfoPtr_IsRenderPassEnabled_Private_Boolean_ScriptableRenderPass_0;

		// Token: 0x040009FA RID: 2554
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteRenderPass_Private_Void_ScriptableRenderContext_ScriptableRenderPass_byref_RenderingData_0;

		// Token: 0x040009FB RID: 2555
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderPassAttachments_Private_Void_CommandBuffer_ScriptableRenderPass_byref_CameraData_0;

		// Token: 0x040009FC RID: 2556
		private static readonly IntPtr NativeMethodInfoPtr_BeginXRRendering_Private_Void_CommandBuffer_ScriptableRenderContext_byref_CameraData_0;

		// Token: 0x040009FD RID: 2557
		private static readonly IntPtr NativeMethodInfoPtr_EndXRRendering_Private_Void_CommandBuffer_ScriptableRenderContext_byref_CameraData_0;

		// Token: 0x040009FE RID: 2558
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Internal_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0;

		// Token: 0x040009FF RID: 2559
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Internal_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_RenderBufferStoreAction_RenderBufferStoreAction_0;

		// Token: 0x04000A00 RID: 2560
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Private_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0;

		// Token: 0x04000A01 RID: 2561
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Private_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_ClearFlag_Color_0;

		// Token: 0x04000A02 RID: 2562
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Private_Static_Void_CommandBuffer_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_ClearFlag_Color_0;

		// Token: 0x04000A03 RID: 2563
		private static readonly IntPtr NativeMethodInfoPtr_SwapColorBuffer_Internal_Virtual_New_Void_CommandBuffer_0;

		// Token: 0x04000A04 RID: 2564
		private static readonly IntPtr NativeMethodInfoPtr_EnableSwapBufferMSAA_Internal_Virtual_New_Void_Boolean_0;

		// Token: 0x04000A05 RID: 2565
		private static readonly IntPtr NativeMethodInfoPtr_DrawGizmos_Private_Void_ScriptableRenderContext_Camera_GizmoSubset_0;

		// Token: 0x04000A06 RID: 2566
		private static readonly IntPtr NativeMethodInfoPtr_DrawWireOverlay_Private_Void_ScriptableRenderContext_Camera_0;

		// Token: 0x04000A07 RID: 2567
		private static readonly IntPtr NativeMethodInfoPtr_InternalStartRendering_Private_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x04000A08 RID: 2568
		private static readonly IntPtr NativeMethodInfoPtr_InternalFinishRendering_Private_Void_ScriptableRenderContext_Boolean_0;

		// Token: 0x04000A09 RID: 2569
		private static readonly IntPtr NativeMethodInfoPtr_SortStable_Internal_Static_Void_List_1_ScriptableRenderPass_0;

		// Token: 0x020000DC RID: 220
		public static class Profiling : Object
		{
			// Token: 0x06000DD2 RID: 3538 RVA: 0x00040B1C File Offset: 0x0003ED1C
			// Note: this type is marked as 'beforefieldinit'.
			static Profiling()
			{
				Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "Profiling");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr);
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_setMRTAttachmentsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "setMRTAttachmentsList");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_setAttachmentList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "setAttachmentList");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_configure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "configure");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_execute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "execute");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_setupFrameData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "setupFrameData");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_k_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "k_Name");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_setPerCameraShaderVariables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "setPerCameraShaderVariables");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_sortRenderPasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "sortRenderPasses");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_setupLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "setupLights");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_setupCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "setupCamera");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_addRenderPasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "addRenderPasses");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_clearRenderingState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "clearRenderingState");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_internalStartRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "internalStartRendering");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_internalFinishRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "internalFinishRendering");
				ScriptableRenderer.Profiling.NativeFieldInfoPtr_drawGizmos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "drawGizmos");
			}

			// Token: 0x06000DD3 RID: 3539 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public Profiling(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004D4 RID: 1236
			// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x00040C74 File Offset: 0x0003EE74
			// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x00040C9F File Offset: 0x0003EE9F
			public unsafe static ProfilingSampler setMRTAttachmentsList
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setMRTAttachmentsList, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setMRTAttachmentsList, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004D5 RID: 1237
			// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x00040CB4 File Offset: 0x0003EEB4
			// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x00040CDF File Offset: 0x0003EEDF
			public unsafe static ProfilingSampler setAttachmentList
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setAttachmentList, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setAttachmentList, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004D6 RID: 1238
			// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00040CF4 File Offset: 0x0003EEF4
			// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x00040D1F File Offset: 0x0003EF1F
			public unsafe static ProfilingSampler configure
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_configure, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_configure, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004D7 RID: 1239
			// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00040D34 File Offset: 0x0003EF34
			// (set) Token: 0x06000DDB RID: 3547 RVA: 0x00040D5F File Offset: 0x0003EF5F
			public unsafe static ProfilingSampler execute
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_execute, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_execute, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004D8 RID: 1240
			// (get) Token: 0x06000DDC RID: 3548 RVA: 0x00040D74 File Offset: 0x0003EF74
			// (set) Token: 0x06000DDD RID: 3549 RVA: 0x00040D9F File Offset: 0x0003EF9F
			public unsafe static ProfilingSampler setupFrameData
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setupFrameData, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setupFrameData, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004D9 RID: 1241
			// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00040DB4 File Offset: 0x0003EFB4
			// (set) Token: 0x06000DDF RID: 3551 RVA: 0x00040DD4 File Offset: 0x0003EFD4
			public unsafe static string k_Name
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_k_Name, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_k_Name, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170004DA RID: 1242
			// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x00040DEC File Offset: 0x0003EFEC
			// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x00040E17 File Offset: 0x0003F017
			public unsafe static ProfilingSampler setPerCameraShaderVariables
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setPerCameraShaderVariables, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setPerCameraShaderVariables, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004DB RID: 1243
			// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x00040E2C File Offset: 0x0003F02C
			// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x00040E57 File Offset: 0x0003F057
			public unsafe static ProfilingSampler sortRenderPasses
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_sortRenderPasses, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_sortRenderPasses, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004DC RID: 1244
			// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x00040E6C File Offset: 0x0003F06C
			// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x00040E97 File Offset: 0x0003F097
			public unsafe static ProfilingSampler setupLights
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setupLights, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setupLights, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004DD RID: 1245
			// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x00040EAC File Offset: 0x0003F0AC
			// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x00040ED7 File Offset: 0x0003F0D7
			public unsafe static ProfilingSampler setupCamera
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setupCamera, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_setupCamera, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004DE RID: 1246
			// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00040EEC File Offset: 0x0003F0EC
			// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x00040F17 File Offset: 0x0003F117
			public unsafe static ProfilingSampler addRenderPasses
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_addRenderPasses, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_addRenderPasses, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004DF RID: 1247
			// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00040F2C File Offset: 0x0003F12C
			// (set) Token: 0x06000DEB RID: 3563 RVA: 0x00040F57 File Offset: 0x0003F157
			public unsafe static ProfilingSampler clearRenderingState
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_clearRenderingState, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_clearRenderingState, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004E0 RID: 1248
			// (get) Token: 0x06000DEC RID: 3564 RVA: 0x00040F6C File Offset: 0x0003F16C
			// (set) Token: 0x06000DED RID: 3565 RVA: 0x00040F97 File Offset: 0x0003F197
			public unsafe static ProfilingSampler internalStartRendering
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_internalStartRendering, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_internalStartRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004E1 RID: 1249
			// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00040FAC File Offset: 0x0003F1AC
			// (set) Token: 0x06000DEF RID: 3567 RVA: 0x00040FD7 File Offset: 0x0003F1D7
			public unsafe static ProfilingSampler internalFinishRendering
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_internalFinishRendering, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_internalFinishRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004E2 RID: 1250
			// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x00040FEC File Offset: 0x0003F1EC
			// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x00041017 File Offset: 0x0003F217
			public unsafe static ProfilingSampler drawGizmos
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_drawGizmos, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.NativeFieldInfoPtr_drawGizmos, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A0A RID: 2570
			private static readonly IntPtr NativeFieldInfoPtr_setMRTAttachmentsList;

			// Token: 0x04000A0B RID: 2571
			private static readonly IntPtr NativeFieldInfoPtr_setAttachmentList;

			// Token: 0x04000A0C RID: 2572
			private static readonly IntPtr NativeFieldInfoPtr_configure;

			// Token: 0x04000A0D RID: 2573
			private static readonly IntPtr NativeFieldInfoPtr_execute;

			// Token: 0x04000A0E RID: 2574
			private static readonly IntPtr NativeFieldInfoPtr_setupFrameData;

			// Token: 0x04000A0F RID: 2575
			private static readonly IntPtr NativeFieldInfoPtr_k_Name;

			// Token: 0x04000A10 RID: 2576
			private static readonly IntPtr NativeFieldInfoPtr_setPerCameraShaderVariables;

			// Token: 0x04000A11 RID: 2577
			private static readonly IntPtr NativeFieldInfoPtr_sortRenderPasses;

			// Token: 0x04000A12 RID: 2578
			private static readonly IntPtr NativeFieldInfoPtr_setupLights;

			// Token: 0x04000A13 RID: 2579
			private static readonly IntPtr NativeFieldInfoPtr_setupCamera;

			// Token: 0x04000A14 RID: 2580
			private static readonly IntPtr NativeFieldInfoPtr_addRenderPasses;

			// Token: 0x04000A15 RID: 2581
			private static readonly IntPtr NativeFieldInfoPtr_clearRenderingState;

			// Token: 0x04000A16 RID: 2582
			private static readonly IntPtr NativeFieldInfoPtr_internalStartRendering;

			// Token: 0x04000A17 RID: 2583
			private static readonly IntPtr NativeFieldInfoPtr_internalFinishRendering;

			// Token: 0x04000A18 RID: 2584
			private static readonly IntPtr NativeFieldInfoPtr_drawGizmos;

			// Token: 0x020000DD RID: 221
			public static class RenderBlock : Object
			{
				// Token: 0x06000DF2 RID: 3570 RVA: 0x0004102C File Offset: 0x0003F22C
				// Note: this type is marked as 'beforefieldinit'.
				static RenderBlock()
				{
					Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderBlock>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "RenderBlock");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderBlock>.NativeClassPtr);
					ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_k_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderBlock>.NativeClassPtr, "k_Name");
					ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_beforeRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderBlock>.NativeClassPtr, "beforeRendering");
					ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_mainRenderingOpaque = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderBlock>.NativeClassPtr, "mainRenderingOpaque");
					ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_mainRenderingTransparent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderBlock>.NativeClassPtr, "mainRenderingTransparent");
					ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_afterRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderBlock>.NativeClassPtr, "afterRendering");
				}

				// Token: 0x06000DF3 RID: 3571 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public RenderBlock(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170004E3 RID: 1251
				// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x000410BC File Offset: 0x0003F2BC
				// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x000410DC File Offset: 0x0003F2DC
				public unsafe static string k_Name
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_k_Name, (void*)(&intPtr));
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_k_Name, IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x170004E4 RID: 1252
				// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x000410F4 File Offset: 0x0003F2F4
				// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x0004111F File Offset: 0x0003F31F
				public unsafe static ProfilingSampler beforeRendering
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_beforeRendering, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_beforeRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170004E5 RID: 1253
				// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00041134 File Offset: 0x0003F334
				// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0004115F File Offset: 0x0003F35F
				public unsafe static ProfilingSampler mainRenderingOpaque
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_mainRenderingOpaque, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_mainRenderingOpaque, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170004E6 RID: 1254
				// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00041174 File Offset: 0x0003F374
				// (set) Token: 0x06000DFB RID: 3579 RVA: 0x0004119F File Offset: 0x0003F39F
				public unsafe static ProfilingSampler mainRenderingTransparent
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_mainRenderingTransparent, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_mainRenderingTransparent, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170004E7 RID: 1255
				// (get) Token: 0x06000DFC RID: 3580 RVA: 0x000411B4 File Offset: 0x0003F3B4
				// (set) Token: 0x06000DFD RID: 3581 RVA: 0x000411DF File Offset: 0x0003F3DF
				public unsafe static ProfilingSampler afterRendering
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_afterRendering, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.RenderBlock.NativeFieldInfoPtr_afterRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000A19 RID: 2585
				private static readonly IntPtr NativeFieldInfoPtr_k_Name;

				// Token: 0x04000A1A RID: 2586
				private static readonly IntPtr NativeFieldInfoPtr_beforeRendering;

				// Token: 0x04000A1B RID: 2587
				private static readonly IntPtr NativeFieldInfoPtr_mainRenderingOpaque;

				// Token: 0x04000A1C RID: 2588
				private static readonly IntPtr NativeFieldInfoPtr_mainRenderingTransparent;

				// Token: 0x04000A1D RID: 2589
				private static readonly IntPtr NativeFieldInfoPtr_afterRendering;
			}

			// Token: 0x020000DE RID: 222
			public static class RenderPass : Object
			{
				// Token: 0x06000DFE RID: 3582 RVA: 0x000411F4 File Offset: 0x0003F3F4
				// Note: this type is marked as 'beforefieldinit'.
				static RenderPass()
				{
					Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderPass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableRenderer.Profiling>.NativeClassPtr, "RenderPass");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderPass>.NativeClassPtr);
					ScriptableRenderer.Profiling.RenderPass.NativeFieldInfoPtr_k_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderPass>.NativeClassPtr, "k_Name");
					ScriptableRenderer.Profiling.RenderPass.NativeFieldInfoPtr_configure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.Profiling.RenderPass>.NativeClassPtr, "configure");
				}

				// Token: 0x06000DFF RID: 3583 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public RenderPass(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170004E8 RID: 1256
				// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00041248 File Offset: 0x0003F448
				// (set) Token: 0x06000E01 RID: 3585 RVA: 0x00041268 File Offset: 0x0003F468
				public unsafe static string k_Name
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.RenderPass.NativeFieldInfoPtr_k_Name, (void*)(&intPtr));
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.RenderPass.NativeFieldInfoPtr_k_Name, IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x170004E9 RID: 1257
				// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00041280 File Offset: 0x0003F480
				// (set) Token: 0x06000E03 RID: 3587 RVA: 0x000412AB File Offset: 0x0003F4AB
				public unsafe static ProfilingSampler configure
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.Profiling.RenderPass.NativeFieldInfoPtr_configure, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.Profiling.RenderPass.NativeFieldInfoPtr_configure, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000A1E RID: 2590
				private static readonly IntPtr NativeFieldInfoPtr_k_Name;

				// Token: 0x04000A1F RID: 2591
				private static readonly IntPtr NativeFieldInfoPtr_configure;
			}
		}

		// Token: 0x020000DF RID: 223
		[StructLayout(2)]
		public struct RenderPassDescriptor
		{
			// Token: 0x06000E04 RID: 3588 RVA: 0x000412C0 File Offset: 0x0003F4C0
			[CallerCount(51)]
			[CachedScanResults(RefRangeStart = 442558, RefRangeEnd = 442609, XrefRangeStart = 442558, XrefRangeEnd = 442609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RenderPassDescriptor(int width, int height, int sampleCount, int rtID)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref width;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rtID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderPassDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E05 RID: 3589 RVA: 0x00041340 File Offset: 0x0003F540
			// Note: this type is marked as 'beforefieldinit'.
			static RenderPassDescriptor()
			{
				Il2CppClassPointerStore<ScriptableRenderer.RenderPassDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "RenderPassDescriptor");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderer.RenderPassDescriptor>.NativeClassPtr);
				ScriptableRenderer.RenderPassDescriptor.NativeFieldInfoPtr_w = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderPassDescriptor>.NativeClassPtr, "w");
				ScriptableRenderer.RenderPassDescriptor.NativeFieldInfoPtr_h = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderPassDescriptor>.NativeClassPtr, "h");
				ScriptableRenderer.RenderPassDescriptor.NativeFieldInfoPtr_samples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderPassDescriptor>.NativeClassPtr, "samples");
				ScriptableRenderer.RenderPassDescriptor.NativeFieldInfoPtr_depthID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderPassDescriptor>.NativeClassPtr, "depthID");
				ScriptableRenderer.RenderPassDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderPassDescriptor>.NativeClassPtr, 100664710);
			}

			// Token: 0x06000E06 RID: 3590 RVA: 0x000413CF File Offset: 0x0003F5CF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ScriptableRenderer.RenderPassDescriptor>.NativeClassPtr, ref this));
			}

			// Token: 0x04000A20 RID: 2592
			private static readonly IntPtr NativeFieldInfoPtr_w;

			// Token: 0x04000A21 RID: 2593
			private static readonly IntPtr NativeFieldInfoPtr_h;

			// Token: 0x04000A22 RID: 2594
			private static readonly IntPtr NativeFieldInfoPtr_samples;

			// Token: 0x04000A23 RID: 2595
			private static readonly IntPtr NativeFieldInfoPtr_depthID;

			// Token: 0x04000A24 RID: 2596
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_0;

			// Token: 0x04000A25 RID: 2597
			[FieldOffset(0)]
			public int w;

			// Token: 0x04000A26 RID: 2598
			[FieldOffset(4)]
			public int h;

			// Token: 0x04000A27 RID: 2599
			[FieldOffset(8)]
			public int samples;

			// Token: 0x04000A28 RID: 2600
			[FieldOffset(12)]
			public int depthID;
		}

		// Token: 0x020000E0 RID: 224
		public class RenderingFeatures : Object
		{
			// Token: 0x170004EC RID: 1260
			// (get) Token: 0x06000E07 RID: 3591 RVA: 0x000413E4 File Offset: 0x0003F5E4
			// (set) Token: 0x06000E08 RID: 3592 RVA: 0x00041434 File Offset: 0x0003F634
			public unsafe bool cameraStacking
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr_get_cameraStacking_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr_set_cameraStacking_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170004ED RID: 1261
			// (get) Token: 0x06000E09 RID: 3593 RVA: 0x00041488 File Offset: 0x0003F688
			// (set) Token: 0x06000E0A RID: 3594 RVA: 0x000414D8 File Offset: 0x0003F6D8
			public unsafe bool msaa
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr_get_msaa_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr_set_msaa_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000E0B RID: 3595 RVA: 0x0004152C File Offset: 0x0003F72C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 731354, RefRangeEnd = 731356, XrefRangeStart = 731353, XrefRangeEnd = 731354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RenderingFeatures()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E0C RID: 3596 RVA: 0x00041578 File Offset: 0x0003F778
			// Note: this type is marked as 'beforefieldinit'.
			static RenderingFeatures()
			{
				Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "RenderingFeatures");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr);
				ScriptableRenderer.RenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr, "<cameraStacking>k__BackingField");
				ScriptableRenderer.RenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr, "<msaa>k__BackingField");
				ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr_get_cameraStacking_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr, 100664711);
				ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr_set_cameraStacking_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr, 100664712);
				ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr_get_msaa_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr, 100664713);
				ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr_set_msaa_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr, 100664714);
				ScriptableRenderer.RenderingFeatures.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderingFeatures>.NativeClassPtr, 100664715);
			}

			// Token: 0x06000E0D RID: 3597 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public RenderingFeatures(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004EA RID: 1258
			// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00041630 File Offset: 0x0003F830
			// (set) Token: 0x06000E0F RID: 3599 RVA: 0x00041658 File Offset: 0x0003F858
			public unsafe bool field_Private_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
				}
			}

			// Token: 0x170004EB RID: 1259
			// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0004167C File Offset: 0x0003F87C
			// (set) Token: 0x06000E11 RID: 3601 RVA: 0x000416A4 File Offset: 0x0003F8A4
			public unsafe bool field_Private_Boolean_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
				}
			}

			// Token: 0x04000A29 RID: 2601
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

			// Token: 0x04000A2A RID: 2602
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

			// Token: 0x04000A2B RID: 2603
			private static readonly IntPtr NativeMethodInfoPtr_get_cameraStacking_Public_get_Boolean_0;

			// Token: 0x04000A2C RID: 2604
			private static readonly IntPtr NativeMethodInfoPtr_set_cameraStacking_Public_set_Void_Boolean_0;

			// Token: 0x04000A2D RID: 2605
			private static readonly IntPtr NativeMethodInfoPtr_get_msaa_Public_get_Boolean_0;

			// Token: 0x04000A2E RID: 2606
			private static readonly IntPtr NativeMethodInfoPtr_set_msaa_Public_set_Void_Boolean_0;

			// Token: 0x04000A2F RID: 2607
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000E1 RID: 225
		public static class RenderPassBlock : Object
		{
			// Token: 0x06000E12 RID: 3602 RVA: 0x000416C8 File Offset: 0x0003F8C8
			// Note: this type is marked as 'beforefieldinit'.
			static RenderPassBlock()
			{
				Il2CppClassPointerStore<ScriptableRenderer.RenderPassBlock>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "RenderPassBlock");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderer.RenderPassBlock>.NativeClassPtr);
				ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_BeforeRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderPassBlock>.NativeClassPtr, "BeforeRendering");
				ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_MainRenderingOpaque = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderPassBlock>.NativeClassPtr, "MainRenderingOpaque");
				ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_MainRenderingTransparent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderPassBlock>.NativeClassPtr, "MainRenderingTransparent");
				ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_AfterRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderPassBlock>.NativeClassPtr, "AfterRendering");
			}

			// Token: 0x06000E13 RID: 3603 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public RenderPassBlock(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004EE RID: 1262
			// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00041744 File Offset: 0x0003F944
			// (set) Token: 0x06000E15 RID: 3605 RVA: 0x00041762 File Offset: 0x0003F962
			public unsafe static int BeforeRendering
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_BeforeRendering, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_BeforeRendering, (void*)(&value));
				}
			}

			// Token: 0x170004EF RID: 1263
			// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00041774 File Offset: 0x0003F974
			// (set) Token: 0x06000E17 RID: 3607 RVA: 0x00041792 File Offset: 0x0003F992
			public unsafe static int MainRenderingOpaque
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_MainRenderingOpaque, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_MainRenderingOpaque, (void*)(&value));
				}
			}

			// Token: 0x170004F0 RID: 1264
			// (get) Token: 0x06000E18 RID: 3608 RVA: 0x000417A4 File Offset: 0x0003F9A4
			// (set) Token: 0x06000E19 RID: 3609 RVA: 0x000417C2 File Offset: 0x0003F9C2
			public unsafe static int MainRenderingTransparent
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_MainRenderingTransparent, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_MainRenderingTransparent, (void*)(&value));
				}
			}

			// Token: 0x170004F1 RID: 1265
			// (get) Token: 0x06000E1A RID: 3610 RVA: 0x000417D4 File Offset: 0x0003F9D4
			// (set) Token: 0x06000E1B RID: 3611 RVA: 0x000417F2 File Offset: 0x0003F9F2
			public unsafe static int AfterRendering
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_AfterRendering, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptableRenderer.RenderPassBlock.NativeFieldInfoPtr_AfterRendering, (void*)(&value));
				}
			}

			// Token: 0x04000A30 RID: 2608
			private static readonly IntPtr NativeFieldInfoPtr_BeforeRendering;

			// Token: 0x04000A31 RID: 2609
			private static readonly IntPtr NativeFieldInfoPtr_MainRenderingOpaque;

			// Token: 0x04000A32 RID: 2610
			private static readonly IntPtr NativeFieldInfoPtr_MainRenderingTransparent;

			// Token: 0x04000A33 RID: 2611
			private static readonly IntPtr NativeFieldInfoPtr_AfterRendering;
		}

		// Token: 0x020000E2 RID: 226
		public sealed class RenderBlocks : ValueType
		{
			// Token: 0x06000E1C RID: 3612 RVA: 0x00041804 File Offset: 0x0003FA04
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 731380, RefRangeEnd = 731381, XrefRangeStart = 731356, XrefRangeEnd = 731380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RenderBlocks(List<ScriptableRenderPass> activeRenderPassQueue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(activeRenderPassQueue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr__ctor_Public_Void_List_1_ScriptableRenderPass_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000E1D RID: 3613 RVA: 0x0004186C File Offset: 0x0003FA6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731381, XrefRangeEnd = 731386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E1E RID: 3614 RVA: 0x000418B4 File Offset: 0x0003FAB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 731386, XrefRangeEnd = 731392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void FillBlockRanges(List<ScriptableRenderPass> activeRenderPassQueue)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(activeRenderPassQueue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr_FillBlockRanges_Private_Void_List_1_ScriptableRenderPass_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000E1F RID: 3615 RVA: 0x00041914 File Offset: 0x0003FB14
			[CallerCount(0)]
			public unsafe int GetLength(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr_GetLength_Public_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E20 RID: 3616 RVA: 0x0004197C File Offset: 0x0003FB7C
			[CallerCount(0)]
			public unsafe ScriptableRenderer.RenderBlocks.BlockRange GetRange(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr_GetRange_Public_BlockRange_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E21 RID: 3617 RVA: 0x000419E4 File Offset: 0x0003FBE4
			// Note: this type is marked as 'beforefieldinit'.
			static RenderBlocks()
			{
				Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableRenderer>.NativeClassPtr, "RenderBlocks");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr);
				ScriptableRenderer.RenderBlocks.NativeFieldInfoPtr_m_BlockEventLimits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr, "m_BlockEventLimits");
				ScriptableRenderer.RenderBlocks.NativeFieldInfoPtr_m_BlockRanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr, "m_BlockRanges");
				ScriptableRenderer.RenderBlocks.NativeFieldInfoPtr_m_BlockRangeLengths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr, "m_BlockRangeLengths");
				ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr__ctor_Public_Void_List_1_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr, 100664717);
				ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr, 100664718);
				ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr_FillBlockRanges_Private_Void_List_1_ScriptableRenderPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr, 100664719);
				ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr_GetLength_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr, 100664720);
				ScriptableRenderer.RenderBlocks.NativeMethodInfoPtr_GetRange_Public_BlockRange_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr, 100664721);
			}

			// Token: 0x06000E22 RID: 3618 RVA: 0x0001105C File Offset: 0x0000F25C
			public RenderBlocks(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000E23 RID: 3619 RVA: 0x00041AAF File Offset: 0x0003FCAF
			public RenderBlocks()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr))
			{
			}

			// Token: 0x170004F2 RID: 1266
			// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00041AC4 File Offset: 0x0003FCC4
			// (set) Token: 0x06000E25 RID: 3621 RVA: 0x00041AF6 File Offset: 0x0003FCF6
			public NativeArray<RenderPassEvent> m_BlockEventLimits
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderBlocks.NativeFieldInfoPtr_m_BlockEventLimits);
					return new NativeArray<RenderPassEvent>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<RenderPassEvent>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderBlocks.NativeFieldInfoPtr_m_BlockEventLimits), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<RenderPassEvent>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170004F3 RID: 1267
			// (get) Token: 0x06000E26 RID: 3622 RVA: 0x00041B2C File Offset: 0x0003FD2C
			// (set) Token: 0x06000E27 RID: 3623 RVA: 0x00041B5E File Offset: 0x0003FD5E
			public NativeArray<int> m_BlockRanges
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderBlocks.NativeFieldInfoPtr_m_BlockRanges);
					return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderBlocks.NativeFieldInfoPtr_m_BlockRanges), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170004F4 RID: 1268
			// (get) Token: 0x06000E28 RID: 3624 RVA: 0x00041B94 File Offset: 0x0003FD94
			// (set) Token: 0x06000E29 RID: 3625 RVA: 0x00041BC6 File Offset: 0x0003FDC6
			public NativeArray<int> m_BlockRangeLengths
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderBlocks.NativeFieldInfoPtr_m_BlockRangeLengths);
					return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptableRenderer.RenderBlocks.NativeFieldInfoPtr_m_BlockRangeLengths), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000A34 RID: 2612
			private static readonly IntPtr NativeFieldInfoPtr_m_BlockEventLimits;

			// Token: 0x04000A35 RID: 2613
			private static readonly IntPtr NativeFieldInfoPtr_m_BlockRanges;

			// Token: 0x04000A36 RID: 2614
			private static readonly IntPtr NativeFieldInfoPtr_m_BlockRangeLengths;

			// Token: 0x04000A37 RID: 2615
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_List_1_ScriptableRenderPass_0;

			// Token: 0x04000A38 RID: 2616
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x04000A39 RID: 2617
			private static readonly IntPtr NativeMethodInfoPtr_FillBlockRanges_Private_Void_List_1_ScriptableRenderPass_0;

			// Token: 0x04000A3A RID: 2618
			private static readonly IntPtr NativeMethodInfoPtr_GetLength_Public_Int32_Int32_0;

			// Token: 0x04000A3B RID: 2619
			private static readonly IntPtr NativeMethodInfoPtr_GetRange_Public_BlockRange_Int32_0;

			// Token: 0x020000E3 RID: 227
			[StructLayout(2)]
			public struct BlockRange
			{
				// Token: 0x06000E2A RID: 3626 RVA: 0x00041BFC File Offset: 0x0003FDFC
				[CallerCount(0)]
				public unsafe BlockRange(int begin, int end)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref begin;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000E2B RID: 3627 RVA: 0x00041C54 File Offset: 0x0003FE54
				[CallerCount(88)]
				[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ScriptableRenderer.RenderBlocks.BlockRange GetEnumerator()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr_GetEnumerator_Public_BlockRange_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000E2C RID: 3628 RVA: 0x00041C98 File Offset: 0x0003FE98
				[CallerCount(0)]
				public unsafe bool MoveNext()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr_MoveNext_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x170004F5 RID: 1269
				// (get) Token: 0x06000E2D RID: 3629 RVA: 0x00041CDC File Offset: 0x0003FEDC
				public unsafe int Current
				{
					[CallerCount(132)]
					[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr_get_Current_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000E2E RID: 3630 RVA: 0x00041D20 File Offset: 0x0003FF20
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void Dispose()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000E2F RID: 3631 RVA: 0x00041D54 File Offset: 0x0003FF54
				// Note: this type is marked as 'beforefieldinit'.
				static BlockRange()
				{
					Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks>.NativeClassPtr, "BlockRange");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr);
					ScriptableRenderer.RenderBlocks.BlockRange.NativeFieldInfoPtr_m_Current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr, "m_Current");
					ScriptableRenderer.RenderBlocks.BlockRange.NativeFieldInfoPtr_m_End = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr, "m_End");
					ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr, 100664722);
					ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr_GetEnumerator_Public_BlockRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr, 100664723);
					ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr_MoveNext_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr, 100664724);
					ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr_get_Current_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr, 100664725);
					ScriptableRenderer.RenderBlocks.BlockRange.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr, 100664726);
				}

				// Token: 0x06000E30 RID: 3632 RVA: 0x00041E0B File Offset: 0x0004000B
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ScriptableRenderer.RenderBlocks.BlockRange>.NativeClassPtr, ref this));
				}

				// Token: 0x04000A3C RID: 2620
				private static readonly IntPtr NativeFieldInfoPtr_m_Current;

				// Token: 0x04000A3D RID: 2621
				private static readonly IntPtr NativeFieldInfoPtr_m_End;

				// Token: 0x04000A3E RID: 2622
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

				// Token: 0x04000A3F RID: 2623
				private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_BlockRange_0;

				// Token: 0x04000A40 RID: 2624
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Boolean_0;

				// Token: 0x04000A41 RID: 2625
				private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_get_Int32_0;

				// Token: 0x04000A42 RID: 2626
				private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

				// Token: 0x04000A43 RID: 2627
				[FieldOffset(0)]
				public int m_Current;

				// Token: 0x04000A44 RID: 2628
				[FieldOffset(4)]
				public int m_End;
			}
		}
	}
}
