using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Rendering
{
	// Token: 0x020008F1 RID: 2289
	[StructLayout(2)]
	public struct ScriptableRenderContext
	{
		// Token: 0x06002FB6 RID: 12214 RVA: 0x00099C38 File Offset: 0x00097E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844132, XrefRangeEnd = 844134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginRenderPass_Internal(IntPtr self, int width, int height, int samples, IntPtr colors, int colorCount, int depthAttachmentIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref samples;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colors;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachmentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_BeginRenderPass_Internal_Private_Static_Void_IntPtr_Int32_Int32_Int32_IntPtr_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x00099CF0 File Offset: 0x00097EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844134, XrefRangeEnd = 844136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginSubPass_Internal(IntPtr self, IntPtr colors, int colorCount, IntPtr inputs, int inputCount, bool isDepthReadOnly, bool isStencilReadOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colors;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDepthReadOnly;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isStencilReadOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_BeginSubPass_Internal_Private_Static_Void_IntPtr_IntPtr_Int32_IntPtr_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x00099DA8 File Offset: 0x00097FA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844136, XrefRangeEnd = 844138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndSubPass_Internal(IntPtr self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_EndSubPass_Internal_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x00099DF0 File Offset: 0x00097FF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844138, XrefRangeEnd = 844140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndRenderPass_Internal(IntPtr self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_EndRenderPass_Internal_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x00099E38 File Offset: 0x00098038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844140, XrefRangeEnd = 844145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Cull(ref ScriptableCullingParameters parameters, ScriptableRenderContext renderLoop, IntPtr results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &parameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderLoop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref results;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_Internal_Cull_Private_Static_Void_byref_ScriptableCullingParameters_ScriptableRenderContext_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x00099EA4 File Offset: 0x000980A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844145, XrefRangeEnd = 844147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeSortSettings(Camera camera, out SortingSettings sortingSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sortingSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_InitializeSortSettings_Internal_Static_Void_Camera_byref_SortingSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x00099F04 File Offset: 0x00098104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844147, XrefRangeEnd = 844152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Submit_Internal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_Submit_Internal_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x00099F38 File Offset: 0x00098138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844152, XrefRangeEnd = 844157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SubmitForRenderPassValidation_Internal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_SubmitForRenderPassValidation_Internal_Private_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x00099F7C File Offset: 0x0009817C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844162, RefRangeEnd = 844163, XrefRangeStart = 844157, XrefRangeEnd = 844162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetCameras_Internal(Type listType, Object resultList)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_GetCameras_Internal_Private_Void_Type_Object_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x00099FE0 File Offset: 0x000981E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 844168, RefRangeEnd = 844171, XrefRangeStart = 844163, XrefRangeEnd = 844168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawRenderers_Internal(IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagName;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPassTagName;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagValues;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateBlocks;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Internal_Private_Void_IntPtr_byref_DrawingSettings_byref_FilteringSettings_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x0009A0AC File Offset: 0x000982AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844176, RefRangeEnd = 844177, XrefRangeStart = 844171, XrefRangeEnd = 844176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawShadows_Internal(IntPtr shadowDrawingSettings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref shadowDrawingSettings;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawShadows_Internal_Private_Void_IntPtr_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x0009A0F4 File Offset: 0x000982F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844182, RefRangeEnd = 844183, XrefRangeStart = 844177, XrefRangeEnd = 844182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteCommandBuffer_Internal(CommandBuffer commandBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBuffer_Internal_Private_Void_CommandBuffer_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x0009A140 File Offset: 0x00098340
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844188, RefRangeEnd = 844189, XrefRangeStart = 844183, XrefRangeEnd = 844188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteCommandBufferAsync_Internal(CommandBuffer commandBuffer, ComputeQueueType queueType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queueType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBufferAsync_Internal_Private_Void_CommandBuffer_ComputeQueueType_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x0009A1A0 File Offset: 0x000983A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844194, RefRangeEnd = 844195, XrefRangeStart = 844189, XrefRangeEnd = 844194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupCameraProperties_Internal(Camera camera, bool stereoSetup, int eye)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoSetup;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_SetupCameraProperties_Internal_Private_Void_Camera_Boolean_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x0009A210 File Offset: 0x00098410
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844200, RefRangeEnd = 844201, XrefRangeStart = 844195, XrefRangeEnd = 844200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawSkybox_Internal(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawSkybox_Internal_Private_Void_Camera_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x0009A25C File Offset: 0x0009845C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844201, XrefRangeEnd = 844206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnRenderObjectCallback_Internal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_InvokeOnRenderObjectCallback_Internal_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x0009A290 File Offset: 0x00098490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844211, RefRangeEnd = 844212, XrefRangeStart = 844206, XrefRangeEnd = 844211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawWireOverlay_Impl(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawWireOverlay_Impl_Private_Void_Camera_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x0009A2DC File Offset: 0x000984DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844212, XrefRangeEnd = 844217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Rendering.RendererUtils.RendererList CreateRendererList_Internal(IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagName;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPassTagName;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagValues;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateBlocks;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_CreateRendererList_Internal_Private_RendererList_IntPtr_byref_DrawingSettings_byref_FilteringSettings_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x0009A3B8 File Offset: 0x000985B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844222, RefRangeEnd = 844223, XrefRangeStart = 844217, XrefRangeEnd = 844222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareRendererListsAsync_Internal(Object rendererLists)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererLists);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_PrepareRendererListsAsync_Internal_Private_Void_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x0009A404 File Offset: 0x00098604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844223, XrefRangeEnd = 844228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Rendering.RendererUtils.RendererListStatus QueryRendererListStatus_Internal(UnityEngine.Rendering.RendererUtils.RendererList handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_QueryRendererListStatus_Internal_Private_RendererListStatus_RendererList_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x0009A458 File Offset: 0x00098658
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844237, RefRangeEnd = 844238, XrefRangeStart = 844228, XrefRangeEnd = 844237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginRenderPass(int width, int height, int samples, Unity.Collections.NativeArray<AttachmentDescriptor> attachments, int depthAttachmentIndex = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref samples;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(attachments));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachmentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_BeginRenderPass_Public_Void_Int32_Int32_Int32_NativeArray_1_AttachmentDescriptor_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x0009A4F4 File Offset: 0x000986F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 844250, RefRangeEnd = 844252, XrefRangeStart = 844238, XrefRangeEnd = 844250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginSubPass(Unity.Collections.NativeArray<int> colors, Unity.Collections.NativeArray<int> inputs, bool isDepthStencilReadOnly = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(colors));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(inputs));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDepthStencilReadOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_BeginSubPass_Public_Void_NativeArray_1_Int32_NativeArray_1_Int32_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x0009A574 File Offset: 0x00098774
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 844263, RefRangeEnd = 844265, XrefRangeStart = 844252, XrefRangeEnd = 844263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginSubPass(Unity.Collections.NativeArray<int> colors, bool isDepthStencilReadOnly = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(colors));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDepthStencilReadOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_BeginSubPass_Public_Void_NativeArray_1_Int32_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x0009A5D8 File Offset: 0x000987D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 844270, RefRangeEnd = 844273, XrefRangeStart = 844265, XrefRangeEnd = 844270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndSubPass()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_EndSubPass_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x0009A60C File Offset: 0x0009880C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844278, RefRangeEnd = 844279, XrefRangeStart = 844273, XrefRangeEnd = 844278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndRenderPass()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_EndRenderPass_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x0009A640 File Offset: 0x00098840
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 844292, RefRangeEnd = 844300, XrefRangeStart = 844279, XrefRangeEnd = 844292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Submit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_Submit_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x0009A674 File Offset: 0x00098874
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844308, RefRangeEnd = 844309, XrefRangeStart = 844300, XrefRangeEnd = 844308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SubmitForRenderPassValidation()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_SubmitForRenderPassValidation_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x0009A6B8 File Offset: 0x000988B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844309, XrefRangeEnd = 844319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetCameras(List<Camera> results)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(results);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_GetCameras_Internal_Void_List_1_Camera_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x0009A704 File Offset: 0x00098904
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 844327, RefRangeEnd = 844339, XrefRangeStart = 844319, XrefRangeEnd = 844327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawRenderers(CullingResults cullingResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Public_Void_CullingResults_byref_DrawingSettings_byref_FilteringSettings_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x0009A774 File Offset: 0x00098974
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 844347, RefRangeEnd = 844355, XrefRangeStart = 844339, XrefRangeEnd = 844347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawRenderers(CullingResults cullingResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref RenderStateBlock stateBlock)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stateBlock;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Public_Void_CullingResults_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FD4 RID: 12244 RVA: 0x0009A7F8 File Offset: 0x000989F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844367, RefRangeEnd = 844368, XrefRangeStart = 844355, XrefRangeEnd = 844367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawRenderers(CullingResults cullingResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ShaderTagId tagName, bool isPassTagName, Unity.Collections.NativeArray<ShaderTagId> tagValues, Unity.Collections.NativeArray<RenderStateBlock> stateBlocks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagName;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPassTagName;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(tagValues));
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(stateBlocks));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Public_Void_CullingResults_byref_DrawingSettings_byref_FilteringSettings_ShaderTagId_Boolean_NativeArray_1_ShaderTagId_NativeArray_1_RenderStateBlock_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x0009A8C8 File Offset: 0x00098AC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 844373, RefRangeEnd = 844375, XrefRangeStart = 844368, XrefRangeEnd = 844373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawShadows(ref ShadowDrawingSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &settings;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawShadows_Public_Void_byref_ShadowDrawingSettings_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x0009A910 File Offset: 0x00098B10
		[CallerCount(85)]
		[CachedScanResults(RefRangeStart = 844396, RefRangeEnd = 844481, XrefRangeStart = 844375, XrefRangeEnd = 844396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteCommandBuffer(CommandBuffer commandBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBuffer_Public_Void_CommandBuffer_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x0009A95C File Offset: 0x00098B5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844502, RefRangeEnd = 844503, XrefRangeStart = 844481, XrefRangeEnd = 844502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteCommandBufferAsync(CommandBuffer commandBuffer, ComputeQueueType queueType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queueType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBufferAsync_Public_Void_CommandBuffer_ComputeQueueType_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x0009A9BC File Offset: 0x00098BBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844507, RefRangeEnd = 844508, XrefRangeStart = 844503, XrefRangeEnd = 844507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupCameraProperties(Camera camera, bool stereoSetup = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoSetup;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_SetupCameraProperties_Public_Void_Camera_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x0009AA1C File Offset: 0x00098C1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844512, RefRangeEnd = 844513, XrefRangeStart = 844508, XrefRangeEnd = 844512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupCameraProperties(Camera camera, bool stereoSetup, int eye)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoSetup;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_SetupCameraProperties_Public_Void_Camera_Boolean_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x0009AA8C File Offset: 0x00098C8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844517, RefRangeEnd = 844518, XrefRangeStart = 844513, XrefRangeEnd = 844517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawSkybox(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawSkybox_Public_Void_Camera_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x0009AAD8 File Offset: 0x00098CD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844526, RefRangeEnd = 844527, XrefRangeStart = 844518, XrefRangeEnd = 844526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnRenderObjectCallback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_InvokeOnRenderObjectCallback_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x0009AB0C File Offset: 0x00098D0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844531, RefRangeEnd = 844532, XrefRangeStart = 844527, XrefRangeEnd = 844531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawWireOverlay(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawWireOverlay_Public_Void_Camera_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x0009AB58 File Offset: 0x00098D58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844541, RefRangeEnd = 844542, XrefRangeStart = 844532, XrefRangeEnd = 844541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CullingResults Cull(ref ScriptableCullingParameters parameters)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &parameters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_Cull_Public_CullingResults_byref_ScriptableCullingParameters_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x0009ABAC File Offset: 0x00098DAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844546, RefRangeEnd = 844547, XrefRangeStart = 844542, XrefRangeEnd = 844546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ScriptableRenderContext other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ScriptableRenderContext_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x0009AC00 File Offset: 0x00098E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844547, XrefRangeEnd = 844553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x0009AC58 File Offset: 0x00098E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844553, XrefRangeEnd = 844554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x0009AC9C File Offset: 0x00098E9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844585, RefRangeEnd = 844586, XrefRangeStart = 844554, XrefRangeEnd = 844585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Rendering.RendererUtils.RendererList CreateRendererList(UnityEngine.Rendering.RendererUtils.RendererListDesc desc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(desc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_CreateRendererList_Public_RendererList_RendererListDesc_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x0009ACFC File Offset: 0x00098EFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844590, RefRangeEnd = 844591, XrefRangeStart = 844586, XrefRangeEnd = 844590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareRendererListsAsync(List<UnityEngine.Rendering.RendererUtils.RendererList> rendererLists)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererLists);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_PrepareRendererListsAsync_Public_Void_List_1_RendererList_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x0009AD48 File Offset: 0x00098F48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844599, RefRangeEnd = 844600, XrefRangeStart = 844591, XrefRangeEnd = 844599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Rendering.RendererUtils.RendererListStatus QueryRendererListStatus(UnityEngine.Rendering.RendererUtils.RendererList rendererList)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rendererList;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_QueryRendererListStatus_Public_RendererListStatus_RendererList_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x0009AD9C File Offset: 0x00098F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844600, XrefRangeEnd = 844602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Cull_Injected(ref ScriptableCullingParameters parameters, ref ScriptableRenderContext renderLoop, IntPtr results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &parameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &renderLoop;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref results;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_Internal_Cull_Injected_Private_Static_Void_byref_ScriptableCullingParameters_byref_ScriptableRenderContext_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x0009AE0C File Offset: 0x0009900C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844602, XrefRangeEnd = 844604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Submit_Internal_Injected(ref ScriptableRenderContext _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_Submit_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x0009AE54 File Offset: 0x00099054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844604, XrefRangeEnd = 844606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SubmitForRenderPassValidation_Internal_Injected(ref ScriptableRenderContext _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_SubmitForRenderPassValidation_Internal_Injected_Private_Static_Boolean_byref_ScriptableRenderContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x0009AEA8 File Offset: 0x000990A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844606, XrefRangeEnd = 844608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetCameras_Internal_Injected(ref ScriptableRenderContext _unity_self, Type listType, Object resultList)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(listType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_GetCameras_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Type_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x0009AF20 File Offset: 0x00099120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844608, XrefRangeEnd = 844610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawRenderers_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullResults;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tagName;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPassTagName;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagValues;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateBlocks;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_IntPtr_byref_DrawingSettings_byref_FilteringSettings_byref_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x0009B004 File Offset: 0x00099204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844610, XrefRangeEnd = 844612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawShadows_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr shadowDrawingSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowDrawingSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawShadows_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x0009B060 File Offset: 0x00099260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844612, XrefRangeEnd = 844614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExecuteCommandBuffer_Internal_Injected(ref ScriptableRenderContext _unity_self, CommandBuffer commandBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBuffer_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FEB RID: 12267 RVA: 0x0009B0C0 File Offset: 0x000992C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844614, XrefRangeEnd = 844616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExecuteCommandBufferAsync_Internal_Injected(ref ScriptableRenderContext _unity_self, CommandBuffer commandBuffer, ComputeQueueType queueType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queueType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBufferAsync_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_CommandBuffer_ComputeQueueType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x0009B134 File Offset: 0x00099334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844616, XrefRangeEnd = 844618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupCameraProperties_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera, bool stereoSetup, int eye)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stereoSetup;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eye;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_SetupCameraProperties_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Camera_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x0009B1B8 File Offset: 0x000993B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844618, XrefRangeEnd = 844620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawSkybox_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawSkybox_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x0009B218 File Offset: 0x00099418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844620, XrefRangeEnd = 844622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnRenderObjectCallback_Internal_Injected(ref ScriptableRenderContext _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_InvokeOnRenderObjectCallback_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x0009B260 File Offset: 0x00099460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844622, XrefRangeEnd = 844624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawWireOverlay_Impl_Injected(ref ScriptableRenderContext _unity_self, Camera camera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_DrawWireOverlay_Impl_Injected_Private_Static_Void_byref_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x0009B2C0 File Offset: 0x000994C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844624, XrefRangeEnd = 844626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount, out UnityEngine.Rendering.RendererUtils.RendererList ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullResults;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &drawingSettings;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &filteringSettings;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tagName;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPassTagName;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tagValues;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateBlocks;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateCount;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_CreateRendererList_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_IntPtr_byref_DrawingSettings_byref_FilteringSettings_byref_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_byref_RendererList_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x0009B3B8 File Offset: 0x000995B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844626, XrefRangeEnd = 844628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PrepareRendererListsAsync_Internal_Injected(ref ScriptableRenderContext _unity_self, Object rendererLists)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rendererLists);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_PrepareRendererListsAsync_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x0009B418 File Offset: 0x00099618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844628, XrefRangeEnd = 844630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Rendering.RendererUtils.RendererListStatus QueryRendererListStatus_Internal_Injected(ref ScriptableRenderContext _unity_self, ref UnityEngine.Rendering.RendererUtils.RendererList handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableRenderContext.NativeMethodInfoPtr_QueryRendererListStatus_Internal_Injected_Private_Static_RendererListStatus_byref_ScriptableRenderContext_byref_RendererList_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x0009B480 File Offset: 0x00099680
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptableRenderContext()
		{
			Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "ScriptableRenderContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr);
			ScriptableRenderContext.NativeFieldInfoPtr_kRenderTypeTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, "kRenderTypeTag");
			ScriptableRenderContext.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, "m_Ptr");
			ScriptableRenderContext.NativeMethodInfoPtr_BeginRenderPass_Internal_Private_Static_Void_IntPtr_Int32_Int32_Int32_IntPtr_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666788);
			ScriptableRenderContext.NativeMethodInfoPtr_BeginSubPass_Internal_Private_Static_Void_IntPtr_IntPtr_Int32_IntPtr_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666789);
			ScriptableRenderContext.NativeMethodInfoPtr_EndSubPass_Internal_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666790);
			ScriptableRenderContext.NativeMethodInfoPtr_EndRenderPass_Internal_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666791);
			ScriptableRenderContext.NativeMethodInfoPtr_Internal_Cull_Private_Static_Void_byref_ScriptableCullingParameters_ScriptableRenderContext_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666792);
			ScriptableRenderContext.NativeMethodInfoPtr_InitializeSortSettings_Internal_Static_Void_Camera_byref_SortingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666793);
			ScriptableRenderContext.NativeMethodInfoPtr_Submit_Internal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666794);
			ScriptableRenderContext.NativeMethodInfoPtr_SubmitForRenderPassValidation_Internal_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666795);
			ScriptableRenderContext.NativeMethodInfoPtr_GetCameras_Internal_Private_Void_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666796);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Internal_Private_Void_IntPtr_byref_DrawingSettings_byref_FilteringSettings_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666797);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawShadows_Internal_Private_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666798);
			ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBuffer_Internal_Private_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666799);
			ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBufferAsync_Internal_Private_Void_CommandBuffer_ComputeQueueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666800);
			ScriptableRenderContext.NativeMethodInfoPtr_SetupCameraProperties_Internal_Private_Void_Camera_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666801);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawSkybox_Internal_Private_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666802);
			ScriptableRenderContext.NativeMethodInfoPtr_InvokeOnRenderObjectCallback_Internal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666803);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawWireOverlay_Impl_Private_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666804);
			ScriptableRenderContext.NativeMethodInfoPtr_CreateRendererList_Internal_Private_RendererList_IntPtr_byref_DrawingSettings_byref_FilteringSettings_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666805);
			ScriptableRenderContext.NativeMethodInfoPtr_PrepareRendererListsAsync_Internal_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666806);
			ScriptableRenderContext.NativeMethodInfoPtr_QueryRendererListStatus_Internal_Private_RendererListStatus_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666807);
			ScriptableRenderContext.NativeMethodInfoPtr_BeginRenderPass_Public_Void_Int32_Int32_Int32_NativeArray_1_AttachmentDescriptor_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666809);
			ScriptableRenderContext.NativeMethodInfoPtr_BeginSubPass_Public_Void_NativeArray_1_Int32_NativeArray_1_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666810);
			ScriptableRenderContext.NativeMethodInfoPtr_BeginSubPass_Public_Void_NativeArray_1_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666811);
			ScriptableRenderContext.NativeMethodInfoPtr_EndSubPass_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666812);
			ScriptableRenderContext.NativeMethodInfoPtr_EndRenderPass_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666813);
			ScriptableRenderContext.NativeMethodInfoPtr_Submit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666814);
			ScriptableRenderContext.NativeMethodInfoPtr_SubmitForRenderPassValidation_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666815);
			ScriptableRenderContext.NativeMethodInfoPtr_GetCameras_Internal_Void_List_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666816);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Public_Void_CullingResults_byref_DrawingSettings_byref_FilteringSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666817);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Public_Void_CullingResults_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666818);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Public_Void_CullingResults_byref_DrawingSettings_byref_FilteringSettings_ShaderTagId_Boolean_NativeArray_1_ShaderTagId_NativeArray_1_RenderStateBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666819);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawShadows_Public_Void_byref_ShadowDrawingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666820);
			ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBuffer_Public_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666821);
			ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBufferAsync_Public_Void_CommandBuffer_ComputeQueueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666822);
			ScriptableRenderContext.NativeMethodInfoPtr_SetupCameraProperties_Public_Void_Camera_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666823);
			ScriptableRenderContext.NativeMethodInfoPtr_SetupCameraProperties_Public_Void_Camera_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666824);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawSkybox_Public_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666825);
			ScriptableRenderContext.NativeMethodInfoPtr_InvokeOnRenderObjectCallback_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666826);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawWireOverlay_Public_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666827);
			ScriptableRenderContext.NativeMethodInfoPtr_Cull_Public_CullingResults_byref_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666828);
			ScriptableRenderContext.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ScriptableRenderContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666829);
			ScriptableRenderContext.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666830);
			ScriptableRenderContext.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666831);
			ScriptableRenderContext.NativeMethodInfoPtr_CreateRendererList_Public_RendererList_RendererListDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666832);
			ScriptableRenderContext.NativeMethodInfoPtr_PrepareRendererListsAsync_Public_Void_List_1_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666833);
			ScriptableRenderContext.NativeMethodInfoPtr_QueryRendererListStatus_Public_RendererListStatus_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666834);
			ScriptableRenderContext.NativeMethodInfoPtr_Internal_Cull_Injected_Private_Static_Void_byref_ScriptableCullingParameters_byref_ScriptableRenderContext_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666836);
			ScriptableRenderContext.NativeMethodInfoPtr_Submit_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666837);
			ScriptableRenderContext.NativeMethodInfoPtr_SubmitForRenderPassValidation_Internal_Injected_Private_Static_Boolean_byref_ScriptableRenderContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666838);
			ScriptableRenderContext.NativeMethodInfoPtr_GetCameras_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666839);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawRenderers_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_IntPtr_byref_DrawingSettings_byref_FilteringSettings_byref_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666840);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawShadows_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666841);
			ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBuffer_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666842);
			ScriptableRenderContext.NativeMethodInfoPtr_ExecuteCommandBufferAsync_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_CommandBuffer_ComputeQueueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666843);
			ScriptableRenderContext.NativeMethodInfoPtr_SetupCameraProperties_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Camera_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666844);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawSkybox_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666845);
			ScriptableRenderContext.NativeMethodInfoPtr_InvokeOnRenderObjectCallback_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666846);
			ScriptableRenderContext.NativeMethodInfoPtr_DrawWireOverlay_Impl_Injected_Private_Static_Void_byref_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666847);
			ScriptableRenderContext.NativeMethodInfoPtr_CreateRendererList_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_IntPtr_byref_DrawingSettings_byref_FilteringSettings_byref_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_byref_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666848);
			ScriptableRenderContext.NativeMethodInfoPtr_PrepareRendererListsAsync_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666849);
			ScriptableRenderContext.NativeMethodInfoPtr_QueryRendererListStatus_Internal_Injected_Private_Static_RendererListStatus_byref_ScriptableRenderContext_byref_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, 100666850);
			ScriptableRenderContext.EmitGeometryForCameraDelegateField = IL2CPP.ResolveICall<ScriptableRenderContext.EmitGeometryForCameraDelegate>("UnityEngine.Rendering.ScriptableRenderContext::EmitGeometryForCamera");
			ScriptableRenderContext.StereoEndRender_Internal_InjectedDelegateField = IL2CPP.ResolveICall<ScriptableRenderContext.StereoEndRender_Internal_InjectedDelegate>("UnityEngine.Rendering.ScriptableRenderContext::StereoEndRender_Internal_Injected");
			ScriptableRenderContext.StartMultiEye_Internal_InjectedDelegateField = IL2CPP.ResolveICall<ScriptableRenderContext.StartMultiEye_Internal_InjectedDelegate>("UnityEngine.Rendering.ScriptableRenderContext::StartMultiEye_Internal_Injected");
			ScriptableRenderContext.StopMultiEye_Internal_InjectedDelegateField = IL2CPP.ResolveICall<ScriptableRenderContext.StopMultiEye_Internal_InjectedDelegate>("UnityEngine.Rendering.ScriptableRenderContext::StopMultiEye_Internal_Injected");
			ScriptableRenderContext.DrawGizmos_Internal_InjectedDelegateField = IL2CPP.ResolveICall<ScriptableRenderContext.DrawGizmos_Internal_InjectedDelegate>("UnityEngine.Rendering.ScriptableRenderContext::DrawGizmos_Internal_Injected");
			ScriptableRenderContext.DrawUIOverlay_Internal_InjectedDelegateField = IL2CPP.ResolveICall<ScriptableRenderContext.DrawUIOverlay_Internal_InjectedDelegate>("UnityEngine.Rendering.ScriptableRenderContext::DrawUIOverlay_Internal_Injected");
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x0009B9F6 File Offset: 0x00099BF6
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ScriptableRenderContext>.NativeClassPtr, ref this));
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06002FF5 RID: 12277 RVA: 0x0009BA08 File Offset: 0x00099C08
		// (set) Token: 0x06002FF6 RID: 12278 RVA: 0x0009BA26 File Offset: 0x00099C26
		public unsafe static ShaderTagId kRenderTypeTag
		{
			get
			{
				ShaderTagId shaderTagId;
				IL2CPP.il2cpp_field_static_get_value(ScriptableRenderContext.NativeFieldInfoPtr_kRenderTypeTag, (void*)(&shaderTagId));
				return shaderTagId;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableRenderContext.NativeFieldInfoPtr_kRenderTypeTag, (void*)(&value));
			}
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x0009BA38 File Offset: 0x00099C38
		public ScopedRenderPass BeginScopedRenderPass(int width, int height, int samples, Unity.Collections.NativeArray<AttachmentDescriptor> attachments, [Optional] int depthAttachmentIndex)
		{
			this.BeginRenderPass(width, height, samples, attachments, depthAttachmentIndex);
			return new ScopedRenderPass(this);
		}

		// Token: 0x06002FF8 RID: 12280 RVA: 0x0000386C File Offset: 0x00001A6C
		public void BeginSubPass(Unity.Collections.NativeArray<int> colors, Unity.Collections.NativeArray<int> inputs, bool isDepthReadOnly, bool isStencilReadOnly)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002FF9 RID: 12281 RVA: 0x0000386C File Offset: 0x00001A6C
		public void BeginSubPass(Unity.Collections.NativeArray<int> colors, bool isDepthReadOnly, bool isStencilReadOnly)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002FFA RID: 12282 RVA: 0x0009BA64 File Offset: 0x00099C64
		public ScopedSubPass BeginScopedSubPass(Unity.Collections.NativeArray<int> colors, Unity.Collections.NativeArray<int> inputs, bool isDepthReadOnly, bool isStencilReadOnly)
		{
			this.BeginSubPass(colors, inputs, isDepthReadOnly, isStencilReadOnly);
			return new ScopedSubPass(this);
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x0009BA90 File Offset: 0x00099C90
		public ScopedSubPass BeginScopedSubPass(Unity.Collections.NativeArray<int> colors, Unity.Collections.NativeArray<int> inputs, [Optional] bool isDepthStencilReadOnly)
		{
			this.BeginSubPass(colors, inputs, isDepthStencilReadOnly);
			return new ScopedSubPass(this);
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x0009BAB8 File Offset: 0x00099CB8
		public ScopedSubPass BeginScopedSubPass(Unity.Collections.NativeArray<int> colors, bool isDepthReadOnly, bool isStencilReadOnly)
		{
			this.BeginSubPass(colors, isDepthReadOnly, isStencilReadOnly);
			return new ScopedSubPass(this);
		}

		// Token: 0x06002FFD RID: 12285 RVA: 0x0009BAE0 File Offset: 0x00099CE0
		public ScopedSubPass BeginScopedSubPass(Unity.Collections.NativeArray<int> colors, [Optional] bool isDepthStencilReadOnly)
		{
			this.BeginSubPass(colors, isDepthStencilReadOnly);
			return new ScopedSubPass(this);
		}

		// Token: 0x06002FFE RID: 12286 RVA: 0x0000386C File Offset: 0x00001A6C
		public void DrawRenderers(CullingResults cullingResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, Unity.Collections.NativeArray<ShaderTagId> renderTypes, Unity.Collections.NativeArray<RenderStateBlock> stateBlocks)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x0009BB06 File Offset: 0x00099D06
		public void StereoEndRender(Camera camera)
		{
			this.StereoEndRender(camera, 0, true);
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x0009BB13 File Offset: 0x00099D13
		public void StereoEndRender(Camera camera, int eye)
		{
			this.StereoEndRender(camera, eye, true);
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x0009BB20 File Offset: 0x00099D20
		public void StereoEndRender(Camera camera, int eye, bool isFinalPass)
		{
			this.StereoEndRender_Internal(camera, eye, isFinalPass);
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x0009BB2D File Offset: 0x00099D2D
		public void StartMultiEye(Camera camera)
		{
			this.StartMultiEye(camera, 0);
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x0009BB39 File Offset: 0x00099D39
		public void StartMultiEye(Camera camera, int eye)
		{
			this.StartMultiEye_Internal(camera, eye);
		}

		// Token: 0x06003004 RID: 12292 RVA: 0x0009BB45 File Offset: 0x00099D45
		public void StopMultiEye(Camera camera)
		{
			this.StopMultiEye_Internal(camera);
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x0009BB50 File Offset: 0x00099D50
		public void DrawGizmos(Camera camera, GizmoSubset gizmoSubset)
		{
			this.DrawGizmos_Internal(camera, gizmoSubset);
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x0009BB5C File Offset: 0x00099D5C
		public void DrawUIOverlay(Camera camera)
		{
			this.DrawUIOverlay_Internal(camera);
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x0000854F File Offset: 0x0000674F
		public void Validate()
		{
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x0009BB68 File Offset: 0x00099D68
		public static bool operator ==(ScriptableRenderContext left, ScriptableRenderContext right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x0009BB84 File Offset: 0x00099D84
		public static bool operator !=(ScriptableRenderContext left, ScriptableRenderContext right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x0009BBA1 File Offset: 0x00099DA1
		public static void EmitGeometryForCamera(Camera camera)
		{
			ScriptableRenderContext.EmitGeometryForCameraDelegateField(IL2CPP.Il2CppObjectBaseToPtr(camera));
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x0009BBB6 File Offset: 0x00099DB6
		public void StereoEndRender_Internal(Camera camera, int eye, bool isFinalPass)
		{
			ScriptableRenderContext.StereoEndRender_Internal_Injected(ref this, camera, eye, isFinalPass);
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x0009BBC1 File Offset: 0x00099DC1
		public void StartMultiEye_Internal(Camera camera, int eye)
		{
			ScriptableRenderContext.StartMultiEye_Internal_Injected(ref this, camera, eye);
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x0009BBCB File Offset: 0x00099DCB
		public void StopMultiEye_Internal(Camera camera)
		{
			ScriptableRenderContext.StopMultiEye_Internal_Injected(ref this, camera);
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x0009BBD4 File Offset: 0x00099DD4
		public void DrawGizmos_Internal(Camera camera, GizmoSubset gizmoSubset)
		{
			ScriptableRenderContext.DrawGizmos_Internal_Injected(ref this, camera, gizmoSubset);
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x0009BBDE File Offset: 0x00099DDE
		public void DrawUIOverlay_Internal(Camera camera)
		{
			ScriptableRenderContext.DrawUIOverlay_Internal_Injected(ref this, camera);
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x0009BBE8 File Offset: 0x00099DE8
		public IntPtr Internal_GetPtr()
		{
			return this.m_Ptr;
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x0009BC00 File Offset: 0x00099E00
		public static void StereoEndRender_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera, int eye, bool isFinalPass)
		{
			ScriptableRenderContext.StereoEndRender_Internal_InjectedDelegateField(ref _unity_self, IL2CPP.Il2CppObjectBaseToPtr(camera), eye, isFinalPass);
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x0009BC21 File Offset: 0x00099E21
		public static void StartMultiEye_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera, int eye)
		{
			ScriptableRenderContext.StartMultiEye_Internal_InjectedDelegateField(ref _unity_self, IL2CPP.Il2CppObjectBaseToPtr(camera), eye);
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x0009BC3E File Offset: 0x00099E3E
		public static void StopMultiEye_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera)
		{
			ScriptableRenderContext.StopMultiEye_Internal_InjectedDelegateField(ref _unity_self, IL2CPP.Il2CppObjectBaseToPtr(camera));
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x0009BC57 File Offset: 0x00099E57
		public static void DrawGizmos_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera, GizmoSubset gizmoSubset)
		{
			ScriptableRenderContext.DrawGizmos_Internal_InjectedDelegateField(ref _unity_self, IL2CPP.Il2CppObjectBaseToPtr(camera), gizmoSubset);
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x0009BC74 File Offset: 0x00099E74
		public static void DrawUIOverlay_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera)
		{
			ScriptableRenderContext.DrawUIOverlay_Internal_InjectedDelegateField(ref _unity_self, IL2CPP.Il2CppObjectBaseToPtr(camera));
		}

		// Token: 0x04001E04 RID: 7684
		private static readonly IntPtr NativeFieldInfoPtr_kRenderTypeTag;

		// Token: 0x04001E05 RID: 7685
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04001E06 RID: 7686
		private static readonly IntPtr NativeMethodInfoPtr_BeginRenderPass_Internal_Private_Static_Void_IntPtr_Int32_Int32_Int32_IntPtr_Int32_Int32_0;

		// Token: 0x04001E07 RID: 7687
		private static readonly IntPtr NativeMethodInfoPtr_BeginSubPass_Internal_Private_Static_Void_IntPtr_IntPtr_Int32_IntPtr_Int32_Boolean_Boolean_0;

		// Token: 0x04001E08 RID: 7688
		private static readonly IntPtr NativeMethodInfoPtr_EndSubPass_Internal_Private_Static_Void_IntPtr_0;

		// Token: 0x04001E09 RID: 7689
		private static readonly IntPtr NativeMethodInfoPtr_EndRenderPass_Internal_Private_Static_Void_IntPtr_0;

		// Token: 0x04001E0A RID: 7690
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Cull_Private_Static_Void_byref_ScriptableCullingParameters_ScriptableRenderContext_IntPtr_0;

		// Token: 0x04001E0B RID: 7691
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSortSettings_Internal_Static_Void_Camera_byref_SortingSettings_0;

		// Token: 0x04001E0C RID: 7692
		private static readonly IntPtr NativeMethodInfoPtr_Submit_Internal_Private_Void_0;

		// Token: 0x04001E0D RID: 7693
		private static readonly IntPtr NativeMethodInfoPtr_SubmitForRenderPassValidation_Internal_Private_Boolean_0;

		// Token: 0x04001E0E RID: 7694
		private static readonly IntPtr NativeMethodInfoPtr_GetCameras_Internal_Private_Void_Type_Object_0;

		// Token: 0x04001E0F RID: 7695
		private static readonly IntPtr NativeMethodInfoPtr_DrawRenderers_Internal_Private_Void_IntPtr_byref_DrawingSettings_byref_FilteringSettings_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_0;

		// Token: 0x04001E10 RID: 7696
		private static readonly IntPtr NativeMethodInfoPtr_DrawShadows_Internal_Private_Void_IntPtr_0;

		// Token: 0x04001E11 RID: 7697
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCommandBuffer_Internal_Private_Void_CommandBuffer_0;

		// Token: 0x04001E12 RID: 7698
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCommandBufferAsync_Internal_Private_Void_CommandBuffer_ComputeQueueType_0;

		// Token: 0x04001E13 RID: 7699
		private static readonly IntPtr NativeMethodInfoPtr_SetupCameraProperties_Internal_Private_Void_Camera_Boolean_Int32_0;

		// Token: 0x04001E14 RID: 7700
		private static readonly IntPtr NativeMethodInfoPtr_DrawSkybox_Internal_Private_Void_Camera_0;

		// Token: 0x04001E15 RID: 7701
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnRenderObjectCallback_Internal_Private_Void_0;

		// Token: 0x04001E16 RID: 7702
		private static readonly IntPtr NativeMethodInfoPtr_DrawWireOverlay_Impl_Private_Void_Camera_0;

		// Token: 0x04001E17 RID: 7703
		private static readonly IntPtr NativeMethodInfoPtr_CreateRendererList_Internal_Private_RendererList_IntPtr_byref_DrawingSettings_byref_FilteringSettings_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_0;

		// Token: 0x04001E18 RID: 7704
		private static readonly IntPtr NativeMethodInfoPtr_PrepareRendererListsAsync_Internal_Private_Void_Object_0;

		// Token: 0x04001E19 RID: 7705
		private static readonly IntPtr NativeMethodInfoPtr_QueryRendererListStatus_Internal_Private_RendererListStatus_RendererList_0;

		// Token: 0x04001E1A RID: 7706
		private static readonly IntPtr NativeMethodInfoPtr_BeginRenderPass_Public_Void_Int32_Int32_Int32_NativeArray_1_AttachmentDescriptor_Int32_0;

		// Token: 0x04001E1B RID: 7707
		private static readonly IntPtr NativeMethodInfoPtr_BeginSubPass_Public_Void_NativeArray_1_Int32_NativeArray_1_Int32_Boolean_0;

		// Token: 0x04001E1C RID: 7708
		private static readonly IntPtr NativeMethodInfoPtr_BeginSubPass_Public_Void_NativeArray_1_Int32_Boolean_0;

		// Token: 0x04001E1D RID: 7709
		private static readonly IntPtr NativeMethodInfoPtr_EndSubPass_Public_Void_0;

		// Token: 0x04001E1E RID: 7710
		private static readonly IntPtr NativeMethodInfoPtr_EndRenderPass_Public_Void_0;

		// Token: 0x04001E1F RID: 7711
		private static readonly IntPtr NativeMethodInfoPtr_Submit_Public_Void_0;

		// Token: 0x04001E20 RID: 7712
		private static readonly IntPtr NativeMethodInfoPtr_SubmitForRenderPassValidation_Public_Boolean_0;

		// Token: 0x04001E21 RID: 7713
		private static readonly IntPtr NativeMethodInfoPtr_GetCameras_Internal_Void_List_1_Camera_0;

		// Token: 0x04001E22 RID: 7714
		private static readonly IntPtr NativeMethodInfoPtr_DrawRenderers_Public_Void_CullingResults_byref_DrawingSettings_byref_FilteringSettings_0;

		// Token: 0x04001E23 RID: 7715
		private static readonly IntPtr NativeMethodInfoPtr_DrawRenderers_Public_Void_CullingResults_byref_DrawingSettings_byref_FilteringSettings_byref_RenderStateBlock_0;

		// Token: 0x04001E24 RID: 7716
		private static readonly IntPtr NativeMethodInfoPtr_DrawRenderers_Public_Void_CullingResults_byref_DrawingSettings_byref_FilteringSettings_ShaderTagId_Boolean_NativeArray_1_ShaderTagId_NativeArray_1_RenderStateBlock_0;

		// Token: 0x04001E25 RID: 7717
		private static readonly IntPtr NativeMethodInfoPtr_DrawShadows_Public_Void_byref_ShadowDrawingSettings_0;

		// Token: 0x04001E26 RID: 7718
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCommandBuffer_Public_Void_CommandBuffer_0;

		// Token: 0x04001E27 RID: 7719
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCommandBufferAsync_Public_Void_CommandBuffer_ComputeQueueType_0;

		// Token: 0x04001E28 RID: 7720
		private static readonly IntPtr NativeMethodInfoPtr_SetupCameraProperties_Public_Void_Camera_Boolean_0;

		// Token: 0x04001E29 RID: 7721
		private static readonly IntPtr NativeMethodInfoPtr_SetupCameraProperties_Public_Void_Camera_Boolean_Int32_0;

		// Token: 0x04001E2A RID: 7722
		private static readonly IntPtr NativeMethodInfoPtr_DrawSkybox_Public_Void_Camera_0;

		// Token: 0x04001E2B RID: 7723
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnRenderObjectCallback_Public_Void_0;

		// Token: 0x04001E2C RID: 7724
		private static readonly IntPtr NativeMethodInfoPtr_DrawWireOverlay_Public_Void_Camera_0;

		// Token: 0x04001E2D RID: 7725
		private static readonly IntPtr NativeMethodInfoPtr_Cull_Public_CullingResults_byref_ScriptableCullingParameters_0;

		// Token: 0x04001E2E RID: 7726
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ScriptableRenderContext_0;

		// Token: 0x04001E2F RID: 7727
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001E30 RID: 7728
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001E31 RID: 7729
		private static readonly IntPtr NativeMethodInfoPtr_CreateRendererList_Public_RendererList_RendererListDesc_0;

		// Token: 0x04001E32 RID: 7730
		private static readonly IntPtr NativeMethodInfoPtr_PrepareRendererListsAsync_Public_Void_List_1_RendererList_0;

		// Token: 0x04001E33 RID: 7731
		private static readonly IntPtr NativeMethodInfoPtr_QueryRendererListStatus_Public_RendererListStatus_RendererList_0;

		// Token: 0x04001E34 RID: 7732
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Cull_Injected_Private_Static_Void_byref_ScriptableCullingParameters_byref_ScriptableRenderContext_IntPtr_0;

		// Token: 0x04001E35 RID: 7733
		private static readonly IntPtr NativeMethodInfoPtr_Submit_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_0;

		// Token: 0x04001E36 RID: 7734
		private static readonly IntPtr NativeMethodInfoPtr_SubmitForRenderPassValidation_Internal_Injected_Private_Static_Boolean_byref_ScriptableRenderContext_0;

		// Token: 0x04001E37 RID: 7735
		private static readonly IntPtr NativeMethodInfoPtr_GetCameras_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Type_Object_0;

		// Token: 0x04001E38 RID: 7736
		private static readonly IntPtr NativeMethodInfoPtr_DrawRenderers_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_IntPtr_byref_DrawingSettings_byref_FilteringSettings_byref_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_0;

		// Token: 0x04001E39 RID: 7737
		private static readonly IntPtr NativeMethodInfoPtr_DrawShadows_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_IntPtr_0;

		// Token: 0x04001E3A RID: 7738
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCommandBuffer_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_CommandBuffer_0;

		// Token: 0x04001E3B RID: 7739
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCommandBufferAsync_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_CommandBuffer_ComputeQueueType_0;

		// Token: 0x04001E3C RID: 7740
		private static readonly IntPtr NativeMethodInfoPtr_SetupCameraProperties_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Camera_Boolean_Int32_0;

		// Token: 0x04001E3D RID: 7741
		private static readonly IntPtr NativeMethodInfoPtr_DrawSkybox_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Camera_0;

		// Token: 0x04001E3E RID: 7742
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnRenderObjectCallback_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_0;

		// Token: 0x04001E3F RID: 7743
		private static readonly IntPtr NativeMethodInfoPtr_DrawWireOverlay_Impl_Injected_Private_Static_Void_byref_ScriptableRenderContext_Camera_0;

		// Token: 0x04001E40 RID: 7744
		private static readonly IntPtr NativeMethodInfoPtr_CreateRendererList_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_IntPtr_byref_DrawingSettings_byref_FilteringSettings_byref_ShaderTagId_Boolean_IntPtr_IntPtr_Int32_byref_RendererList_0;

		// Token: 0x04001E41 RID: 7745
		private static readonly IntPtr NativeMethodInfoPtr_PrepareRendererListsAsync_Internal_Injected_Private_Static_Void_byref_ScriptableRenderContext_Object_0;

		// Token: 0x04001E42 RID: 7746
		private static readonly IntPtr NativeMethodInfoPtr_QueryRendererListStatus_Internal_Injected_Private_Static_RendererListStatus_byref_ScriptableRenderContext_byref_RendererList_0;

		// Token: 0x04001E43 RID: 7747
		[FieldOffset(0)]
		public IntPtr m_Ptr;

		// Token: 0x04001E44 RID: 7748
		private static readonly ScriptableRenderContext.EmitGeometryForCameraDelegate EmitGeometryForCameraDelegateField;

		// Token: 0x04001E45 RID: 7749
		private static readonly ScriptableRenderContext.StereoEndRender_Internal_InjectedDelegate StereoEndRender_Internal_InjectedDelegateField;

		// Token: 0x04001E46 RID: 7750
		private static readonly ScriptableRenderContext.StartMultiEye_Internal_InjectedDelegate StartMultiEye_Internal_InjectedDelegateField;

		// Token: 0x04001E47 RID: 7751
		private static readonly ScriptableRenderContext.StopMultiEye_Internal_InjectedDelegate StopMultiEye_Internal_InjectedDelegateField;

		// Token: 0x04001E48 RID: 7752
		private static readonly ScriptableRenderContext.DrawGizmos_Internal_InjectedDelegate DrawGizmos_Internal_InjectedDelegateField;

		// Token: 0x04001E49 RID: 7753
		private static readonly ScriptableRenderContext.DrawUIOverlay_Internal_InjectedDelegate DrawUIOverlay_Internal_InjectedDelegateField;

		// Token: 0x020008F2 RID: 2290
		// (Invoke) Token: 0x06003017 RID: 12311
		private delegate void EmitGeometryForCameraDelegate(IntPtr camera);

		// Token: 0x020008F3 RID: 2291
		// (Invoke) Token: 0x06003019 RID: 12313
		private delegate void StereoEndRender_Internal_InjectedDelegate(IntPtr _unity_self, IntPtr camera, int eye, bool isFinalPass);

		// Token: 0x020008F4 RID: 2292
		// (Invoke) Token: 0x0600301B RID: 12315
		private delegate void StartMultiEye_Internal_InjectedDelegate(IntPtr _unity_self, IntPtr camera, int eye);

		// Token: 0x020008F5 RID: 2293
		// (Invoke) Token: 0x0600301D RID: 12317
		private delegate void StopMultiEye_Internal_InjectedDelegate(IntPtr _unity_self, IntPtr camera);

		// Token: 0x020008F6 RID: 2294
		// (Invoke) Token: 0x0600301F RID: 12319
		private delegate void DrawGizmos_Internal_InjectedDelegate(IntPtr _unity_self, IntPtr camera, GizmoSubset gizmoSubset);

		// Token: 0x020008F7 RID: 2295
		// (Invoke) Token: 0x06003021 RID: 12321
		private delegate void DrawUIOverlay_Internal_InjectedDelegate(IntPtr _unity_self, IntPtr camera);
	}
}
