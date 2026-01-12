using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR.Implementation
{
	// Token: 0x02000349 RID: 841
	public static class CommandGenerator : Object
	{
		// Token: 0x06002CF0 RID: 11504 RVA: 0x000D170C File Offset: 0x000CF90C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 670521, RefRangeEnd = 670523, XrefRangeStart = 670503, XrefRangeEnd = 670521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetVerticesTransformInfo(VisualElement ve, out Matrix4x4 transform)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &transform;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_GetVerticesTransformInfo_Private_Static_Void_VisualElement_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000D176C File Offset: 0x000CF96C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670533, RefRangeEnd = 670534, XrefRangeStart = 670523, XrefRangeEnd = 670533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ComputeTransformMatrix(VisualElement ve, VisualElement ancestor, out Matrix4x4 result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ancestor);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_ComputeTransformMatrix_Internal_Static_Void_VisualElement_VisualElement_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x000D17E4 File Offset: 0x000CF9E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 670538, RefRangeEnd = 670540, XrefRangeStart = 670534, XrefRangeEnd = 670538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsParentOrAncestorOf(this VisualElement ve, VisualElement child)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(child);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_IsParentOrAncestorOf_Private_Static_Boolean_VisualElement_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x000D1854 File Offset: 0x000CFA54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670826, RefRangeEnd = 670827, XrefRangeStart = 670540, XrefRangeEnd = 670826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UIRStylePainter.ClosingInfo PaintElement(RenderChain renderChain, VisualElement ve, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_PaintElement_Public_Static_ClosingInfo_RenderChain_VisualElement_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new UIRStylePainter.ClosingInfo(intPtr);
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x000D18D4 File Offset: 0x000CFAD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670827, XrefRangeEnd = 670865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material CreateBlitShader(float colorConversion)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorConversion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_CreateBlitShader_Private_Static_Material_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000D1930 File Offset: 0x000CFB30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670877, RefRangeEnd = 670878, XrefRangeStart = 670865, XrefRangeEnd = 670877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetBlitMaterial(VisualElement.RenderTargetMode mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_GetBlitMaterial_Private_Static_Material_RenderTargetMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000D198C File Offset: 0x000CFB8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670902, RefRangeEnd = 670903, XrefRangeStart = 670878, XrefRangeEnd = 670902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClosePaintElement(VisualElement ve, UIRStylePainter.ClosingInfo closingInfo, RenderChain renderChain, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(closingInfo));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_ClosePaintElement_Public_Static_Void_VisualElement_ClosingInfo_RenderChain_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000D1A20 File Offset: 0x000CFC20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670903, XrefRangeEnd = 670905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateOrAllocate(ref MeshHandle data, int vertexCount, int indexCount, UIRenderDevice device, out NativeSlice<Vertex> verts, out NativeSlice<ushort> indices, out ushort indexOffset, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(data);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(device);
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexOffset;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_UpdateOrAllocate_Private_Static_Void_byref_MeshHandle_Int32_Int32_UIRenderDevice_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			IntPtr intPtr6 = intPtr;
			data = ((intPtr6 == 0) ? null : new MeshHandle(intPtr6));
			IntPtr intPtr7 = intPtr2;
			verts = ((intPtr7 == 0) ? null : new NativeSlice(intPtr7));
			IntPtr intPtr8 = intPtr3;
			indices = ((intPtr8 == 0) ? null : new NativeSlice(intPtr8));
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000D1B50 File Offset: 0x000CFD50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670915, RefRangeEnd = 670916, XrefRangeStart = 670905, XrefRangeEnd = 670915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTransformVertsPos(NativeSlice<Vertex> source, NativeSlice<Vertex> target, Matrix4x4 mat, Color32 xformClipPages, Color32 ids, Color32 addFlags, Color32 opacityPage, Color32 textCoreSettingsPage, bool isText, float textureId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(target));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xformClipPages;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ids;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addFlags;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opacityPage;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textCoreSettingsPage;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isText;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_CopyTransformVertsPos_Private_Static_Void_NativeSlice_1_Vertex_NativeSlice_1_Vertex_Matrix4x4_Color32_Color32_Color32_Color32_Color32_Boolean_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x000D1C58 File Offset: 0x000CFE58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670927, RefRangeEnd = 670928, XrefRangeStart = 670916, XrefRangeEnd = 670927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTransformVertsPosAndVec(NativeSlice<Vertex> source, NativeSlice<Vertex> target, Matrix4x4 mat, Color32 xformClipPages, Color32 ids, Color32 addFlags, Color32 opacityPage, Color32 textCoreSettingsPage, bool isText, float textureId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(target));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mat;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xformClipPages;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ids;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addFlags;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opacityPage;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textCoreSettingsPage;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isText;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_CopyTransformVertsPosAndVec_Private_Static_Void_NativeSlice_1_Vertex_NativeSlice_1_Vertex_Matrix4x4_Color32_Color32_Color32_Color32_Color32_Boolean_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x000D1D60 File Offset: 0x000CFF60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 670952, RefRangeEnd = 670954, XrefRangeStart = 670928, XrefRangeEnd = 670952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTriangleIndicesFlipWindingOrder(NativeSlice<ushort> source, NativeSlice<ushort> target, int indexOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(target));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_CopyTriangleIndicesFlipWindingOrder_Private_Static_Void_NativeSlice_1_UInt16_NativeSlice_1_UInt16_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x000D1DE0 File Offset: 0x000CFFE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670954, XrefRangeEnd = 670963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTriangleIndices(NativeSlice<ushort> source, NativeSlice<ushort> target, int indexOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(target));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_CopyTriangleIndices_Private_Static_Void_NativeSlice_1_UInt16_NativeSlice_1_UInt16_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x000D1E60 File Offset: 0x000D0060
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670981, RefRangeEnd = 670982, XrefRangeStart = 670963, XrefRangeEnd = 670981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool NudgeVerticesToNewSpace(VisualElement ve, UIRenderDevice device)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_NudgeVerticesToNewSpace_Public_Static_Boolean_VisualElement_UIRenderDevice_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x000D1ED0 File Offset: 0x000D00D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671004, RefRangeEnd = 671006, XrefRangeStart = 670982, XrefRangeEnd = 671004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoNudgeVertices(VisualElement ve, UIRenderDevice device, MeshHandle mesh, ref Matrix4x4 nudgeTransform)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(device);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nudgeTransform;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_DoNudgeVertices_Private_Static_Void_VisualElement_UIRenderDevice_MeshHandle_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x000D1F60 File Offset: 0x000D0160
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671024, RefRangeEnd = 671025, XrefRangeStart = 671006, XrefRangeEnd = 671024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderChainCommand InjectMeshDrawCommand(RenderChain renderChain, VisualElement ve, ref RenderChainCommand cmdPrev, ref RenderChainCommand cmdNext, MeshHandle mesh, int indexCount, int indexOffset, Material material, TextureId texture, Texture font, int stencilRef)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(cmdPrev);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(cmdNext);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexOffset;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref texture;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(font);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilRef;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_InjectMeshDrawCommand_Private_Static_RenderChainCommand_RenderChain_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_MeshHandle_Int32_Int32_Material_TextureId_Texture_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			cmdPrev = ((intPtr5 == 0) ? null : new RenderChainCommand(intPtr5));
			IntPtr intPtr6 = intPtr2;
			cmdNext = ((intPtr6 == 0) ? null : new RenderChainCommand(intPtr6));
			IntPtr intPtr7 = intPtr3;
			return (intPtr7 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr7) : null;
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x000D20E0 File Offset: 0x000D02E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671025, XrefRangeEnd = 671035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderChainCommand InjectClosingMeshDrawCommand(RenderChain renderChain, VisualElement ve, ref RenderChainCommand cmdPrev, ref RenderChainCommand cmdNext, MeshHandle mesh, int indexCount, int indexOffset, Material material, TextureId texture, Texture font, int stencilRef)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(cmdPrev);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(cmdNext);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexOffset;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref texture;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(font);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilRef;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_InjectClosingMeshDrawCommand_Private_Static_RenderChainCommand_RenderChain_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_MeshHandle_Int32_Int32_Material_TextureId_Texture_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			cmdPrev = ((intPtr5 == 0) ? null : new RenderChainCommand(intPtr5));
			IntPtr intPtr6 = intPtr2;
			cmdNext = ((intPtr6 == 0) ? null : new RenderChainCommand(intPtr6));
			IntPtr intPtr7 = intPtr3;
			return (intPtr7 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr7) : null;
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x000D2260 File Offset: 0x000D0460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671056, RefRangeEnd = 671057, XrefRangeStart = 671035, XrefRangeEnd = 671056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FindCommandInsertionPoint(VisualElement ve, out RenderChainCommand prev, out RenderChainCommand next)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_FindCommandInsertionPoint_Private_Static_Void_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			prev = ((intPtr5 == 0) ? null : new RenderChainCommand(intPtr5));
			IntPtr intPtr6 = intPtr2;
			next = ((intPtr6 == 0) ? null : new RenderChainCommand(intPtr6));
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x000D2308 File Offset: 0x000D0508
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671075, RefRangeEnd = 671076, XrefRangeStart = 671057, XrefRangeEnd = 671075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FindClosingCommandInsertionPoint(VisualElement ve, out RenderChainCommand prev, out RenderChainCommand next)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_FindClosingCommandInsertionPoint_Private_Static_Void_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			prev = ((intPtr5 == 0) ? null : new RenderChainCommand(intPtr5));
			IntPtr intPtr6 = intPtr2;
			next = ((intPtr6 == 0) ? null : new RenderChainCommand(intPtr6));
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x000D23B0 File Offset: 0x000D05B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671076, XrefRangeEnd = 671087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InjectCommandInBetween(RenderChain renderChain, RenderChainCommand cmd, ref RenderChainCommand prev, ref RenderChainCommand next)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(prev);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(next);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_InjectCommandInBetween_Private_Static_Void_RenderChain_RenderChainCommand_byref_RenderChainCommand_byref_RenderChainCommand_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			prev = ((intPtr5 == 0) ? null : new RenderChainCommand(intPtr5));
			IntPtr intPtr6 = intPtr2;
			next = ((intPtr6 == 0) ? null : new RenderChainCommand(intPtr6));
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000D2484 File Offset: 0x000D0684
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 671101, RefRangeEnd = 671108, XrefRangeStart = 671087, XrefRangeEnd = 671101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InjectClosingCommandInBetween(RenderChain renderChain, RenderChainCommand cmd, ref RenderChainCommand prev, ref RenderChainCommand next)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(prev);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(next);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_InjectClosingCommandInBetween_Private_Static_Void_RenderChain_RenderChainCommand_byref_RenderChainCommand_byref_RenderChainCommand_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			prev = ((intPtr5 == 0) ? null : new RenderChainCommand(intPtr5));
			IntPtr intPtr6 = intPtr2;
			next = ((intPtr6 == 0) ? null : new RenderChainCommand(intPtr6));
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000D2558 File Offset: 0x000D0758
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671149, RefRangeEnd = 671151, XrefRangeStart = 671108, XrefRangeEnd = 671149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResetCommands(RenderChain renderChain, VisualElement ve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandGenerator.NativeMethodInfoPtr_ResetCommands_Public_Static_Void_RenderChain_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x000D25BC File Offset: 0x000D07BC
		// Note: this type is marked as 'beforefieldinit'.
		static CommandGenerator()
		{
			Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR.Implementation", "CommandGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr);
			CommandGenerator.NativeFieldInfoPtr_k_ConvertEntriesToCommandsMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, "k_ConvertEntriesToCommandsMarker");
			CommandGenerator.NativeFieldInfoPtr_k_NudgeVerticesMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, "k_NudgeVerticesMarker");
			CommandGenerator.NativeFieldInfoPtr_k_ComputeTransformMatrixMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, "k_ComputeTransformMatrixMarker");
			CommandGenerator.NativeFieldInfoPtr_s_blitMaterial_LinearToGamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, "s_blitMaterial_LinearToGamma");
			CommandGenerator.NativeFieldInfoPtr_s_blitMaterial_GammaToLinear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, "s_blitMaterial_GammaToLinear");
			CommandGenerator.NativeFieldInfoPtr_s_blitMaterial_NoChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, "s_blitMaterial_NoChange");
			CommandGenerator.NativeFieldInfoPtr_s_blitShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, "s_blitShader");
			CommandGenerator.NativeMethodInfoPtr_GetVerticesTransformInfo_Private_Static_Void_VisualElement_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668317);
			CommandGenerator.NativeMethodInfoPtr_ComputeTransformMatrix_Internal_Static_Void_VisualElement_VisualElement_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668318);
			CommandGenerator.NativeMethodInfoPtr_IsParentOrAncestorOf_Private_Static_Boolean_VisualElement_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668319);
			CommandGenerator.NativeMethodInfoPtr_PaintElement_Public_Static_ClosingInfo_RenderChain_VisualElement_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668320);
			CommandGenerator.NativeMethodInfoPtr_CreateBlitShader_Private_Static_Material_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668321);
			CommandGenerator.NativeMethodInfoPtr_GetBlitMaterial_Private_Static_Material_RenderTargetMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668322);
			CommandGenerator.NativeMethodInfoPtr_ClosePaintElement_Public_Static_Void_VisualElement_ClosingInfo_RenderChain_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668323);
			CommandGenerator.NativeMethodInfoPtr_UpdateOrAllocate_Private_Static_Void_byref_MeshHandle_Int32_Int32_UIRenderDevice_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668324);
			CommandGenerator.NativeMethodInfoPtr_CopyTransformVertsPos_Private_Static_Void_NativeSlice_1_Vertex_NativeSlice_1_Vertex_Matrix4x4_Color32_Color32_Color32_Color32_Color32_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668325);
			CommandGenerator.NativeMethodInfoPtr_CopyTransformVertsPosAndVec_Private_Static_Void_NativeSlice_1_Vertex_NativeSlice_1_Vertex_Matrix4x4_Color32_Color32_Color32_Color32_Color32_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668326);
			CommandGenerator.NativeMethodInfoPtr_CopyTriangleIndicesFlipWindingOrder_Private_Static_Void_NativeSlice_1_UInt16_NativeSlice_1_UInt16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668327);
			CommandGenerator.NativeMethodInfoPtr_CopyTriangleIndices_Private_Static_Void_NativeSlice_1_UInt16_NativeSlice_1_UInt16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668328);
			CommandGenerator.NativeMethodInfoPtr_NudgeVerticesToNewSpace_Public_Static_Boolean_VisualElement_UIRenderDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668329);
			CommandGenerator.NativeMethodInfoPtr_DoNudgeVertices_Private_Static_Void_VisualElement_UIRenderDevice_MeshHandle_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668330);
			CommandGenerator.NativeMethodInfoPtr_InjectMeshDrawCommand_Private_Static_RenderChainCommand_RenderChain_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_MeshHandle_Int32_Int32_Material_TextureId_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668331);
			CommandGenerator.NativeMethodInfoPtr_InjectClosingMeshDrawCommand_Private_Static_RenderChainCommand_RenderChain_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_MeshHandle_Int32_Int32_Material_TextureId_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668332);
			CommandGenerator.NativeMethodInfoPtr_FindCommandInsertionPoint_Private_Static_Void_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668333);
			CommandGenerator.NativeMethodInfoPtr_FindClosingCommandInsertionPoint_Private_Static_Void_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668334);
			CommandGenerator.NativeMethodInfoPtr_InjectCommandInBetween_Private_Static_Void_RenderChain_RenderChainCommand_byref_RenderChainCommand_byref_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668335);
			CommandGenerator.NativeMethodInfoPtr_InjectClosingCommandInBetween_Private_Static_Void_RenderChain_RenderChainCommand_byref_RenderChainCommand_byref_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668336);
			CommandGenerator.NativeMethodInfoPtr_ResetCommands_Public_Static_Void_RenderChain_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandGenerator>.NativeClassPtr, 100668337);
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x000022B4 File Offset: 0x000004B4
		public CommandGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06002D07 RID: 11527 RVA: 0x000D281C File Offset: 0x000D0A1C
		// (set) Token: 0x06002D08 RID: 11528 RVA: 0x000D283A File Offset: 0x000D0A3A
		public unsafe static ProfilerMarker k_ConvertEntriesToCommandsMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(CommandGenerator.NativeFieldInfoPtr_k_ConvertEntriesToCommandsMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandGenerator.NativeFieldInfoPtr_k_ConvertEntriesToCommandsMarker, (void*)(&value));
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x000D284C File Offset: 0x000D0A4C
		// (set) Token: 0x06002D0A RID: 11530 RVA: 0x000D286A File Offset: 0x000D0A6A
		public unsafe static ProfilerMarker k_NudgeVerticesMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(CommandGenerator.NativeFieldInfoPtr_k_NudgeVerticesMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandGenerator.NativeFieldInfoPtr_k_NudgeVerticesMarker, (void*)(&value));
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06002D0B RID: 11531 RVA: 0x000D287C File Offset: 0x000D0A7C
		// (set) Token: 0x06002D0C RID: 11532 RVA: 0x000D289A File Offset: 0x000D0A9A
		public unsafe static ProfilerMarker k_ComputeTransformMatrixMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(CommandGenerator.NativeFieldInfoPtr_k_ComputeTransformMatrixMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandGenerator.NativeFieldInfoPtr_k_ComputeTransformMatrixMarker, (void*)(&value));
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06002D0D RID: 11533 RVA: 0x000D28AC File Offset: 0x000D0AAC
		// (set) Token: 0x06002D0E RID: 11534 RVA: 0x000D28D7 File Offset: 0x000D0AD7
		public unsafe static Material s_blitMaterial_LinearToGamma
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CommandGenerator.NativeFieldInfoPtr_s_blitMaterial_LinearToGamma, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandGenerator.NativeFieldInfoPtr_s_blitMaterial_LinearToGamma, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06002D0F RID: 11535 RVA: 0x000D28EC File Offset: 0x000D0AEC
		// (set) Token: 0x06002D10 RID: 11536 RVA: 0x000D2917 File Offset: 0x000D0B17
		public unsafe static Material s_blitMaterial_GammaToLinear
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CommandGenerator.NativeFieldInfoPtr_s_blitMaterial_GammaToLinear, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandGenerator.NativeFieldInfoPtr_s_blitMaterial_GammaToLinear, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06002D11 RID: 11537 RVA: 0x000D292C File Offset: 0x000D0B2C
		// (set) Token: 0x06002D12 RID: 11538 RVA: 0x000D2957 File Offset: 0x000D0B57
		public unsafe static Material s_blitMaterial_NoChange
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CommandGenerator.NativeFieldInfoPtr_s_blitMaterial_NoChange, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandGenerator.NativeFieldInfoPtr_s_blitMaterial_NoChange, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06002D13 RID: 11539 RVA: 0x000D296C File Offset: 0x000D0B6C
		// (set) Token: 0x06002D14 RID: 11540 RVA: 0x000D2997 File Offset: 0x000D0B97
		public unsafe static Shader s_blitShader
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CommandGenerator.NativeFieldInfoPtr_s_blitShader, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandGenerator.NativeFieldInfoPtr_s_blitShader, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x00003789 File Offset: 0x00001989
		public static void CopyTriangleIndicesFlipWindingOrder(NativeSlice<ushort> source, NativeSlice<ushort> target)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001F57 RID: 8023
		private static readonly IntPtr NativeFieldInfoPtr_k_ConvertEntriesToCommandsMarker;

		// Token: 0x04001F58 RID: 8024
		private static readonly IntPtr NativeFieldInfoPtr_k_NudgeVerticesMarker;

		// Token: 0x04001F59 RID: 8025
		private static readonly IntPtr NativeFieldInfoPtr_k_ComputeTransformMatrixMarker;

		// Token: 0x04001F5A RID: 8026
		private static readonly IntPtr NativeFieldInfoPtr_s_blitMaterial_LinearToGamma;

		// Token: 0x04001F5B RID: 8027
		private static readonly IntPtr NativeFieldInfoPtr_s_blitMaterial_GammaToLinear;

		// Token: 0x04001F5C RID: 8028
		private static readonly IntPtr NativeFieldInfoPtr_s_blitMaterial_NoChange;

		// Token: 0x04001F5D RID: 8029
		private static readonly IntPtr NativeFieldInfoPtr_s_blitShader;

		// Token: 0x04001F5E RID: 8030
		private static readonly IntPtr NativeMethodInfoPtr_GetVerticesTransformInfo_Private_Static_Void_VisualElement_byref_Matrix4x4_0;

		// Token: 0x04001F5F RID: 8031
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTransformMatrix_Internal_Static_Void_VisualElement_VisualElement_byref_Matrix4x4_0;

		// Token: 0x04001F60 RID: 8032
		private static readonly IntPtr NativeMethodInfoPtr_IsParentOrAncestorOf_Private_Static_Boolean_VisualElement_VisualElement_0;

		// Token: 0x04001F61 RID: 8033
		private static readonly IntPtr NativeMethodInfoPtr_PaintElement_Public_Static_ClosingInfo_RenderChain_VisualElement_byref_ChainBuilderStats_0;

		// Token: 0x04001F62 RID: 8034
		private static readonly IntPtr NativeMethodInfoPtr_CreateBlitShader_Private_Static_Material_Single_0;

		// Token: 0x04001F63 RID: 8035
		private static readonly IntPtr NativeMethodInfoPtr_GetBlitMaterial_Private_Static_Material_RenderTargetMode_0;

		// Token: 0x04001F64 RID: 8036
		private static readonly IntPtr NativeMethodInfoPtr_ClosePaintElement_Public_Static_Void_VisualElement_ClosingInfo_RenderChain_byref_ChainBuilderStats_0;

		// Token: 0x04001F65 RID: 8037
		private static readonly IntPtr NativeMethodInfoPtr_UpdateOrAllocate_Private_Static_Void_byref_MeshHandle_Int32_Int32_UIRenderDevice_byref_NativeSlice_1_Vertex_byref_NativeSlice_1_UInt16_byref_UInt16_byref_ChainBuilderStats_0;

		// Token: 0x04001F66 RID: 8038
		private static readonly IntPtr NativeMethodInfoPtr_CopyTransformVertsPos_Private_Static_Void_NativeSlice_1_Vertex_NativeSlice_1_Vertex_Matrix4x4_Color32_Color32_Color32_Color32_Color32_Boolean_Single_0;

		// Token: 0x04001F67 RID: 8039
		private static readonly IntPtr NativeMethodInfoPtr_CopyTransformVertsPosAndVec_Private_Static_Void_NativeSlice_1_Vertex_NativeSlice_1_Vertex_Matrix4x4_Color32_Color32_Color32_Color32_Color32_Boolean_Single_0;

		// Token: 0x04001F68 RID: 8040
		private static readonly IntPtr NativeMethodInfoPtr_CopyTriangleIndicesFlipWindingOrder_Private_Static_Void_NativeSlice_1_UInt16_NativeSlice_1_UInt16_Int32_0;

		// Token: 0x04001F69 RID: 8041
		private static readonly IntPtr NativeMethodInfoPtr_CopyTriangleIndices_Private_Static_Void_NativeSlice_1_UInt16_NativeSlice_1_UInt16_Int32_0;

		// Token: 0x04001F6A RID: 8042
		private static readonly IntPtr NativeMethodInfoPtr_NudgeVerticesToNewSpace_Public_Static_Boolean_VisualElement_UIRenderDevice_0;

		// Token: 0x04001F6B RID: 8043
		private static readonly IntPtr NativeMethodInfoPtr_DoNudgeVertices_Private_Static_Void_VisualElement_UIRenderDevice_MeshHandle_byref_Matrix4x4_0;

		// Token: 0x04001F6C RID: 8044
		private static readonly IntPtr NativeMethodInfoPtr_InjectMeshDrawCommand_Private_Static_RenderChainCommand_RenderChain_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_MeshHandle_Int32_Int32_Material_TextureId_Texture_Int32_0;

		// Token: 0x04001F6D RID: 8045
		private static readonly IntPtr NativeMethodInfoPtr_InjectClosingMeshDrawCommand_Private_Static_RenderChainCommand_RenderChain_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_MeshHandle_Int32_Int32_Material_TextureId_Texture_Int32_0;

		// Token: 0x04001F6E RID: 8046
		private static readonly IntPtr NativeMethodInfoPtr_FindCommandInsertionPoint_Private_Static_Void_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_0;

		// Token: 0x04001F6F RID: 8047
		private static readonly IntPtr NativeMethodInfoPtr_FindClosingCommandInsertionPoint_Private_Static_Void_VisualElement_byref_RenderChainCommand_byref_RenderChainCommand_0;

		// Token: 0x04001F70 RID: 8048
		private static readonly IntPtr NativeMethodInfoPtr_InjectCommandInBetween_Private_Static_Void_RenderChain_RenderChainCommand_byref_RenderChainCommand_byref_RenderChainCommand_0;

		// Token: 0x04001F71 RID: 8049
		private static readonly IntPtr NativeMethodInfoPtr_InjectClosingCommandInBetween_Private_Static_Void_RenderChain_RenderChainCommand_byref_RenderChainCommand_byref_RenderChainCommand_0;

		// Token: 0x04001F72 RID: 8050
		private static readonly IntPtr NativeMethodInfoPtr_ResetCommands_Public_Static_Void_RenderChain_VisualElement_0;
	}
}
