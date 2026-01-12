using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200031D RID: 797
	public static class Tessellation : Object
	{
		// Token: 0x06002A1C RID: 10780 RVA: 0x000C5478 File Offset: 0x000C3678
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 667063, RefRangeEnd = 667065, XrefRangeStart = 667036, XrefRangeEnd = 667063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateRect(MeshGenerationContextUtils.RectangleParams rectParams, float posZ, MeshBuilder.AllocMeshData meshAlloc, bool computeUVs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(meshAlloc));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref computeUVs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateRect_Public_Static_Void_RectangleParams_Single_AllocMeshData_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x000C550C File Offset: 0x000C370C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667093, RefRangeEnd = 667094, XrefRangeStart = 667065, XrefRangeEnd = 667093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateQuad(MeshGenerationContextUtils.RectangleParams rectParams, float posZ, MeshBuilder.AllocMeshData meshAlloc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateQuad_Public_Static_Void_RectangleParams_Single_AllocMeshData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x000C558C File Offset: 0x000C378C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667116, RefRangeEnd = 667117, XrefRangeStart = 667094, XrefRangeEnd = 667116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateBorder(MeshGenerationContextUtils.BorderParams borderParams, float posZ, MeshBuilder.AllocMeshData meshAlloc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateBorder_Public_Static_Void_BorderParams_Single_AllocMeshData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A1F RID: 10783 RVA: 0x000C560C File Offset: 0x000C380C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 667149, RefRangeEnd = 667151, XrefRangeStart = 667117, XrefRangeEnd = 667149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateRoundedCorners(ref MeshGenerationContextUtils.RectangleParams rectParams, float posZ, MeshWriteData mesh, ColorPage colorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorPage;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateRoundedCorners_Private_Static_Void_byref_RectangleParams_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x000C56D0 File Offset: 0x000C38D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 667184, RefRangeEnd = 667186, XrefRangeStart = 667151, XrefRangeEnd = 667184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateRoundedBorders(ref MeshGenerationContextUtils.BorderParams border, float posZ, MeshWriteData mesh, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(border);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateRoundedBorders_Private_Static_Void_byref_BorderParams_Single_MeshWriteData_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A21 RID: 10785 RVA: 0x000C5784 File Offset: 0x000C3984
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 667215, RefRangeEnd = 667219, XrefRangeStart = 667186, XrefRangeEnd = 667215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateRoundedCorner(Rect rect, Color32 color, float posZ, Vector2 radius, MeshWriteData mesh, ColorPage colorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorPage;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateRoundedCorner_Private_Static_Void_Rect_Color32_Single_Vector2_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A22 RID: 10786 RVA: 0x000C586C File Offset: 0x000C3A6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 667294, RefRangeEnd = 667298, XrefRangeStart = 667219, XrefRangeEnd = 667294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateRoundedBorder(Rect rect, Color32 leftColor, Color32 topColor, float posZ, Vector2 radius, float leftWidth, float topWidth, MeshWriteData mesh, ColorPage leftColorPage, ColorPage topColorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftColor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topColor;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftWidth;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topWidth;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftColorPage;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topColorPage;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateRoundedBorder_Private_Static_Void_Rect_Color32_Color32_Single_Vector2_Single_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x000C59A4 File Offset: 0x000C3BA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 667301, RefRangeEnd = 667303, XrefRangeStart = 667298, XrefRangeEnd = 667301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 IntersectLines(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_IntersectLines_Private_Static_Vector2_Vector2_Vector2_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A24 RID: 10788 RVA: 0x000C5A30 File Offset: 0x000C3C30
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 667309, RefRangeEnd = 667317, XrefRangeStart = 667303, XrefRangeEnd = 667309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LooseCompare(float a, float b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_LooseCompare_Private_Static_Int32_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x000C5A98 File Offset: 0x000C3C98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667386, RefRangeEnd = 667387, XrefRangeStart = 667317, XrefRangeEnd = 667386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateComplexBorderCorner(Rect rect, Vector2 radius, float leftWidth, float topWidth, Color32 leftColor, Color32 topColor, float posZ, MeshWriteData mesh, ColorPage leftColorPage, ColorPage topColorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftWidth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topWidth;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftColor;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topColor;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftColorPage;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topColorPage;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateComplexBorderCorner_Private_Static_Void_Rect_Vector2_Single_Single_Color32_Color32_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x000C5BD0 File Offset: 0x000C3DD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667414, RefRangeEnd = 667415, XrefRangeStart = 667387, XrefRangeEnd = 667414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateQuad(Rect rect, Color32 color, float posZ, MeshWriteData mesh, ColorPage colorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorPage;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateQuad_Private_Static_Void_Rect_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x000C5CA4 File Offset: 0x000C3EA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 667419, RefRangeEnd = 667421, XrefRangeStart = 667415, XrefRangeEnd = 667419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateQuad(Rect rect, Tessellation.Edges smoothedEdges, Color32 color, float posZ, MeshWriteData mesh, ColorPage colorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref smoothedEdges;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorPage;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateQuad_Private_Static_Void_Rect_Edges_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A28 RID: 10792 RVA: 0x000C5D8C File Offset: 0x000C3F8C
		[CallerCount(0)]
		public unsafe static int EdgesCount(Tessellation.Edges edges)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref edges;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_EdgesCount_Private_Static_Int32_Edges_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x000C5DE0 File Offset: 0x000C3FE0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 667475, RefRangeEnd = 667481, XrefRangeStart = 667421, XrefRangeEnd = 667475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateQuad(Rect rect, Tessellation.Edges smoothedEdges, Vector2* offsets, Color32 color, float posZ, MeshWriteData mesh, ColorPage colorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref smoothedEdges;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(offsets);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorPage;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateQuad_Private_Static_Void_Rect_Edges_ptr_Vector2_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x000C5EE0 File Offset: 0x000C40E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667494, RefRangeEnd = 667495, XrefRangeStart = 667481, XrefRangeEnd = 667494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EncodeStraightArc(ref Vertex v0, ref Vertex v1, ref Vertex center, float radius)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &v0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &center;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_EncodeStraightArc_Private_Static_Void_byref_Vertex_byref_Vertex_byref_Vertex_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x000C5F64 File Offset: 0x000C4164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667495, XrefRangeEnd = 667497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExpandTriangle(ref Vector3 v0, ref Vector3 v1, Vector3 center, float factor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &v0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref center;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref factor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_ExpandTriangle_Private_Static_Void_byref_Vector3_byref_Vector3_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A2C RID: 10796 RVA: 0x000C5FE4 File Offset: 0x000C41E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667543, RefRangeEnd = 667544, XrefRangeStart = 667497, XrefRangeEnd = 667543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateQuadSingleEdge(Rect rect, Tessellation.Edges smoothedEdge, Color32 color, float posZ, MeshWriteData mesh, ColorPage colorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref smoothedEdge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorPage;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateQuadSingleEdge_Private_Static_Void_Rect_Edges_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A2D RID: 10797 RVA: 0x000C60CC File Offset: 0x000C42CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 667604, RefRangeEnd = 667607, XrefRangeStart = 667544, XrefRangeEnd = 667604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateStraightBorder(Rect rect, Tessellation.Edges smoothedEdge, float miterOffset, Color color, float posZ, MeshWriteData mesh, ColorPage colorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref smoothedEdge;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miterOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorPage;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateStraightBorder_Private_Static_Void_Rect_Edges_Single_Color_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x000C61C8 File Offset: 0x000C43C8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 667610, RefRangeEnd = 667617, XrefRangeStart = 667607, XrefRangeEnd = 667610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 GetInterpolatedCircle(Vector2 p, ref Vertex v0, ref Vertex v1, ref Vertex v2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_GetInterpolatedCircle_Private_Static_Vector4_Vector2_byref_Vertex_byref_Vertex_byref_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x000C6258 File Offset: 0x000C4458
		[CallerCount(0)]
		public unsafe static void ComputeBarycentricCoordinates(Vector2 p, Vector2 a, Vector2 b, Vector2 c, out float u, out float v, out float w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &u;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &v;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &w;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_ComputeBarycentricCoordinates_Private_Static_Void_Vector2_Vector2_Vector2_Vector2_byref_Single_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A30 RID: 10800 RVA: 0x000C6314 File Offset: 0x000C4514
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 667645, RefRangeEnd = 667648, XrefRangeStart = 667617, XrefRangeEnd = 667645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateFilledFan(Vector2 center, Vector2 radius, Vector2 miterOffset, float leftWidth, float topWidth, Color32 leftColor, Color32 topColor, float posZ, MeshWriteData mesh, ColorPage leftColorPage, ColorPage topColorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref center;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref miterOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftWidth;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topWidth;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftColor;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topColor;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftColorPage;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topColorPage;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateFilledFan_Private_Static_Void_Vector2_Vector2_Vector2_Single_Single_Color32_Color32_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x000C6460 File Offset: 0x000C4660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667660, RefRangeEnd = 667661, XrefRangeStart = 667648, XrefRangeEnd = 667660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TessellateBorderedFan(Vector2 center, Vector2 outerRadius, float leftWidth, float topWidth, Color32 leftColor, Color32 topColor, float posZ, MeshWriteData mesh, ColorPage leftColorPage, ColorPage topColorPage, ref ushort vertexCount, ref ushort indexCount, bool countOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref center;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outerRadius;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftWidth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topWidth;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftColor;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topColor;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posZ;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftColorPage;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topColorPage;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_TessellateBorderedFan_Private_Static_Void_Vector2_Vector2_Single_Single_Color32_Color32_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x000C6598 File Offset: 0x000C4798
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 667676, RefRangeEnd = 667684, XrefRangeStart = 667661, XrefRangeEnd = 667676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MirrorVertices(Rect rect, NativeSlice<Vertex> vertices, int vertexStart, int vertexCount, bool flipHorizontal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexStart;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flipHorizontal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_MirrorVertices_Private_Static_Void_Rect_NativeSlice_1_Vertex_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x000C6630 File Offset: 0x000C4830
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 667694, RefRangeEnd = 667698, XrefRangeStart = 667684, XrefRangeEnd = 667694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FlipWinding(NativeSlice<ushort> indices, int indexStart, int indexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexStart;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_FlipWinding_Private_Static_Void_NativeSlice_1_UInt16_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x000C66A0 File Offset: 0x000C48A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667720, RefRangeEnd = 667721, XrefRangeStart = 667698, XrefRangeEnd = 667720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ComputeUVs(Rect tessellatedRect, Rect textureRect, Rect uvRegion, NativeSlice<Vertex> vertices)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tessellatedRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textureRect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uvRegion;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellation.NativeMethodInfoPtr_ComputeUVs_Private_Static_Void_Rect_Rect_Rect_NativeSlice_1_Vertex_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x000C6724 File Offset: 0x000C4924
		// Note: this type is marked as 'beforefieldinit'.
		static Tessellation()
		{
			Il2CppClassPointerStore<Tessellation>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "Tessellation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tessellation>.NativeClassPtr);
			Tessellation.NativeFieldInfoPtr_kEpsilon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, "kEpsilon");
			Tessellation.NativeFieldInfoPtr_kUnusedArc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, "kUnusedArc");
			Tessellation.NativeFieldInfoPtr_kSubdivisions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, "kSubdivisions");
			Tessellation.NativeFieldInfoPtr_s_MarkerTessellateRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, "s_MarkerTessellateRect");
			Tessellation.NativeFieldInfoPtr_s_MarkerTessellateBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, "s_MarkerTessellateBorder");
			Tessellation.NativeFieldInfoPtr_s_AllEdges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, "s_AllEdges");
			Tessellation.NativeMethodInfoPtr_TessellateRect_Public_Static_Void_RectangleParams_Single_AllocMeshData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668101);
			Tessellation.NativeMethodInfoPtr_TessellateQuad_Public_Static_Void_RectangleParams_Single_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668102);
			Tessellation.NativeMethodInfoPtr_TessellateBorder_Public_Static_Void_BorderParams_Single_AllocMeshData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668103);
			Tessellation.NativeMethodInfoPtr_TessellateRoundedCorners_Private_Static_Void_byref_RectangleParams_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668104);
			Tessellation.NativeMethodInfoPtr_TessellateRoundedBorders_Private_Static_Void_byref_BorderParams_Single_MeshWriteData_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668105);
			Tessellation.NativeMethodInfoPtr_TessellateRoundedCorner_Private_Static_Void_Rect_Color32_Single_Vector2_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668106);
			Tessellation.NativeMethodInfoPtr_TessellateRoundedBorder_Private_Static_Void_Rect_Color32_Color32_Single_Vector2_Single_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668107);
			Tessellation.NativeMethodInfoPtr_IntersectLines_Private_Static_Vector2_Vector2_Vector2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668108);
			Tessellation.NativeMethodInfoPtr_LooseCompare_Private_Static_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668109);
			Tessellation.NativeMethodInfoPtr_TessellateComplexBorderCorner_Private_Static_Void_Rect_Vector2_Single_Single_Color32_Color32_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668110);
			Tessellation.NativeMethodInfoPtr_TessellateQuad_Private_Static_Void_Rect_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668111);
			Tessellation.NativeMethodInfoPtr_TessellateQuad_Private_Static_Void_Rect_Edges_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668112);
			Tessellation.NativeMethodInfoPtr_EdgesCount_Private_Static_Int32_Edges_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668113);
			Tessellation.NativeMethodInfoPtr_TessellateQuad_Private_Static_Void_Rect_Edges_ptr_Vector2_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668114);
			Tessellation.NativeMethodInfoPtr_EncodeStraightArc_Private_Static_Void_byref_Vertex_byref_Vertex_byref_Vertex_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668115);
			Tessellation.NativeMethodInfoPtr_ExpandTriangle_Private_Static_Void_byref_Vector3_byref_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668116);
			Tessellation.NativeMethodInfoPtr_TessellateQuadSingleEdge_Private_Static_Void_Rect_Edges_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668117);
			Tessellation.NativeMethodInfoPtr_TessellateStraightBorder_Private_Static_Void_Rect_Edges_Single_Color_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668118);
			Tessellation.NativeMethodInfoPtr_GetInterpolatedCircle_Private_Static_Vector4_Vector2_byref_Vertex_byref_Vertex_byref_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668119);
			Tessellation.NativeMethodInfoPtr_ComputeBarycentricCoordinates_Private_Static_Void_Vector2_Vector2_Vector2_Vector2_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668120);
			Tessellation.NativeMethodInfoPtr_TessellateFilledFan_Private_Static_Void_Vector2_Vector2_Vector2_Single_Single_Color32_Color32_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668121);
			Tessellation.NativeMethodInfoPtr_TessellateBorderedFan_Private_Static_Void_Vector2_Vector2_Single_Single_Color32_Color32_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668122);
			Tessellation.NativeMethodInfoPtr_MirrorVertices_Private_Static_Void_Rect_NativeSlice_1_Vertex_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668123);
			Tessellation.NativeMethodInfoPtr_FlipWinding_Private_Static_Void_NativeSlice_1_UInt16_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668124);
			Tessellation.NativeMethodInfoPtr_ComputeUVs_Private_Static_Void_Rect_Rect_Rect_NativeSlice_1_Vertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellation>.NativeClassPtr, 100668125);
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x000022B4 File Offset: 0x000004B4
		public Tessellation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06002A37 RID: 10807 RVA: 0x000C69C0 File Offset: 0x000C4BC0
		// (set) Token: 0x06002A38 RID: 10808 RVA: 0x000C69DE File Offset: 0x000C4BDE
		public unsafe static float kEpsilon
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Tessellation.NativeFieldInfoPtr_kEpsilon, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Tessellation.NativeFieldInfoPtr_kEpsilon, (void*)(&value));
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06002A39 RID: 10809 RVA: 0x000C69F0 File Offset: 0x000C4BF0
		// (set) Token: 0x06002A3A RID: 10810 RVA: 0x000C6A0E File Offset: 0x000C4C0E
		public unsafe static float kUnusedArc
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Tessellation.NativeFieldInfoPtr_kUnusedArc, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Tessellation.NativeFieldInfoPtr_kUnusedArc, (void*)(&value));
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06002A3B RID: 10811 RVA: 0x000C6A20 File Offset: 0x000C4C20
		// (set) Token: 0x06002A3C RID: 10812 RVA: 0x000C6A3E File Offset: 0x000C4C3E
		public unsafe static ushort kSubdivisions
		{
			get
			{
				ushort num;
				IL2CPP.il2cpp_field_static_get_value(Tessellation.NativeFieldInfoPtr_kSubdivisions, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Tessellation.NativeFieldInfoPtr_kSubdivisions, (void*)(&value));
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06002A3D RID: 10813 RVA: 0x000C6A50 File Offset: 0x000C4C50
		// (set) Token: 0x06002A3E RID: 10814 RVA: 0x000C6A6E File Offset: 0x000C4C6E
		public unsafe static ProfilerMarker s_MarkerTessellateRect
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(Tessellation.NativeFieldInfoPtr_s_MarkerTessellateRect, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Tessellation.NativeFieldInfoPtr_s_MarkerTessellateRect, (void*)(&value));
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x000C6A80 File Offset: 0x000C4C80
		// (set) Token: 0x06002A40 RID: 10816 RVA: 0x000C6A9E File Offset: 0x000C4C9E
		public unsafe static ProfilerMarker s_MarkerTessellateBorder
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(Tessellation.NativeFieldInfoPtr_s_MarkerTessellateBorder, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Tessellation.NativeFieldInfoPtr_s_MarkerTessellateBorder, (void*)(&value));
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x000C6AB0 File Offset: 0x000C4CB0
		// (set) Token: 0x06002A42 RID: 10818 RVA: 0x000C6ADB File Offset: 0x000C4CDB
		public unsafe static Il2CppStructArray<Tessellation.Edges> s_AllEdges
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Tessellation.NativeFieldInfoPtr_s_AllEdges, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Tessellation.Edges>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Tessellation.NativeFieldInfoPtr_s_AllEdges, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001D60 RID: 7520
		private static readonly IntPtr NativeFieldInfoPtr_kEpsilon;

		// Token: 0x04001D61 RID: 7521
		private static readonly IntPtr NativeFieldInfoPtr_kUnusedArc;

		// Token: 0x04001D62 RID: 7522
		private static readonly IntPtr NativeFieldInfoPtr_kSubdivisions;

		// Token: 0x04001D63 RID: 7523
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerTessellateRect;

		// Token: 0x04001D64 RID: 7524
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerTessellateBorder;

		// Token: 0x04001D65 RID: 7525
		private static readonly IntPtr NativeFieldInfoPtr_s_AllEdges;

		// Token: 0x04001D66 RID: 7526
		private static readonly IntPtr NativeMethodInfoPtr_TessellateRect_Public_Static_Void_RectangleParams_Single_AllocMeshData_Boolean_0;

		// Token: 0x04001D67 RID: 7527
		private static readonly IntPtr NativeMethodInfoPtr_TessellateQuad_Public_Static_Void_RectangleParams_Single_AllocMeshData_0;

		// Token: 0x04001D68 RID: 7528
		private static readonly IntPtr NativeMethodInfoPtr_TessellateBorder_Public_Static_Void_BorderParams_Single_AllocMeshData_0;

		// Token: 0x04001D69 RID: 7529
		private static readonly IntPtr NativeMethodInfoPtr_TessellateRoundedCorners_Private_Static_Void_byref_RectangleParams_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D6A RID: 7530
		private static readonly IntPtr NativeMethodInfoPtr_TessellateRoundedBorders_Private_Static_Void_byref_BorderParams_Single_MeshWriteData_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D6B RID: 7531
		private static readonly IntPtr NativeMethodInfoPtr_TessellateRoundedCorner_Private_Static_Void_Rect_Color32_Single_Vector2_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D6C RID: 7532
		private static readonly IntPtr NativeMethodInfoPtr_TessellateRoundedBorder_Private_Static_Void_Rect_Color32_Color32_Single_Vector2_Single_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D6D RID: 7533
		private static readonly IntPtr NativeMethodInfoPtr_IntersectLines_Private_Static_Vector2_Vector2_Vector2_Vector2_Vector2_0;

		// Token: 0x04001D6E RID: 7534
		private static readonly IntPtr NativeMethodInfoPtr_LooseCompare_Private_Static_Int32_Single_Single_0;

		// Token: 0x04001D6F RID: 7535
		private static readonly IntPtr NativeMethodInfoPtr_TessellateComplexBorderCorner_Private_Static_Void_Rect_Vector2_Single_Single_Color32_Color32_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D70 RID: 7536
		private static readonly IntPtr NativeMethodInfoPtr_TessellateQuad_Private_Static_Void_Rect_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D71 RID: 7537
		private static readonly IntPtr NativeMethodInfoPtr_TessellateQuad_Private_Static_Void_Rect_Edges_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D72 RID: 7538
		private static readonly IntPtr NativeMethodInfoPtr_EdgesCount_Private_Static_Int32_Edges_0;

		// Token: 0x04001D73 RID: 7539
		private static readonly IntPtr NativeMethodInfoPtr_TessellateQuad_Private_Static_Void_Rect_Edges_ptr_Vector2_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D74 RID: 7540
		private static readonly IntPtr NativeMethodInfoPtr_EncodeStraightArc_Private_Static_Void_byref_Vertex_byref_Vertex_byref_Vertex_Single_0;

		// Token: 0x04001D75 RID: 7541
		private static readonly IntPtr NativeMethodInfoPtr_ExpandTriangle_Private_Static_Void_byref_Vector3_byref_Vector3_Vector3_Single_0;

		// Token: 0x04001D76 RID: 7542
		private static readonly IntPtr NativeMethodInfoPtr_TessellateQuadSingleEdge_Private_Static_Void_Rect_Edges_Color32_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D77 RID: 7543
		private static readonly IntPtr NativeMethodInfoPtr_TessellateStraightBorder_Private_Static_Void_Rect_Edges_Single_Color_Single_MeshWriteData_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D78 RID: 7544
		private static readonly IntPtr NativeMethodInfoPtr_GetInterpolatedCircle_Private_Static_Vector4_Vector2_byref_Vertex_byref_Vertex_byref_Vertex_0;

		// Token: 0x04001D79 RID: 7545
		private static readonly IntPtr NativeMethodInfoPtr_ComputeBarycentricCoordinates_Private_Static_Void_Vector2_Vector2_Vector2_Vector2_byref_Single_byref_Single_byref_Single_0;

		// Token: 0x04001D7A RID: 7546
		private static readonly IntPtr NativeMethodInfoPtr_TessellateFilledFan_Private_Static_Void_Vector2_Vector2_Vector2_Single_Single_Color32_Color32_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D7B RID: 7547
		private static readonly IntPtr NativeMethodInfoPtr_TessellateBorderedFan_Private_Static_Void_Vector2_Vector2_Single_Single_Color32_Color32_Single_MeshWriteData_ColorPage_ColorPage_byref_UInt16_byref_UInt16_Boolean_0;

		// Token: 0x04001D7C RID: 7548
		private static readonly IntPtr NativeMethodInfoPtr_MirrorVertices_Private_Static_Void_Rect_NativeSlice_1_Vertex_Int32_Int32_Boolean_0;

		// Token: 0x04001D7D RID: 7549
		private static readonly IntPtr NativeMethodInfoPtr_FlipWinding_Private_Static_Void_NativeSlice_1_UInt16_Int32_Int32_0;

		// Token: 0x04001D7E RID: 7550
		private static readonly IntPtr NativeMethodInfoPtr_ComputeUVs_Private_Static_Void_Rect_Rect_Rect_NativeSlice_1_Vertex_0;

		// Token: 0x0200031E RID: 798
		public enum Edges
		{
			// Token: 0x04001D80 RID: 7552
			None,
			// Token: 0x04001D81 RID: 7553
			Left,
			// Token: 0x04001D82 RID: 7554
			Top,
			// Token: 0x04001D83 RID: 7555
			Right = 4,
			// Token: 0x04001D84 RID: 7556
			Bottom = 8,
			// Token: 0x04001D85 RID: 7557
			All = 15
		}
	}
}
