using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine.TextCore.Text;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000302 RID: 770
	public static class MeshBuilder : Object
	{
		// Token: 0x0600284B RID: 10315 RVA: 0x000BD858 File Offset: 0x000BBA58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 665379, RefRangeEnd = 665381, XrefRangeStart = 665375, XrefRangeEnd = 665379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeBorder(MeshGenerationContextUtils.BorderParams borderParams, float posZ, MeshBuilder.AllocMeshData meshAlloc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(borderParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeBorder_Internal_Static_Void_BorderParams_Single_AllocMeshData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x000BD8D8 File Offset: 0x000BBAD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 665393, RefRangeEnd = 665395, XrefRangeStart = 665381, XrefRangeEnd = 665393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeSolidRect(MeshGenerationContextUtils.RectangleParams rectParams, float posZ, MeshBuilder.AllocMeshData meshAlloc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeSolidRect_Internal_Static_Void_RectangleParams_Single_AllocMeshData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600284D RID: 10317 RVA: 0x000BD958 File Offset: 0x000BBB58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665419, RefRangeEnd = 665420, XrefRangeStart = 665395, XrefRangeEnd = 665419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeTexturedRect(MeshGenerationContextUtils.RectangleParams rectParams, float posZ, MeshBuilder.AllocMeshData meshAlloc, ColorPage colorPage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorPage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeTexturedRect_Internal_Static_Void_RectangleParams_Single_AllocMeshData_ColorPage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x000BD9EC File Offset: 0x000BBBEC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 665421, RefRangeEnd = 665425, XrefRangeStart = 665420, XrefRangeEnd = 665421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vertex ConvertTextVertexToUIRVertex(MeshInfo info, int index, Vector2 offset, VertexFlags flags = VertexFlags.IsText, bool isDynamicColor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(info));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDynamicColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_ConvertTextVertexToUIRVertex_Private_Static_Vertex_MeshInfo_Int32_Vector2_VertexFlags_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x000BDA98 File Offset: 0x000BBC98
		[CallerCount(0)]
		public unsafe static Vertex ConvertTextVertexToUIRVertex(TextVertex textVertex, Vector2 offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref textVertex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_ConvertTextVertexToUIRVertex_Private_Static_Vertex_TextVertex_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x000BDB00 File Offset: 0x000BBD00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 665444, RefRangeEnd = 665446, XrefRangeStart = 665425, XrefRangeEnd = 665444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LimitTextVertices(int vertexCount, bool logTruncation = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref logTruncation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_LimitTextVertices_Private_Static_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x000BDB68 File Offset: 0x000BBD68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665466, RefRangeEnd = 665467, XrefRangeStart = 665446, XrefRangeEnd = 665466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeText(MeshInfo meshInfo, Vector2 offset, MeshBuilder.AllocMeshData meshAlloc, VertexFlags flags = VertexFlags.IsText, bool isDynamicColor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshInfo));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDynamicColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeText_Internal_Static_Void_MeshInfo_Vector2_AllocMeshData_VertexFlags_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x000BDC10 File Offset: 0x000BBE10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665483, RefRangeEnd = 665484, XrefRangeStart = 665467, XrefRangeEnd = 665483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeText(NativeArray<TextVertex> uiVertices, Vector2 offset, MeshBuilder.AllocMeshData meshAlloc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(uiVertices));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeText_Internal_Static_Void_NativeArray_1_TextVertex_Vector2_AllocMeshData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x000BDC90 File Offset: 0x000BBE90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665508, RefRangeEnd = 665509, XrefRangeStart = 665484, XrefRangeEnd = 665508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateText(NativeArray<TextVertex> uiVertices, Vector2 offset, Matrix4x4 transform, Color32 xformClipPages, Color32 ids, Color32 flags, Color32 opacityPageSettingIndex, NativeSlice<Vertex> vertices)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(uiVertices));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transform;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xformClipPages;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ids;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opacityPageSettingIndex;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_UpdateText_Internal_Static_Void_NativeArray_1_TextVertex_Vector2_Matrix4x4_Color32_Color32_Color32_Color32_NativeSlice_1_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x000BDD6C File Offset: 0x000BBF6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665540, RefRangeEnd = 665541, XrefRangeStart = 665509, XrefRangeEnd = 665540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeQuad(Rect rcPosition, Rect rcTexCoord, Color color, float posZ, MeshBuilder.AllocMeshData meshAlloc, ColorPage colorPage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rcPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rcTexCoord;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorPage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeQuad_Private_Static_Void_Rect_Rect_Color_Single_AllocMeshData_ColorPage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x000BDE1C File Offset: 0x000BC01C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665614, RefRangeEnd = 665615, XrefRangeStart = 665541, XrefRangeEnd = 665614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeSlicedQuad(ref MeshGenerationContextUtils.RectangleParams rectParams, float posZ, MeshBuilder.AllocMeshData meshAlloc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeSlicedQuad_Internal_Static_Void_byref_RectangleParams_Single_AllocMeshData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x000BDE98 File Offset: 0x000BC098
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665630, RefRangeEnd = 665631, XrefRangeStart = 665615, XrefRangeEnd = 665630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeVectorGraphics(MeshGenerationContextUtils.RectangleParams rectParams, int settingIndexOffset, MeshBuilder.AllocMeshData meshAlloc, out int finalVertexCount, out int finalIndexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref settingIndexOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &finalVertexCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &finalIndexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeVectorGraphics_Internal_Static_Void_RectangleParams_Int32_AllocMeshData_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x000BDF40 File Offset: 0x000BC140
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665681, RefRangeEnd = 665682, XrefRangeStart = 665631, XrefRangeEnd = 665681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeVectorGraphicsStretchBackground(Il2CppStructArray<Vertex> svgVertices, Il2CppStructArray<ushort> svgIndices, float svgWidth, float svgHeight, Rect targetRect, Rect sourceUV, ScaleMode scaleMode, Color tint, int settingIndexOffset, MeshBuilder.AllocMeshData meshAlloc, out int finalVertexCount, out int finalIndexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(svgVertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(svgIndices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref svgWidth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref svgHeight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetRect;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceUV;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleMode;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tint;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref settingIndexOffset;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &finalVertexCount;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &finalIndexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeVectorGraphicsStretchBackground_Internal_Static_Void_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Single_Single_Rect_Rect_ScaleMode_Color_Int32_AllocMeshData_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x000BE070 File Offset: 0x000BC270
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 665700, RefRangeEnd = 665702, XrefRangeStart = 665682, XrefRangeEnd = 665700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SplitTriangle(Vertex* vertices, ushort* indices, ref int vertexCount, int indexToProcess, ref int indexCount, float svgWidth, float svgHeight, Vector4 sliceLTRB, int sliceIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexToProcess;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref svgWidth;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref svgHeight;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sliceLTRB;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sliceIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_SplitTriangle_Private_Static_Void_ptr_Vertex_ptr_UInt16_byref_Int32_Int32_byref_Int32_Single_Single_Vector4_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x000BE15C File Offset: 0x000BC35C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665724, RefRangeEnd = 665725, XrefRangeStart = 665702, XrefRangeEnd = 665724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ScaleSplittedTriangles(Vertex* vertices, int vertexCount, float svgWidth, float svgHeight, Rect targetRect, Vector4 sliceLTRB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref svgWidth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref svgHeight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetRect;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sliceLTRB;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_ScaleSplittedTriangles_Private_Static_Void_ptr_Vertex_Int32_Single_Single_Rect_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x000BE208 File Offset: 0x000BC408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665725, XrefRangeEnd = 665773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeVectorGraphics9SliceBackground(Il2CppStructArray<Vertex> svgVertices, Il2CppStructArray<ushort> svgIndices, float svgWidth, float svgHeight, Rect targetRect, Vector4 sliceLTRB, bool stretch, Color tint, int settingIndexOffset, MeshBuilder.AllocMeshData meshAlloc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(svgVertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(svgIndices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref svgWidth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref svgHeight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetRect;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sliceLTRB;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stretch;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tint;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref settingIndexOffset;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_MakeVectorGraphics9SliceBackground_Internal_Static_Void_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Single_Single_Rect_Vector4_Boolean_Color_Int32_AllocMeshData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x000BE310 File Offset: 0x000BC510
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665777, RefRangeEnd = 665778, XrefRangeStart = 665773, XrefRangeEnd = 665777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MeshBuilder.ClipCounts UpperBoundApproximateRectClippingResults(Il2CppStructArray<Vertex> vertices, Il2CppStructArray<ushort> indices, Vector4 clipRectMinMax)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clipRectMinMax;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_UpperBoundApproximateRectClippingResults_Private_Static_ClipCounts_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x000BE394 File Offset: 0x000BC594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665778, XrefRangeEnd = 665800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RectClip(Il2CppStructArray<Vertex> vertices, Il2CppStructArray<ushort> indices, Vector4 clipRectMinMax, MeshWriteData mwd, MeshBuilder.ClipCounts cc, ref int newVertexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clipRectMinMax;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mwd);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cc;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &newVertexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_RectClip_Private_Static_Void_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Vector4_MeshWriteData_ClipCounts_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x000BE448 File Offset: 0x000BC648
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665855, RefRangeEnd = 665856, XrefRangeStart = 665800, XrefRangeEnd = 665855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RectClipTriangle(Vertex* vt, ushort* it, Vector4 clipRectMinMax, MeshWriteData mwd, ref ushort nextNewVertex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(it);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clipRectMinMax;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mwd);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nextNewVertex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_RectClipTriangle_Private_Static_Void_ptr_Vertex_ptr_UInt16_Vector4_MeshWriteData_byref_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x000BE4EC File Offset: 0x000BC6EC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 665856, RefRangeEnd = 665860, XrefRangeStart = 665856, XrefRangeEnd = 665856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 GetVertexBaryCentricCoordinates(Vertex* vt, float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_GetVertexBaryCentricCoordinates_Private_Static_Vector3_ptr_Vertex_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600285F RID: 10335 RVA: 0x000BE56C File Offset: 0x000BC76C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 665861, RefRangeEnd = 665865, XrefRangeStart = 665860, XrefRangeEnd = 665861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vertex InterpolateVertexInTriangle(Vertex* vt, float x, float y, Vector3 uvw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uvw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_InterpolateVertexInTriangle_Private_Static_Vertex_ptr_Vertex_Single_Single_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x000BE600 File Offset: 0x000BC800
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665866, RefRangeEnd = 665867, XrefRangeStart = 665865, XrefRangeEnd = 665866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vertex InterpolateVertexInTriangleEdge(Vertex* vt, int e0, int e1, float t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref e0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref e1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_InterpolateVertexInTriangleEdge_Private_Static_Vertex_ptr_Vertex_Int32_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x000BE694 File Offset: 0x000BC894
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 665868, RefRangeEnd = 665869, XrefRangeStart = 665867, XrefRangeEnd = 665868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float IntersectSegments(float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ax;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bx;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref by;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cx;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cy;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dx;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.NativeMethodInfoPtr_IntersectSegments_Private_Static_Single_Single_Single_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x000BE76C File Offset: 0x000BC96C
		// Note: this type is marked as 'beforefieldinit'.
		static MeshBuilder()
		{
			Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "MeshBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr);
			MeshBuilder.NativeFieldInfoPtr_s_VectorGraphics9Slice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "s_VectorGraphics9Slice");
			MeshBuilder.NativeFieldInfoPtr_s_VectorGraphicsSplitTriangle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "s_VectorGraphicsSplitTriangle");
			MeshBuilder.NativeFieldInfoPtr_s_VectorGraphicsScaleTriangle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "s_VectorGraphicsScaleTriangle");
			MeshBuilder.NativeFieldInfoPtr_s_VectorGraphicsStretch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "s_VectorGraphicsStretch");
			MeshBuilder.NativeFieldInfoPtr_s_MaxTextMeshVertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "s_MaxTextMeshVertices");
			MeshBuilder.NativeFieldInfoPtr_slicedQuadIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "slicedQuadIndices");
			MeshBuilder.NativeFieldInfoPtr_k_TexCoordSlicesX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "k_TexCoordSlicesX");
			MeshBuilder.NativeFieldInfoPtr_k_TexCoordSlicesY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "k_TexCoordSlicesY");
			MeshBuilder.NativeFieldInfoPtr_k_PositionSlicesX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "k_PositionSlicesX");
			MeshBuilder.NativeFieldInfoPtr_k_PositionSlicesY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "k_PositionSlicesY");
			MeshBuilder.NativeFieldInfoPtr_s_AllClipEdges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "s_AllClipEdges");
			MeshBuilder.NativeMethodInfoPtr_MakeBorder_Internal_Static_Void_BorderParams_Single_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667972);
			MeshBuilder.NativeMethodInfoPtr_MakeSolidRect_Internal_Static_Void_RectangleParams_Single_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667973);
			MeshBuilder.NativeMethodInfoPtr_MakeTexturedRect_Internal_Static_Void_RectangleParams_Single_AllocMeshData_ColorPage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667974);
			MeshBuilder.NativeMethodInfoPtr_ConvertTextVertexToUIRVertex_Private_Static_Vertex_MeshInfo_Int32_Vector2_VertexFlags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667975);
			MeshBuilder.NativeMethodInfoPtr_ConvertTextVertexToUIRVertex_Private_Static_Vertex_TextVertex_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667976);
			MeshBuilder.NativeMethodInfoPtr_LimitTextVertices_Private_Static_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667977);
			MeshBuilder.NativeMethodInfoPtr_MakeText_Internal_Static_Void_MeshInfo_Vector2_AllocMeshData_VertexFlags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667978);
			MeshBuilder.NativeMethodInfoPtr_MakeText_Internal_Static_Void_NativeArray_1_TextVertex_Vector2_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667979);
			MeshBuilder.NativeMethodInfoPtr_UpdateText_Internal_Static_Void_NativeArray_1_TextVertex_Vector2_Matrix4x4_Color32_Color32_Color32_Color32_NativeSlice_1_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667980);
			MeshBuilder.NativeMethodInfoPtr_MakeQuad_Private_Static_Void_Rect_Rect_Color_Single_AllocMeshData_ColorPage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667981);
			MeshBuilder.NativeMethodInfoPtr_MakeSlicedQuad_Internal_Static_Void_byref_RectangleParams_Single_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667982);
			MeshBuilder.NativeMethodInfoPtr_MakeVectorGraphics_Internal_Static_Void_RectangleParams_Int32_AllocMeshData_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667983);
			MeshBuilder.NativeMethodInfoPtr_MakeVectorGraphicsStretchBackground_Internal_Static_Void_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Single_Single_Rect_Rect_ScaleMode_Color_Int32_AllocMeshData_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667984);
			MeshBuilder.NativeMethodInfoPtr_SplitTriangle_Private_Static_Void_ptr_Vertex_ptr_UInt16_byref_Int32_Int32_byref_Int32_Single_Single_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667985);
			MeshBuilder.NativeMethodInfoPtr_ScaleSplittedTriangles_Private_Static_Void_ptr_Vertex_Int32_Single_Single_Rect_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667986);
			MeshBuilder.NativeMethodInfoPtr_MakeVectorGraphics9SliceBackground_Internal_Static_Void_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Single_Single_Rect_Vector4_Boolean_Color_Int32_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667987);
			MeshBuilder.NativeMethodInfoPtr_UpperBoundApproximateRectClippingResults_Private_Static_ClipCounts_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667988);
			MeshBuilder.NativeMethodInfoPtr_RectClip_Private_Static_Void_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Vector4_MeshWriteData_ClipCounts_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667989);
			MeshBuilder.NativeMethodInfoPtr_RectClipTriangle_Private_Static_Void_ptr_Vertex_ptr_UInt16_Vector4_MeshWriteData_byref_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667990);
			MeshBuilder.NativeMethodInfoPtr_GetVertexBaryCentricCoordinates_Private_Static_Vector3_ptr_Vertex_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667991);
			MeshBuilder.NativeMethodInfoPtr_InterpolateVertexInTriangle_Private_Static_Vertex_ptr_Vertex_Single_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667992);
			MeshBuilder.NativeMethodInfoPtr_InterpolateVertexInTriangleEdge_Private_Static_Vertex_ptr_Vertex_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667993);
			MeshBuilder.NativeMethodInfoPtr_IntersectSegments_Private_Static_Single_Single_Single_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, 100667994);
		}

		// Token: 0x06002863 RID: 10339 RVA: 0x000022B4 File Offset: 0x000004B4
		public MeshBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06002864 RID: 10340 RVA: 0x000BEA44 File Offset: 0x000BCC44
		// (set) Token: 0x06002865 RID: 10341 RVA: 0x000BEA62 File Offset: 0x000BCC62
		public unsafe static ProfilerMarker s_VectorGraphics9Slice
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_s_VectorGraphics9Slice, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_s_VectorGraphics9Slice, (void*)(&value));
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06002866 RID: 10342 RVA: 0x000BEA74 File Offset: 0x000BCC74
		// (set) Token: 0x06002867 RID: 10343 RVA: 0x000BEA92 File Offset: 0x000BCC92
		public unsafe static ProfilerMarker s_VectorGraphicsSplitTriangle
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_s_VectorGraphicsSplitTriangle, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_s_VectorGraphicsSplitTriangle, (void*)(&value));
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06002868 RID: 10344 RVA: 0x000BEAA4 File Offset: 0x000BCCA4
		// (set) Token: 0x06002869 RID: 10345 RVA: 0x000BEAC2 File Offset: 0x000BCCC2
		public unsafe static ProfilerMarker s_VectorGraphicsScaleTriangle
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_s_VectorGraphicsScaleTriangle, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_s_VectorGraphicsScaleTriangle, (void*)(&value));
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x0600286A RID: 10346 RVA: 0x000BEAD4 File Offset: 0x000BCCD4
		// (set) Token: 0x0600286B RID: 10347 RVA: 0x000BEAF2 File Offset: 0x000BCCF2
		public unsafe static ProfilerMarker s_VectorGraphicsStretch
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_s_VectorGraphicsStretch, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_s_VectorGraphicsStretch, (void*)(&value));
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x0600286C RID: 10348 RVA: 0x000BEB04 File Offset: 0x000BCD04
		// (set) Token: 0x0600286D RID: 10349 RVA: 0x000BEB22 File Offset: 0x000BCD22
		public unsafe static int s_MaxTextMeshVertices
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_s_MaxTextMeshVertices, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_s_MaxTextMeshVertices, (void*)(&value));
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x0600286E RID: 10350 RVA: 0x000BEB34 File Offset: 0x000BCD34
		// (set) Token: 0x0600286F RID: 10351 RVA: 0x000BEB5F File Offset: 0x000BCD5F
		public unsafe static Il2CppStructArray<ushort> slicedQuadIndices
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_slicedQuadIndices, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ushort>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_slicedQuadIndices, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06002870 RID: 10352 RVA: 0x000BEB74 File Offset: 0x000BCD74
		// (set) Token: 0x06002871 RID: 10353 RVA: 0x000BEB9F File Offset: 0x000BCD9F
		public unsafe static Il2CppStructArray<float> k_TexCoordSlicesX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_k_TexCoordSlicesX, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_k_TexCoordSlicesX, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06002872 RID: 10354 RVA: 0x000BEBB4 File Offset: 0x000BCDB4
		// (set) Token: 0x06002873 RID: 10355 RVA: 0x000BEBDF File Offset: 0x000BCDDF
		public unsafe static Il2CppStructArray<float> k_TexCoordSlicesY
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_k_TexCoordSlicesY, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_k_TexCoordSlicesY, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06002874 RID: 10356 RVA: 0x000BEBF4 File Offset: 0x000BCDF4
		// (set) Token: 0x06002875 RID: 10357 RVA: 0x000BEC1F File Offset: 0x000BCE1F
		public unsafe static Il2CppStructArray<float> k_PositionSlicesX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_k_PositionSlicesX, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_k_PositionSlicesX, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06002876 RID: 10358 RVA: 0x000BEC34 File Offset: 0x000BCE34
		// (set) Token: 0x06002877 RID: 10359 RVA: 0x000BEC5F File Offset: 0x000BCE5F
		public unsafe static Il2CppStructArray<float> k_PositionSlicesY
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_k_PositionSlicesY, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_k_PositionSlicesY, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x000BEC74 File Offset: 0x000BCE74
		// (set) Token: 0x06002879 RID: 10361 RVA: 0x000BEC9F File Offset: 0x000BCE9F
		public unsafe static Il2CppStructArray<MeshBuilder.VertexClipEdge> s_AllClipEdges
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MeshBuilder.NativeFieldInfoPtr_s_AllClipEdges, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<MeshBuilder.VertexClipEdge>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshBuilder.NativeFieldInfoPtr_s_AllClipEdges, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001BFC RID: 7164
		private static readonly IntPtr NativeFieldInfoPtr_s_VectorGraphics9Slice;

		// Token: 0x04001BFD RID: 7165
		private static readonly IntPtr NativeFieldInfoPtr_s_VectorGraphicsSplitTriangle;

		// Token: 0x04001BFE RID: 7166
		private static readonly IntPtr NativeFieldInfoPtr_s_VectorGraphicsScaleTriangle;

		// Token: 0x04001BFF RID: 7167
		private static readonly IntPtr NativeFieldInfoPtr_s_VectorGraphicsStretch;

		// Token: 0x04001C00 RID: 7168
		private static readonly IntPtr NativeFieldInfoPtr_s_MaxTextMeshVertices;

		// Token: 0x04001C01 RID: 7169
		private static readonly IntPtr NativeFieldInfoPtr_slicedQuadIndices;

		// Token: 0x04001C02 RID: 7170
		private static readonly IntPtr NativeFieldInfoPtr_k_TexCoordSlicesX;

		// Token: 0x04001C03 RID: 7171
		private static readonly IntPtr NativeFieldInfoPtr_k_TexCoordSlicesY;

		// Token: 0x04001C04 RID: 7172
		private static readonly IntPtr NativeFieldInfoPtr_k_PositionSlicesX;

		// Token: 0x04001C05 RID: 7173
		private static readonly IntPtr NativeFieldInfoPtr_k_PositionSlicesY;

		// Token: 0x04001C06 RID: 7174
		private static readonly IntPtr NativeFieldInfoPtr_s_AllClipEdges;

		// Token: 0x04001C07 RID: 7175
		private static readonly IntPtr NativeMethodInfoPtr_MakeBorder_Internal_Static_Void_BorderParams_Single_AllocMeshData_0;

		// Token: 0x04001C08 RID: 7176
		private static readonly IntPtr NativeMethodInfoPtr_MakeSolidRect_Internal_Static_Void_RectangleParams_Single_AllocMeshData_0;

		// Token: 0x04001C09 RID: 7177
		private static readonly IntPtr NativeMethodInfoPtr_MakeTexturedRect_Internal_Static_Void_RectangleParams_Single_AllocMeshData_ColorPage_0;

		// Token: 0x04001C0A RID: 7178
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTextVertexToUIRVertex_Private_Static_Vertex_MeshInfo_Int32_Vector2_VertexFlags_Boolean_0;

		// Token: 0x04001C0B RID: 7179
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTextVertexToUIRVertex_Private_Static_Vertex_TextVertex_Vector2_0;

		// Token: 0x04001C0C RID: 7180
		private static readonly IntPtr NativeMethodInfoPtr_LimitTextVertices_Private_Static_Int32_Int32_Boolean_0;

		// Token: 0x04001C0D RID: 7181
		private static readonly IntPtr NativeMethodInfoPtr_MakeText_Internal_Static_Void_MeshInfo_Vector2_AllocMeshData_VertexFlags_Boolean_0;

		// Token: 0x04001C0E RID: 7182
		private static readonly IntPtr NativeMethodInfoPtr_MakeText_Internal_Static_Void_NativeArray_1_TextVertex_Vector2_AllocMeshData_0;

		// Token: 0x04001C0F RID: 7183
		private static readonly IntPtr NativeMethodInfoPtr_UpdateText_Internal_Static_Void_NativeArray_1_TextVertex_Vector2_Matrix4x4_Color32_Color32_Color32_Color32_NativeSlice_1_Vertex_0;

		// Token: 0x04001C10 RID: 7184
		private static readonly IntPtr NativeMethodInfoPtr_MakeQuad_Private_Static_Void_Rect_Rect_Color_Single_AllocMeshData_ColorPage_0;

		// Token: 0x04001C11 RID: 7185
		private static readonly IntPtr NativeMethodInfoPtr_MakeSlicedQuad_Internal_Static_Void_byref_RectangleParams_Single_AllocMeshData_0;

		// Token: 0x04001C12 RID: 7186
		private static readonly IntPtr NativeMethodInfoPtr_MakeVectorGraphics_Internal_Static_Void_RectangleParams_Int32_AllocMeshData_byref_Int32_byref_Int32_0;

		// Token: 0x04001C13 RID: 7187
		private static readonly IntPtr NativeMethodInfoPtr_MakeVectorGraphicsStretchBackground_Internal_Static_Void_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Single_Single_Rect_Rect_ScaleMode_Color_Int32_AllocMeshData_byref_Int32_byref_Int32_0;

		// Token: 0x04001C14 RID: 7188
		private static readonly IntPtr NativeMethodInfoPtr_SplitTriangle_Private_Static_Void_ptr_Vertex_ptr_UInt16_byref_Int32_Int32_byref_Int32_Single_Single_Vector4_Int32_0;

		// Token: 0x04001C15 RID: 7189
		private static readonly IntPtr NativeMethodInfoPtr_ScaleSplittedTriangles_Private_Static_Void_ptr_Vertex_Int32_Single_Single_Rect_Vector4_0;

		// Token: 0x04001C16 RID: 7190
		private static readonly IntPtr NativeMethodInfoPtr_MakeVectorGraphics9SliceBackground_Internal_Static_Void_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Single_Single_Rect_Vector4_Boolean_Color_Int32_AllocMeshData_0;

		// Token: 0x04001C17 RID: 7191
		private static readonly IntPtr NativeMethodInfoPtr_UpperBoundApproximateRectClippingResults_Private_Static_ClipCounts_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Vector4_0;

		// Token: 0x04001C18 RID: 7192
		private static readonly IntPtr NativeMethodInfoPtr_RectClip_Private_Static_Void_Il2CppStructArray_1_Vertex_Il2CppStructArray_1_UInt16_Vector4_MeshWriteData_ClipCounts_byref_Int32_0;

		// Token: 0x04001C19 RID: 7193
		private static readonly IntPtr NativeMethodInfoPtr_RectClipTriangle_Private_Static_Void_ptr_Vertex_ptr_UInt16_Vector4_MeshWriteData_byref_UInt16_0;

		// Token: 0x04001C1A RID: 7194
		private static readonly IntPtr NativeMethodInfoPtr_GetVertexBaryCentricCoordinates_Private_Static_Vector3_ptr_Vertex_Single_Single_0;

		// Token: 0x04001C1B RID: 7195
		private static readonly IntPtr NativeMethodInfoPtr_InterpolateVertexInTriangle_Private_Static_Vertex_ptr_Vertex_Single_Single_Vector3_0;

		// Token: 0x04001C1C RID: 7196
		private static readonly IntPtr NativeMethodInfoPtr_InterpolateVertexInTriangleEdge_Private_Static_Vertex_ptr_Vertex_Int32_Int32_Single_0;

		// Token: 0x04001C1D RID: 7197
		private static readonly IntPtr NativeMethodInfoPtr_IntersectSegments_Private_Static_Single_Single_Single_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x02000303 RID: 771
		public sealed class AllocMeshData : ValueType
		{
			// Token: 0x0600287A RID: 10362 RVA: 0x000BECB4 File Offset: 0x000BCEB4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 665374, RefRangeEnd = 665375, XrefRangeStart = 665374, XrefRangeEnd = 665374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MeshWriteData Allocate(uint vertexCount, uint indexCount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref vertexCount;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.AllocMeshData.NativeMethodInfoPtr_Allocate_Internal_MeshWriteData_UInt32_UInt32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshWriteData>(intPtr3) : null;
			}

			// Token: 0x0600287B RID: 10363 RVA: 0x000BED34 File Offset: 0x000BCF34
			// Note: this type is marked as 'beforefieldinit'.
			static AllocMeshData()
			{
				Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "AllocMeshData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr);
				MeshBuilder.AllocMeshData.NativeFieldInfoPtr_alloc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr, "alloc");
				MeshBuilder.AllocMeshData.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr, "texture");
				MeshBuilder.AllocMeshData.NativeFieldInfoPtr_svgTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr, "svgTexture");
				MeshBuilder.AllocMeshData.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr, "material");
				MeshBuilder.AllocMeshData.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr, "flags");
				MeshBuilder.AllocMeshData.NativeFieldInfoPtr_colorAlloc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr, "colorAlloc");
				MeshBuilder.AllocMeshData.NativeMethodInfoPtr_Allocate_Internal_MeshWriteData_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr, 100667996);
			}

			// Token: 0x0600287C RID: 10364 RVA: 0x0000679C File Offset: 0x0000499C
			public AllocMeshData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600287D RID: 10365 RVA: 0x000BEDEB File Offset: 0x000BCFEB
			public AllocMeshData()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr))
			{
			}

			// Token: 0x17000C94 RID: 3220
			// (get) Token: 0x0600287E RID: 10366 RVA: 0x000BEE00 File Offset: 0x000BD000
			// (set) Token: 0x0600287F RID: 10367 RVA: 0x000BEE34 File Offset: 0x000BD034
			public unsafe MeshBuilder.AllocMeshData.Allocator alloc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_alloc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshBuilder.AllocMeshData.Allocator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_alloc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C95 RID: 3221
			// (get) Token: 0x06002880 RID: 10368 RVA: 0x000BEE5C File Offset: 0x000BD05C
			// (set) Token: 0x06002881 RID: 10369 RVA: 0x000BEE90 File Offset: 0x000BD090
			public unsafe Texture texture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_texture);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C96 RID: 3222
			// (get) Token: 0x06002882 RID: 10370 RVA: 0x000BEEB8 File Offset: 0x000BD0B8
			// (set) Token: 0x06002883 RID: 10371 RVA: 0x000BEEE0 File Offset: 0x000BD0E0
			public unsafe TextureId svgTexture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_svgTexture);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_svgTexture)) = value;
				}
			}

			// Token: 0x17000C97 RID: 3223
			// (get) Token: 0x06002884 RID: 10372 RVA: 0x000BEF04 File Offset: 0x000BD104
			// (set) Token: 0x06002885 RID: 10373 RVA: 0x000BEF38 File Offset: 0x000BD138
			public unsafe Material material
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_material);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C98 RID: 3224
			// (get) Token: 0x06002886 RID: 10374 RVA: 0x000BEF60 File Offset: 0x000BD160
			// (set) Token: 0x06002887 RID: 10375 RVA: 0x000BEF88 File Offset: 0x000BD188
			public unsafe MeshGenerationContext.MeshFlags flags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_flags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_flags)) = value;
				}
			}

			// Token: 0x17000C99 RID: 3225
			// (get) Token: 0x06002888 RID: 10376 RVA: 0x000BEFAC File Offset: 0x000BD1AC
			// (set) Token: 0x06002889 RID: 10377 RVA: 0x000BEFD4 File Offset: 0x000BD1D4
			public unsafe BMPAlloc colorAlloc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_colorAlloc);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshBuilder.AllocMeshData.NativeFieldInfoPtr_colorAlloc)) = value;
				}
			}

			// Token: 0x04001C1E RID: 7198
			private static readonly IntPtr NativeFieldInfoPtr_alloc;

			// Token: 0x04001C1F RID: 7199
			private static readonly IntPtr NativeFieldInfoPtr_texture;

			// Token: 0x04001C20 RID: 7200
			private static readonly IntPtr NativeFieldInfoPtr_svgTexture;

			// Token: 0x04001C21 RID: 7201
			private static readonly IntPtr NativeFieldInfoPtr_material;

			// Token: 0x04001C22 RID: 7202
			private static readonly IntPtr NativeFieldInfoPtr_flags;

			// Token: 0x04001C23 RID: 7203
			private static readonly IntPtr NativeFieldInfoPtr_colorAlloc;

			// Token: 0x04001C24 RID: 7204
			private static readonly IntPtr NativeMethodInfoPtr_Allocate_Internal_MeshWriteData_UInt32_UInt32_0;

			// Token: 0x02000304 RID: 772
			public sealed class Allocator : MulticastDelegate
			{
				// Token: 0x0600288A RID: 10378 RVA: 0x000BEFF8 File Offset: 0x000BD1F8
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 665371, RefRangeEnd = 665374, XrefRangeStart = 665365, XrefRangeEnd = 665371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Allocator(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshBuilder.AllocMeshData.Allocator>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.AllocMeshData.Allocator.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600288B RID: 10379 RVA: 0x000BF070 File Offset: 0x000BD270
				[CallerCount(0)]
				public unsafe MeshWriteData Invoke(uint vertexCount, uint indexCount, ref MeshBuilder.AllocMeshData allocatorData)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref vertexCount;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(allocatorData);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshBuilder.AllocMeshData.Allocator.NativeMethodInfoPtr_Invoke_Public_Virtual_New_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshWriteData>(intPtr3) : null;
				}

				// Token: 0x0600288C RID: 10380 RVA: 0x000BF104 File Offset: 0x000BD304
				// Note: this type is marked as 'beforefieldinit'.
				static Allocator()
				{
					Il2CppClassPointerStore<MeshBuilder.AllocMeshData.Allocator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshBuilder.AllocMeshData>.NativeClassPtr, "Allocator");
					MeshBuilder.AllocMeshData.Allocator.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder.AllocMeshData.Allocator>.NativeClassPtr, 100667997);
					MeshBuilder.AllocMeshData.Allocator.NativeMethodInfoPtr_Invoke_Public_Virtual_New_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshBuilder.AllocMeshData.Allocator>.NativeClassPtr, 100667998);
				}

				// Token: 0x0600288D RID: 10381 RVA: 0x00002ABA File Offset: 0x00000CBA
				public Allocator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04001C25 RID: 7205
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x04001C26 RID: 7206
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_MeshWriteData_UInt32_UInt32_byref_AllocMeshData_0;
			}
		}

		// Token: 0x02000305 RID: 773
		[StructLayout(2)]
		public struct ClipCounts
		{
			// Token: 0x0600288E RID: 10382 RVA: 0x000BF144 File Offset: 0x000BD344
			// Note: this type is marked as 'beforefieldinit'.
			static ClipCounts()
			{
				Il2CppClassPointerStore<MeshBuilder.ClipCounts>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshBuilder>.NativeClassPtr, "ClipCounts");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshBuilder.ClipCounts>.NativeClassPtr);
				MeshBuilder.ClipCounts.NativeFieldInfoPtr_firstClippedIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.ClipCounts>.NativeClassPtr, "firstClippedIndex");
				MeshBuilder.ClipCounts.NativeFieldInfoPtr_firstDegenerateIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.ClipCounts>.NativeClassPtr, "firstDegenerateIndex");
				MeshBuilder.ClipCounts.NativeFieldInfoPtr_lastClippedIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.ClipCounts>.NativeClassPtr, "lastClippedIndex");
				MeshBuilder.ClipCounts.NativeFieldInfoPtr_clippedTriangles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.ClipCounts>.NativeClassPtr, "clippedTriangles");
				MeshBuilder.ClipCounts.NativeFieldInfoPtr_addedTriangles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.ClipCounts>.NativeClassPtr, "addedTriangles");
				MeshBuilder.ClipCounts.NativeFieldInfoPtr_degenerateTriangles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshBuilder.ClipCounts>.NativeClassPtr, "degenerateTriangles");
			}

			// Token: 0x0600288F RID: 10383 RVA: 0x000BF1E7 File Offset: 0x000BD3E7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MeshBuilder.ClipCounts>.NativeClassPtr, ref this));
			}

			// Token: 0x04001C27 RID: 7207
			private static readonly IntPtr NativeFieldInfoPtr_firstClippedIndex;

			// Token: 0x04001C28 RID: 7208
			private static readonly IntPtr NativeFieldInfoPtr_firstDegenerateIndex;

			// Token: 0x04001C29 RID: 7209
			private static readonly IntPtr NativeFieldInfoPtr_lastClippedIndex;

			// Token: 0x04001C2A RID: 7210
			private static readonly IntPtr NativeFieldInfoPtr_clippedTriangles;

			// Token: 0x04001C2B RID: 7211
			private static readonly IntPtr NativeFieldInfoPtr_addedTriangles;

			// Token: 0x04001C2C RID: 7212
			private static readonly IntPtr NativeFieldInfoPtr_degenerateTriangles;

			// Token: 0x04001C2D RID: 7213
			[FieldOffset(0)]
			public int firstClippedIndex;

			// Token: 0x04001C2E RID: 7214
			[FieldOffset(4)]
			public int firstDegenerateIndex;

			// Token: 0x04001C2F RID: 7215
			[FieldOffset(8)]
			public int lastClippedIndex;

			// Token: 0x04001C30 RID: 7216
			[FieldOffset(12)]
			public int clippedTriangles;

			// Token: 0x04001C31 RID: 7217
			[FieldOffset(16)]
			public int addedTriangles;

			// Token: 0x04001C32 RID: 7218
			[FieldOffset(20)]
			public int degenerateTriangles;
		}

		// Token: 0x02000306 RID: 774
		public enum VertexClipEdge
		{
			// Token: 0x04001C34 RID: 7220
			None,
			// Token: 0x04001C35 RID: 7221
			Left,
			// Token: 0x04001C36 RID: 7222
			Top,
			// Token: 0x04001C37 RID: 7223
			Right = 4,
			// Token: 0x04001C38 RID: 7224
			Bottom = 8
		}

		// Token: 0x02000307 RID: 775
		public enum SliceIndices
		{
			// Token: 0x04001C3A RID: 7226
			SliceIndexL,
			// Token: 0x04001C3B RID: 7227
			SliceIndexT,
			// Token: 0x04001C3C RID: 7228
			SliceIndexR,
			// Token: 0x04001C3D RID: 7229
			SliceIndexB
		}
	}
}
