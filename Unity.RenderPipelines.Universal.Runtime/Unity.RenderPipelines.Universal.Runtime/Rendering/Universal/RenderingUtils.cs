using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000137 RID: 311
	public static class RenderingUtils : Object
	{
		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x0005059C File Offset: 0x0004E79C
		public unsafe static AttachmentDescriptor emptyAttachment
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735547, XrefRangeEnd = 735551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_get_emptyAttachment_Internal_Static_get_AttachmentDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060011D4 RID: 4564 RVA: 0x000505E0 File Offset: 0x0004E7E0
		public unsafe static Mesh fullscreenMesh
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 735616, RefRangeEnd = 735627, XrefRangeStart = 735551, XrefRangeEnd = 735616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_get_fullscreenMesh_Public_Static_get_Mesh_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x00050628 File Offset: 0x0004E828
		public unsafe static bool useStructuredBuffer
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_get_useStructuredBuffer_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x0005066C File Offset: 0x0004E86C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 735627, RefRangeEnd = 735628, XrefRangeStart = 735627, XrefRangeEnd = 735627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsLightLayers(GraphicsDeviceType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_SupportsLightLayers_Internal_Static_Boolean_GraphicsDeviceType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x000506C0 File Offset: 0x0004E8C0
		public unsafe static Material errorMaterial
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 735652, RefRangeEnd = 735654, XrefRangeStart = 735628, XrefRangeEnd = 735652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_get_errorMaterial_Private_Static_get_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00050708 File Offset: 0x0004E908
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 735675, RefRangeEnd = 735678, XrefRangeStart = 735654, XrefRangeEnd = 735675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetViewAndProjectionMatrices(CommandBuffer cmd, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix, bool setInverseMatrices)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viewMatrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref projectionMatrix;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref setInverseMatrices;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_SetViewAndProjectionMatrices_Public_Static_Void_CommandBuffer_Matrix4x4_Matrix4x4_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x0005078C File Offset: 0x0004E98C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 735720, RefRangeEnd = 735721, XrefRangeStart = 735678, XrefRangeEnd = 735720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetStereoViewAndProjectionMatrices(CommandBuffer cmd, Il2CppStructArray<Matrix4x4> viewMatrix, Il2CppStructArray<Matrix4x4> projMatrix, Il2CppStructArray<Matrix4x4> cameraProjMatrix, bool setInverseMatrices)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(viewMatrix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(projMatrix);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraProjMatrix);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref setInverseMatrices;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_SetStereoViewAndProjectionMatrices_Internal_Static_Void_CommandBuffer_Il2CppStructArray_1_Matrix4x4_Il2CppStructArray_1_Matrix4x4_Il2CppStructArray_1_Matrix4x4_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00050834 File Offset: 0x0004EA34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 735734, RefRangeEnd = 735735, XrefRangeStart = 735721, XrefRangeEnd = 735734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetScaleBiasRt(CommandBuffer cmd, [In] ref RenderingData renderingData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_SetScaleBiasRt_Internal_Static_Void_CommandBuffer_byref_RenderingData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x00050898 File Offset: 0x0004EA98
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 735743, RefRangeEnd = 735749, XrefRangeStart = 735735, XrefRangeEnd = 735743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int passIndex = 0, bool useDrawProcedural = false, RenderBufferLoadAction colorLoadAction = RenderBufferLoadAction.Load, RenderBufferStoreAction colorStoreAction = RenderBufferStoreAction.Store, RenderBufferLoadAction depthLoadAction = RenderBufferLoadAction.Load, RenderBufferStoreAction depthStoreAction = RenderBufferStoreAction.Store)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref source;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passIndex;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useDrawProcedural;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_Blit_Internal_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_Boolean_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00050994 File Offset: 0x0004EB94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735749, XrefRangeEnd = 735791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderObjectsWithError(ScriptableRenderContext context, ref CullingResults cullResults, Camera camera, FilteringSettings filterSettings, SortingCriteria sortFlags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cullResults;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filterSettings;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_RenderObjectsWithError_Internal_Static_Void_ScriptableRenderContext_byref_CullingResults_Camera_FilteringSettings_SortingCriteria_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00050A2C File Offset: 0x0004EC2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 735803, RefRangeEnd = 735804, XrefRangeStart = 735791, XrefRangeEnd = 735803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearSystemInfoCache()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_ClearSystemInfoCache_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00050A60 File Offset: 0x0004EC60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 735818, RefRangeEnd = 735820, XrefRangeStart = 735804, XrefRangeEnd = 735818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsRenderTextureFormat(RenderTextureFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_SupportsRenderTextureFormat_Public_Static_Boolean_RenderTextureFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00050AB4 File Offset: 0x0004ECB4
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 735837, RefRangeEnd = 735849, XrefRangeStart = 735820, XrefRangeEnd = 735837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsGraphicsFormat(GraphicsFormat format, FormatUsage usage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref usage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_SupportsGraphicsFormat_Public_Static_Boolean_GraphicsFormat_FormatUsage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x00050B1C File Offset: 0x0004ED1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735849, XrefRangeEnd = 735851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLastValidColorBufferIndex(Il2CppStructArray<RenderTargetIdentifier> colorBuffers)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_GetLastValidColorBufferIndex_Internal_Static_Int32_Il2CppStructArray_1_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00050B74 File Offset: 0x0004ED74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 735854, RefRangeEnd = 735857, XrefRangeStart = 735851, XrefRangeEnd = 735854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetValidColorBufferCount(Il2CppStructArray<RenderTargetIdentifier> colorBuffers)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_GetValidColorBufferCount_Internal_Static_UInt32_Il2CppStructArray_1_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00050BCC File Offset: 0x0004EDCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 735863, RefRangeEnd = 735864, XrefRangeStart = 735857, XrefRangeEnd = 735863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMRT(Il2CppStructArray<RenderTargetIdentifier> colorBuffers)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colorBuffers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_IsMRT_Internal_Static_Boolean_Il2CppStructArray_1_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00050C24 File Offset: 0x0004EE24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735864, XrefRangeEnd = 735866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Contains(Il2CppStructArray<RenderTargetIdentifier> source, RenderTargetIdentifier value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_Contains_Internal_Static_Boolean_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00050C90 File Offset: 0x0004EE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735866, XrefRangeEnd = 735868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOf(Il2CppStructArray<RenderTargetIdentifier> source, RenderTargetIdentifier value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_IndexOf_Internal_Static_Int32_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00050CFC File Offset: 0x0004EEFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735868, XrefRangeEnd = 735872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint CountDistinct(Il2CppStructArray<RenderTargetIdentifier> source, RenderTargetIdentifier value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_CountDistinct_Internal_Static_UInt32_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x00050D68 File Offset: 0x0004EF68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735872, XrefRangeEnd = 735874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LastValid(Il2CppStructArray<RenderTargetIdentifier> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_LastValid_Internal_Static_Int32_Il2CppStructArray_1_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00050DC0 File Offset: 0x0004EFC0
		[CallerCount(0)]
		public unsafe static bool Contains(ClearFlag a, ClearFlag b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_Contains_Internal_Static_Boolean_ClearFlag_ClearFlag_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x00050E28 File Offset: 0x0004F028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735874, XrefRangeEnd = 735876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SequenceEqual(Il2CppStructArray<RenderTargetIdentifier> left, Il2CppStructArray<RenderTargetIdentifier> right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.NativeMethodInfoPtr_SequenceEqual_Internal_Static_Boolean_Il2CppStructArray_1_RenderTargetIdentifier_Il2CppStructArray_1_RenderTargetIdentifier_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x00050E98 File Offset: 0x0004F098
		// Note: this type is marked as 'beforefieldinit'.
		static RenderingUtils()
		{
			Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "RenderingUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr);
			RenderingUtils.NativeFieldInfoPtr_m_LegacyShaderPassNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "m_LegacyShaderPassNames");
			RenderingUtils.NativeFieldInfoPtr_s_EmptyAttachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "s_EmptyAttachment");
			RenderingUtils.NativeFieldInfoPtr_s_FullscreenMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "s_FullscreenMesh");
			RenderingUtils.NativeFieldInfoPtr_s_ErrorMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "s_ErrorMaterial");
			RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_V = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "UNITY_STEREO_MATRIX_V");
			RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "UNITY_STEREO_MATRIX_IV");
			RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_P = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "UNITY_STEREO_MATRIX_P");
			RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "UNITY_STEREO_MATRIX_IP");
			RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_VP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "UNITY_STEREO_MATRIX_VP");
			RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IVP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "UNITY_STEREO_MATRIX_IVP");
			RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_CAMERA_PROJECTION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "UNITY_STEREO_CAMERA_PROJECTION");
			RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_CAMERA_INV_PROJECTION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "UNITY_STEREO_CAMERA_INV_PROJECTION");
			RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_VECTOR_CAMPOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "UNITY_STEREO_VECTOR_CAMPOS");
			RenderingUtils.NativeFieldInfoPtr_stereoConstants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "stereoConstants");
			RenderingUtils.NativeFieldInfoPtr_m_RenderTextureFormatSupport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "m_RenderTextureFormatSupport");
			RenderingUtils.NativeFieldInfoPtr_m_GraphicsFormatSupport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "m_GraphicsFormatSupport");
			RenderingUtils.NativeMethodInfoPtr_get_emptyAttachment_Internal_Static_get_AttachmentDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664973);
			RenderingUtils.NativeMethodInfoPtr_get_fullscreenMesh_Public_Static_get_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664974);
			RenderingUtils.NativeMethodInfoPtr_get_useStructuredBuffer_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664975);
			RenderingUtils.NativeMethodInfoPtr_SupportsLightLayers_Internal_Static_Boolean_GraphicsDeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664976);
			RenderingUtils.NativeMethodInfoPtr_get_errorMaterial_Private_Static_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664977);
			RenderingUtils.NativeMethodInfoPtr_SetViewAndProjectionMatrices_Public_Static_Void_CommandBuffer_Matrix4x4_Matrix4x4_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664978);
			RenderingUtils.NativeMethodInfoPtr_SetStereoViewAndProjectionMatrices_Internal_Static_Void_CommandBuffer_Il2CppStructArray_1_Matrix4x4_Il2CppStructArray_1_Matrix4x4_Il2CppStructArray_1_Matrix4x4_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664979);
			RenderingUtils.NativeMethodInfoPtr_SetScaleBiasRt_Internal_Static_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664980);
			RenderingUtils.NativeMethodInfoPtr_Blit_Internal_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_Boolean_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664981);
			RenderingUtils.NativeMethodInfoPtr_RenderObjectsWithError_Internal_Static_Void_ScriptableRenderContext_byref_CullingResults_Camera_FilteringSettings_SortingCriteria_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664982);
			RenderingUtils.NativeMethodInfoPtr_ClearSystemInfoCache_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664983);
			RenderingUtils.NativeMethodInfoPtr_SupportsRenderTextureFormat_Public_Static_Boolean_RenderTextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664984);
			RenderingUtils.NativeMethodInfoPtr_SupportsGraphicsFormat_Public_Static_Boolean_GraphicsFormat_FormatUsage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664985);
			RenderingUtils.NativeMethodInfoPtr_GetLastValidColorBufferIndex_Internal_Static_Int32_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664986);
			RenderingUtils.NativeMethodInfoPtr_GetValidColorBufferCount_Internal_Static_UInt32_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664987);
			RenderingUtils.NativeMethodInfoPtr_IsMRT_Internal_Static_Boolean_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664988);
			RenderingUtils.NativeMethodInfoPtr_Contains_Internal_Static_Boolean_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664989);
			RenderingUtils.NativeMethodInfoPtr_IndexOf_Internal_Static_Int32_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664990);
			RenderingUtils.NativeMethodInfoPtr_CountDistinct_Internal_Static_UInt32_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664991);
			RenderingUtils.NativeMethodInfoPtr_LastValid_Internal_Static_Int32_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664992);
			RenderingUtils.NativeMethodInfoPtr_Contains_Internal_Static_Boolean_ClearFlag_ClearFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664993);
			RenderingUtils.NativeMethodInfoPtr_SequenceEqual_Internal_Static_Boolean_Il2CppStructArray_1_RenderTargetIdentifier_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, 100664994);
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public RenderingUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x000511C0 File Offset: 0x0004F3C0
		// (set) Token: 0x060011EC RID: 4588 RVA: 0x000511EB File Offset: 0x0004F3EB
		public unsafe static List<ShaderTagId> m_LegacyShaderPassNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_m_LegacyShaderPassNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ShaderTagId>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_m_LegacyShaderPassNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x00051200 File Offset: 0x0004F400
		// (set) Token: 0x060011EE RID: 4590 RVA: 0x0005121E File Offset: 0x0004F41E
		public unsafe static AttachmentDescriptor s_EmptyAttachment
		{
			get
			{
				AttachmentDescriptor attachmentDescriptor;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_s_EmptyAttachment, (void*)(&attachmentDescriptor));
				return attachmentDescriptor;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_s_EmptyAttachment, (void*)(&value));
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x060011EF RID: 4591 RVA: 0x00051230 File Offset: 0x0004F430
		// (set) Token: 0x060011F0 RID: 4592 RVA: 0x0005125B File Offset: 0x0004F45B
		public unsafe static Mesh s_FullscreenMesh
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_s_FullscreenMesh, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_s_FullscreenMesh, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x00051270 File Offset: 0x0004F470
		// (set) Token: 0x060011F2 RID: 4594 RVA: 0x0005129B File Offset: 0x0004F49B
		public unsafe static Material s_ErrorMaterial
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_s_ErrorMaterial, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_s_ErrorMaterial, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x000512B0 File Offset: 0x0004F4B0
		// (set) Token: 0x060011F4 RID: 4596 RVA: 0x000512CE File Offset: 0x0004F4CE
		public unsafe static int UNITY_STEREO_MATRIX_V
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_V, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_V, (void*)(&value));
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x000512E0 File Offset: 0x0004F4E0
		// (set) Token: 0x060011F6 RID: 4598 RVA: 0x000512FE File Offset: 0x0004F4FE
		public unsafe static int UNITY_STEREO_MATRIX_IV
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IV, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IV, (void*)(&value));
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x00051310 File Offset: 0x0004F510
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x0005132E File Offset: 0x0004F52E
		public unsafe static int UNITY_STEREO_MATRIX_P
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_P, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_P, (void*)(&value));
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00051340 File Offset: 0x0004F540
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x0005135E File Offset: 0x0004F55E
		public unsafe static int UNITY_STEREO_MATRIX_IP
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IP, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IP, (void*)(&value));
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x00051370 File Offset: 0x0004F570
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x0005138E File Offset: 0x0004F58E
		public unsafe static int UNITY_STEREO_MATRIX_VP
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_VP, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_VP, (void*)(&value));
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x000513A0 File Offset: 0x0004F5A0
		// (set) Token: 0x060011FE RID: 4606 RVA: 0x000513BE File Offset: 0x0004F5BE
		public unsafe static int UNITY_STEREO_MATRIX_IVP
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IVP, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IVP, (void*)(&value));
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x000513D0 File Offset: 0x0004F5D0
		// (set) Token: 0x06001200 RID: 4608 RVA: 0x000513EE File Offset: 0x0004F5EE
		public unsafe static int UNITY_STEREO_CAMERA_PROJECTION
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_CAMERA_PROJECTION, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_CAMERA_PROJECTION, (void*)(&value));
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x00051400 File Offset: 0x0004F600
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x0005141E File Offset: 0x0004F61E
		public unsafe static int UNITY_STEREO_CAMERA_INV_PROJECTION
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_CAMERA_INV_PROJECTION, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_CAMERA_INV_PROJECTION, (void*)(&value));
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x00051430 File Offset: 0x0004F630
		// (set) Token: 0x06001204 RID: 4612 RVA: 0x0005144E File Offset: 0x0004F64E
		public unsafe static int UNITY_STEREO_VECTOR_CAMPOS
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_VECTOR_CAMPOS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_UNITY_STEREO_VECTOR_CAMPOS, (void*)(&value));
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x00051460 File Offset: 0x0004F660
		// (set) Token: 0x06001206 RID: 4614 RVA: 0x0005148B File Offset: 0x0004F68B
		public unsafe static RenderingUtils.StereoConstants stereoConstants
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_stereoConstants, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderingUtils.StereoConstants>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_stereoConstants, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x000514A0 File Offset: 0x0004F6A0
		// (set) Token: 0x06001208 RID: 4616 RVA: 0x000514CB File Offset: 0x0004F6CB
		public unsafe static Dictionary<RenderTextureFormat, bool> m_RenderTextureFormatSupport
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_m_RenderTextureFormatSupport, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<RenderTextureFormat, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_m_RenderTextureFormatSupport, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x000514E0 File Offset: 0x0004F6E0
		// (set) Token: 0x0600120A RID: 4618 RVA: 0x0005150B File Offset: 0x0004F70B
		public unsafe static Dictionary<GraphicsFormat, Dictionary<FormatUsage, bool>> m_GraphicsFormatSupport
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderingUtils.NativeFieldInfoPtr_m_GraphicsFormatSupport, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<GraphicsFormat, Dictionary<FormatUsage, bool>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderingUtils.NativeFieldInfoPtr_m_GraphicsFormatSupport, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CB8 RID: 3256
		private static readonly IntPtr NativeFieldInfoPtr_m_LegacyShaderPassNames;

		// Token: 0x04000CB9 RID: 3257
		private static readonly IntPtr NativeFieldInfoPtr_s_EmptyAttachment;

		// Token: 0x04000CBA RID: 3258
		private static readonly IntPtr NativeFieldInfoPtr_s_FullscreenMesh;

		// Token: 0x04000CBB RID: 3259
		private static readonly IntPtr NativeFieldInfoPtr_s_ErrorMaterial;

		// Token: 0x04000CBC RID: 3260
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_V;

		// Token: 0x04000CBD RID: 3261
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IV;

		// Token: 0x04000CBE RID: 3262
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_P;

		// Token: 0x04000CBF RID: 3263
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IP;

		// Token: 0x04000CC0 RID: 3264
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_VP;

		// Token: 0x04000CC1 RID: 3265
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_MATRIX_IVP;

		// Token: 0x04000CC2 RID: 3266
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_CAMERA_PROJECTION;

		// Token: 0x04000CC3 RID: 3267
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_CAMERA_INV_PROJECTION;

		// Token: 0x04000CC4 RID: 3268
		private static readonly IntPtr NativeFieldInfoPtr_UNITY_STEREO_VECTOR_CAMPOS;

		// Token: 0x04000CC5 RID: 3269
		private static readonly IntPtr NativeFieldInfoPtr_stereoConstants;

		// Token: 0x04000CC6 RID: 3270
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderTextureFormatSupport;

		// Token: 0x04000CC7 RID: 3271
		private static readonly IntPtr NativeFieldInfoPtr_m_GraphicsFormatSupport;

		// Token: 0x04000CC8 RID: 3272
		private static readonly IntPtr NativeMethodInfoPtr_get_emptyAttachment_Internal_Static_get_AttachmentDescriptor_0;

		// Token: 0x04000CC9 RID: 3273
		private static readonly IntPtr NativeMethodInfoPtr_get_fullscreenMesh_Public_Static_get_Mesh_0;

		// Token: 0x04000CCA RID: 3274
		private static readonly IntPtr NativeMethodInfoPtr_get_useStructuredBuffer_Internal_Static_get_Boolean_0;

		// Token: 0x04000CCB RID: 3275
		private static readonly IntPtr NativeMethodInfoPtr_SupportsLightLayers_Internal_Static_Boolean_GraphicsDeviceType_0;

		// Token: 0x04000CCC RID: 3276
		private static readonly IntPtr NativeMethodInfoPtr_get_errorMaterial_Private_Static_get_Material_0;

		// Token: 0x04000CCD RID: 3277
		private static readonly IntPtr NativeMethodInfoPtr_SetViewAndProjectionMatrices_Public_Static_Void_CommandBuffer_Matrix4x4_Matrix4x4_Boolean_0;

		// Token: 0x04000CCE RID: 3278
		private static readonly IntPtr NativeMethodInfoPtr_SetStereoViewAndProjectionMatrices_Internal_Static_Void_CommandBuffer_Il2CppStructArray_1_Matrix4x4_Il2CppStructArray_1_Matrix4x4_Il2CppStructArray_1_Matrix4x4_Boolean_0;

		// Token: 0x04000CCF RID: 3279
		private static readonly IntPtr NativeMethodInfoPtr_SetScaleBiasRt_Internal_Static_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x04000CD0 RID: 3280
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Internal_Static_Void_CommandBuffer_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_Boolean_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0;

		// Token: 0x04000CD1 RID: 3281
		private static readonly IntPtr NativeMethodInfoPtr_RenderObjectsWithError_Internal_Static_Void_ScriptableRenderContext_byref_CullingResults_Camera_FilteringSettings_SortingCriteria_0;

		// Token: 0x04000CD2 RID: 3282
		private static readonly IntPtr NativeMethodInfoPtr_ClearSystemInfoCache_Internal_Static_Void_0;

		// Token: 0x04000CD3 RID: 3283
		private static readonly IntPtr NativeMethodInfoPtr_SupportsRenderTextureFormat_Public_Static_Boolean_RenderTextureFormat_0;

		// Token: 0x04000CD4 RID: 3284
		private static readonly IntPtr NativeMethodInfoPtr_SupportsGraphicsFormat_Public_Static_Boolean_GraphicsFormat_FormatUsage_0;

		// Token: 0x04000CD5 RID: 3285
		private static readonly IntPtr NativeMethodInfoPtr_GetLastValidColorBufferIndex_Internal_Static_Int32_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x04000CD6 RID: 3286
		private static readonly IntPtr NativeMethodInfoPtr_GetValidColorBufferCount_Internal_Static_UInt32_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x04000CD7 RID: 3287
		private static readonly IntPtr NativeMethodInfoPtr_IsMRT_Internal_Static_Boolean_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x04000CD8 RID: 3288
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Internal_Static_Boolean_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x04000CD9 RID: 3289
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Internal_Static_Int32_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x04000CDA RID: 3290
		private static readonly IntPtr NativeMethodInfoPtr_CountDistinct_Internal_Static_UInt32_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x04000CDB RID: 3291
		private static readonly IntPtr NativeMethodInfoPtr_LastValid_Internal_Static_Int32_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x04000CDC RID: 3292
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Internal_Static_Boolean_ClearFlag_ClearFlag_0;

		// Token: 0x04000CDD RID: 3293
		private static readonly IntPtr NativeMethodInfoPtr_SequenceEqual_Internal_Static_Boolean_Il2CppStructArray_1_RenderTargetIdentifier_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x02000138 RID: 312
		public class StereoConstants : Object
		{
			// Token: 0x0600120B RID: 4619 RVA: 0x00051520 File Offset: 0x0004F720
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 735526, XrefRangeEnd = 735547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StereoConstants()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderingUtils.StereoConstants.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600120C RID: 4620 RVA: 0x0005156C File Offset: 0x0004F76C
			// Note: this type is marked as 'beforefieldinit'.
			static StereoConstants()
			{
				Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderingUtils>.NativeClassPtr, "StereoConstants");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr);
				RenderingUtils.StereoConstants.NativeFieldInfoPtr_viewProjMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr, "viewProjMatrix");
				RenderingUtils.StereoConstants.NativeFieldInfoPtr_invViewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr, "invViewMatrix");
				RenderingUtils.StereoConstants.NativeFieldInfoPtr_invProjMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr, "invProjMatrix");
				RenderingUtils.StereoConstants.NativeFieldInfoPtr_invViewProjMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr, "invViewProjMatrix");
				RenderingUtils.StereoConstants.NativeFieldInfoPtr_invCameraProjMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr, "invCameraProjMatrix");
				RenderingUtils.StereoConstants.NativeFieldInfoPtr_worldSpaceCameraPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr, "worldSpaceCameraPos");
				RenderingUtils.StereoConstants.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderingUtils.StereoConstants>.NativeClassPtr, 100664996);
			}

			// Token: 0x0600120D RID: 4621 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public StereoConstants(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000649 RID: 1609
			// (get) Token: 0x0600120E RID: 4622 RVA: 0x00051624 File Offset: 0x0004F824
			// (set) Token: 0x0600120F RID: 4623 RVA: 0x00051658 File Offset: 0x0004F858
			public unsafe Il2CppStructArray<Matrix4x4> viewProjMatrix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_viewProjMatrix);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_viewProjMatrix), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700064A RID: 1610
			// (get) Token: 0x06001210 RID: 4624 RVA: 0x00051680 File Offset: 0x0004F880
			// (set) Token: 0x06001211 RID: 4625 RVA: 0x000516B4 File Offset: 0x0004F8B4
			public unsafe Il2CppStructArray<Matrix4x4> invViewMatrix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_invViewMatrix);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_invViewMatrix), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700064B RID: 1611
			// (get) Token: 0x06001212 RID: 4626 RVA: 0x000516DC File Offset: 0x0004F8DC
			// (set) Token: 0x06001213 RID: 4627 RVA: 0x00051710 File Offset: 0x0004F910
			public unsafe Il2CppStructArray<Matrix4x4> invProjMatrix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_invProjMatrix);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_invProjMatrix), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700064C RID: 1612
			// (get) Token: 0x06001214 RID: 4628 RVA: 0x00051738 File Offset: 0x0004F938
			// (set) Token: 0x06001215 RID: 4629 RVA: 0x0005176C File Offset: 0x0004F96C
			public unsafe Il2CppStructArray<Matrix4x4> invViewProjMatrix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_invViewProjMatrix);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_invViewProjMatrix), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700064D RID: 1613
			// (get) Token: 0x06001216 RID: 4630 RVA: 0x00051794 File Offset: 0x0004F994
			// (set) Token: 0x06001217 RID: 4631 RVA: 0x000517C8 File Offset: 0x0004F9C8
			public unsafe Il2CppStructArray<Matrix4x4> invCameraProjMatrix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_invCameraProjMatrix);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_invCameraProjMatrix), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700064E RID: 1614
			// (get) Token: 0x06001218 RID: 4632 RVA: 0x000517F0 File Offset: 0x0004F9F0
			// (set) Token: 0x06001219 RID: 4633 RVA: 0x00051824 File Offset: 0x0004FA24
			public unsafe Il2CppStructArray<Vector4> worldSpaceCameraPos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_worldSpaceCameraPos);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingUtils.StereoConstants.NativeFieldInfoPtr_worldSpaceCameraPos), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000CDE RID: 3294
			private static readonly IntPtr NativeFieldInfoPtr_viewProjMatrix;

			// Token: 0x04000CDF RID: 3295
			private static readonly IntPtr NativeFieldInfoPtr_invViewMatrix;

			// Token: 0x04000CE0 RID: 3296
			private static readonly IntPtr NativeFieldInfoPtr_invProjMatrix;

			// Token: 0x04000CE1 RID: 3297
			private static readonly IntPtr NativeFieldInfoPtr_invViewProjMatrix;

			// Token: 0x04000CE2 RID: 3298
			private static readonly IntPtr NativeFieldInfoPtr_invCameraProjMatrix;

			// Token: 0x04000CE3 RID: 3299
			private static readonly IntPtr NativeFieldInfoPtr_worldSpaceCameraPos;

			// Token: 0x04000CE4 RID: 3300
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
