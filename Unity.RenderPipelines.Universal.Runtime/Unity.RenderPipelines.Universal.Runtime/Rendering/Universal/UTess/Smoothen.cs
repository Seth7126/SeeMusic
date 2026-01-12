using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001D4 RID: 468
	[StructLayout(2)]
	public struct Smoothen
	{
		// Token: 0x06001F9D RID: 8093 RVA: 0x000889E8 File Offset: 0x00086BE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747566, XrefRangeEnd = 747572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RefineEdges(ref NativeArray<int4> refinedEdges, ref NativeArray<int4> delaEdges, ref int delaEdgeCount, ref NativeArray<int4> voronoiEdges)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(refinedEdges);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(delaEdges);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &delaEdgeCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(voronoiEdges);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Smoothen.NativeMethodInfoPtr_RefineEdges_Private_Static_Void_byref_NativeArray_1_int4_byref_NativeArray_1_int4_byref_Int32_byref_NativeArray_1_int4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x00088A7C File Offset: 0x00086C7C
		[CallerCount(0)]
		public unsafe static void GetAffectingEdges(int pointIndex, NativeArray<int4> edges, int edgeCount, ref NativeArray<int> resultSet, ref NativeArray<int> checkSet, ref int resultCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edgeCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(resultSet);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(checkSet);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &resultCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Smoothen.NativeMethodInfoPtr_GetAffectingEdges_Private_Static_Void_Int32_NativeArray_1_int4_Int32_byref_NativeArray_1_Int32_byref_NativeArray_1_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x00088B38 File Offset: 0x00086D38
		[CallerCount(0)]
		public unsafe static void CentroidByPoints(int triIndex, NativeArray<UTriangle> triangles, ref NativeArray<int> centroidTris, ref int centroidCount, ref float2 aggregate, ref float2 point)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref triIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(triangles));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(centroidTris);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &centroidCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &aggregate;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &point;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Smoothen.NativeMethodInfoPtr_CentroidByPoints_Private_Static_Void_Int32_NativeArray_1_UTriangle_byref_NativeArray_1_Int32_byref_Int32_byref_float2_byref_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x00088BF0 File Offset: 0x00086DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747572, XrefRangeEnd = 747573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CentroidByPolygon(int4 e, NativeArray<UTriangle> triangles, ref float2 centroid, ref float area, ref float distance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref e;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(triangles));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &centroid;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &area;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &distance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Smoothen.NativeMethodInfoPtr_CentroidByPolygon_Private_Static_Void_int4_NativeArray_1_UTriangle_byref_float2_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x00088C90 File Offset: 0x00086E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747573, XrefRangeEnd = 747578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ConnectTriangles(ref NativeArray<int4> connectedTri, ref NativeArray<int> affectEdges, ref NativeArray<int> checkSet, NativeArray<int4> voronoiEdges, int triangleCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(connectedTri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(affectEdges);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(checkSet);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(voronoiEdges));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref triangleCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Smoothen.NativeMethodInfoPtr_ConnectTriangles_Private_Static_Boolean_byref_NativeArray_1_int4_byref_NativeArray_1_Int32_byref_NativeArray_1_Int32_NativeArray_1_int4_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x00088D4C File Offset: 0x00086F4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747657, RefRangeEnd = 747658, XrefRangeStart = 747578, XrefRangeEnd = 747657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Condition(Allocator allocator, ref NativeArray<float2> pgPoints, int pgPointCount, NativeArray<int2> pgEdges, int pgEdgeCount, ref NativeArray<float2> vertices, ref int vertexCount, ref NativeArray<int> indices, ref int indexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(pgPoints);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pgPointCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pgEdges));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pgEdgeCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(vertices);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(indices);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Smoothen.NativeMethodInfoPtr_Condition_Internal_Static_Boolean_Allocator_byref_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x00088E58 File Offset: 0x00087058
		// Note: this type is marked as 'beforefieldinit'.
		static Smoothen()
		{
			Il2CppClassPointerStore<Smoothen>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "Smoothen");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Smoothen>.NativeClassPtr);
			Smoothen.NativeFieldInfoPtr_kMaxAreaTolerance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Smoothen>.NativeClassPtr, "kMaxAreaTolerance");
			Smoothen.NativeFieldInfoPtr_kMaxEdgeTolerance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Smoothen>.NativeClassPtr, "kMaxEdgeTolerance");
			Smoothen.NativeMethodInfoPtr_RefineEdges_Private_Static_Void_byref_NativeArray_1_int4_byref_NativeArray_1_int4_byref_Int32_byref_NativeArray_1_int4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Smoothen>.NativeClassPtr, 100665982);
			Smoothen.NativeMethodInfoPtr_GetAffectingEdges_Private_Static_Void_Int32_NativeArray_1_int4_Int32_byref_NativeArray_1_Int32_byref_NativeArray_1_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Smoothen>.NativeClassPtr, 100665983);
			Smoothen.NativeMethodInfoPtr_CentroidByPoints_Private_Static_Void_Int32_NativeArray_1_UTriangle_byref_NativeArray_1_Int32_byref_Int32_byref_float2_byref_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Smoothen>.NativeClassPtr, 100665984);
			Smoothen.NativeMethodInfoPtr_CentroidByPolygon_Private_Static_Void_int4_NativeArray_1_UTriangle_byref_float2_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Smoothen>.NativeClassPtr, 100665985);
			Smoothen.NativeMethodInfoPtr_ConnectTriangles_Private_Static_Boolean_byref_NativeArray_1_int4_byref_NativeArray_1_Int32_byref_NativeArray_1_Int32_NativeArray_1_int4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Smoothen>.NativeClassPtr, 100665986);
			Smoothen.NativeMethodInfoPtr_Condition_Internal_Static_Boolean_Allocator_byref_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Smoothen>.NativeClassPtr, 100665987);
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x00088F28 File Offset: 0x00087128
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Smoothen>.NativeClassPtr, ref this));
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06001FA5 RID: 8101 RVA: 0x00088F3C File Offset: 0x0008713C
		// (set) Token: 0x06001FA6 RID: 8102 RVA: 0x00088F5A File Offset: 0x0008715A
		public unsafe static float kMaxAreaTolerance
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Smoothen.NativeFieldInfoPtr_kMaxAreaTolerance, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Smoothen.NativeFieldInfoPtr_kMaxAreaTolerance, (void*)(&value));
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06001FA7 RID: 8103 RVA: 0x00088F6C File Offset: 0x0008716C
		// (set) Token: 0x06001FA8 RID: 8104 RVA: 0x00088F8A File Offset: 0x0008718A
		public unsafe static float kMaxEdgeTolerance
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Smoothen.NativeFieldInfoPtr_kMaxEdgeTolerance, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Smoothen.NativeFieldInfoPtr_kMaxEdgeTolerance, (void*)(&value));
			}
		}

		// Token: 0x04001606 RID: 5638
		private static readonly IntPtr NativeFieldInfoPtr_kMaxAreaTolerance;

		// Token: 0x04001607 RID: 5639
		private static readonly IntPtr NativeFieldInfoPtr_kMaxEdgeTolerance;

		// Token: 0x04001608 RID: 5640
		private static readonly IntPtr NativeMethodInfoPtr_RefineEdges_Private_Static_Void_byref_NativeArray_1_int4_byref_NativeArray_1_int4_byref_Int32_byref_NativeArray_1_int4_0;

		// Token: 0x04001609 RID: 5641
		private static readonly IntPtr NativeMethodInfoPtr_GetAffectingEdges_Private_Static_Void_Int32_NativeArray_1_int4_Int32_byref_NativeArray_1_Int32_byref_NativeArray_1_Int32_byref_Int32_0;

		// Token: 0x0400160A RID: 5642
		private static readonly IntPtr NativeMethodInfoPtr_CentroidByPoints_Private_Static_Void_Int32_NativeArray_1_UTriangle_byref_NativeArray_1_Int32_byref_Int32_byref_float2_byref_float2_0;

		// Token: 0x0400160B RID: 5643
		private static readonly IntPtr NativeMethodInfoPtr_CentroidByPolygon_Private_Static_Void_int4_NativeArray_1_UTriangle_byref_float2_byref_Single_byref_Single_0;

		// Token: 0x0400160C RID: 5644
		private static readonly IntPtr NativeMethodInfoPtr_ConnectTriangles_Private_Static_Boolean_byref_NativeArray_1_int4_byref_NativeArray_1_Int32_byref_NativeArray_1_Int32_NativeArray_1_int4_Int32_0;

		// Token: 0x0400160D RID: 5645
		private static readonly IntPtr NativeMethodInfoPtr_Condition_Internal_Static_Boolean_Allocator_byref_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_0;
	}
}
