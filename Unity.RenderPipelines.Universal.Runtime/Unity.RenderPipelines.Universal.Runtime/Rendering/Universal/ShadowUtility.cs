using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering.Universal.LibTessDotNet;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000052 RID: 82
	public class ShadowUtility : Object
	{
		// Token: 0x0600059C RID: 1436 RVA: 0x0001C478 File Offset: 0x0001A678
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 725837, RefRangeEnd = 725840, XrefRangeStart = 725817, XrefRangeEnd = 725837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ShadowUtility.Edge CreateEdge(int triangleIndexA, int triangleIndexB, List<Vector3> vertices, List<int> triangles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref triangleIndexA;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref triangleIndexB;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triangles);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr_CreateEdge_Private_Static_Edge_Int32_Int32_List_1_Vector3_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001C510 File Offset: 0x0001A710
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 725852, RefRangeEnd = 725853, XrefRangeStart = 725840, XrefRangeEnd = 725852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PopulateEdgeArray(List<Vector3> vertices, List<int> triangles, List<ShadowUtility.Edge> edges)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triangles);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(edges);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr_PopulateEdgeArray_Private_Static_Void_List_1_Vector3_List_1_Int32_List_1_Edge_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001C58C File Offset: 0x0001A78C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 725861, RefRangeEnd = 725862, XrefRangeStart = 725853, XrefRangeEnd = 725861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsOutsideEdge(int edgeIndex, List<ShadowUtility.Edge> edgesToProcess)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref edgeIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(edgesToProcess);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr_IsOutsideEdge_Private_Static_Boolean_Int32_List_1_Edge_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001C5F8 File Offset: 0x0001A7F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725862, XrefRangeEnd = 725866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SortEdges(List<ShadowUtility.Edge> edgesToProcess)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(edgesToProcess);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr_SortEdges_Private_Static_Void_List_1_Edge_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001C644 File Offset: 0x0001A844
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 725898, RefRangeEnd = 725899, XrefRangeStart = 725866, XrefRangeEnd = 725898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateShadowTriangles(List<Vector3> vertices, List<Color> colors, List<int> triangles, List<Vector4> tangents, List<ShadowUtility.Edge> edges)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colors);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triangles);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tangents);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(edges);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr_CreateShadowTriangles_Private_Static_Void_List_1_Vector3_List_1_Color_List_1_Int32_List_1_Vector4_List_1_Edge_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001C6F0 File Offset: 0x0001A8F0
		[CallerCount(0)]
		public unsafe static Object InterpCustomVertexData(Vec3 position, Il2CppReferenceArray<Object> data, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr_InterpCustomVertexData_Private_Static_Object_Vec3_Il2CppReferenceArray_1_Object_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001C77C File Offset: 0x0001A97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725899, XrefRangeEnd = 725904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeTangents(int tangentsToAdd, List<Vector4> tangents)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tangentsToAdd;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tangents);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr_InitializeTangents_Private_Static_Void_Int32_List_1_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001C7DC File Offset: 0x0001A9DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 725910, RefRangeEnd = 725912, XrefRangeStart = 725904, XrefRangeEnd = 725910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds CalculateLocalBounds(Il2CppStructArray<Vector3> inVertices)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inVertices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr_CalculateLocalBounds_Internal_Static_Bounds_Il2CppStructArray_1_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001C834 File Offset: 0x0001AA34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 726066, RefRangeEnd = 726068, XrefRangeStart = 725912, XrefRangeEnd = 726066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds GenerateShadowMesh(Mesh mesh, Il2CppStructArray<Vector3> shapePath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shapePath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr_GenerateShadowMesh_Public_Static_Bounds_Mesh_Il2CppStructArray_1_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001C8A4 File Offset: 0x0001AAA4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShadowUtility()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001C8F0 File Offset: 0x0001AAF0
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowUtility()
		{
			Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShadowUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr);
			ShadowUtility.NativeMethodInfoPtr_CreateEdge_Private_Static_Edge_Int32_Int32_List_1_Vector3_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663894);
			ShadowUtility.NativeMethodInfoPtr_PopulateEdgeArray_Private_Static_Void_List_1_Vector3_List_1_Int32_List_1_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663895);
			ShadowUtility.NativeMethodInfoPtr_IsOutsideEdge_Private_Static_Boolean_Int32_List_1_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663896);
			ShadowUtility.NativeMethodInfoPtr_SortEdges_Private_Static_Void_List_1_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663897);
			ShadowUtility.NativeMethodInfoPtr_CreateShadowTriangles_Private_Static_Void_List_1_Vector3_List_1_Color_List_1_Int32_List_1_Vector4_List_1_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663898);
			ShadowUtility.NativeMethodInfoPtr_InterpCustomVertexData_Private_Static_Object_Vec3_Il2CppReferenceArray_1_Object_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663899);
			ShadowUtility.NativeMethodInfoPtr_InitializeTangents_Private_Static_Void_Int32_List_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663900);
			ShadowUtility.NativeMethodInfoPtr_CalculateLocalBounds_Internal_Static_Bounds_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663901);
			ShadowUtility.NativeMethodInfoPtr_GenerateShadowMesh_Public_Static_Bounds_Mesh_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663902);
			ShadowUtility.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, 100663903);
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ShadowUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_CreateEdge_Private_Static_Edge_Int32_Int32_List_1_Vector3_List_1_Int32_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_PopulateEdgeArray_Private_Static_Void_List_1_Vector3_List_1_Int32_List_1_Edge_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_IsOutsideEdge_Private_Static_Boolean_Int32_List_1_Edge_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr_SortEdges_Private_Static_Void_List_1_Edge_0;

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeMethodInfoPtr_CreateShadowTriangles_Private_Static_Void_List_1_Vector3_List_1_Color_List_1_Int32_List_1_Vector4_List_1_Edge_0;

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeMethodInfoPtr_InterpCustomVertexData_Private_Static_Object_Vec3_Il2CppReferenceArray_1_Object_Il2CppStructArray_1_Single_0;

		// Token: 0x0400045C RID: 1116
		private static readonly IntPtr NativeMethodInfoPtr_InitializeTangents_Private_Static_Void_Int32_List_1_Vector4_0;

		// Token: 0x0400045D RID: 1117
		private static readonly IntPtr NativeMethodInfoPtr_CalculateLocalBounds_Internal_Static_Bounds_Il2CppStructArray_1_Vector3_0;

		// Token: 0x0400045E RID: 1118
		private static readonly IntPtr NativeMethodInfoPtr_GenerateShadowMesh_Public_Static_Bounds_Mesh_Il2CppStructArray_1_Vector3_0;

		// Token: 0x0400045F RID: 1119
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000053 RID: 83
		[StructLayout(2)]
		public struct Edge
		{
			// Token: 0x060005A8 RID: 1448 RVA: 0x0001C9E8 File Offset: 0x0001ABE8
			[CallerCount(0)]
			public unsafe void AssignVertexIndices(int vi0, int vi1)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref vi0;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vi1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.Edge.NativeMethodInfoPtr_AssignVertexIndices_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005A9 RID: 1449 RVA: 0x0001CA40 File Offset: 0x0001AC40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725801, XrefRangeEnd = 725805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Compare(ShadowUtility.Edge a, ShadowUtility.Edge b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.Edge.NativeMethodInfoPtr_Compare_Public_Int32_Edge_Edge_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x0001CAA8 File Offset: 0x0001ACA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725805, XrefRangeEnd = 725808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int CompareTo(ShadowUtility.Edge edgeToCompare)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref edgeToCompare;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.Edge.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Edge_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005AB RID: 1451 RVA: 0x0001CAFC File Offset: 0x0001ACFC
			// Note: this type is marked as 'beforefieldinit'.
			static Edge()
			{
				Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, "Edge");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr);
				ShadowUtility.Edge.NativeFieldInfoPtr_vertexIndex0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr, "vertexIndex0");
				ShadowUtility.Edge.NativeFieldInfoPtr_vertexIndex1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr, "vertexIndex1");
				ShadowUtility.Edge.NativeFieldInfoPtr_tangent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr, "tangent");
				ShadowUtility.Edge.NativeFieldInfoPtr_compareReversed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr, "compareReversed");
				ShadowUtility.Edge.NativeMethodInfoPtr_AssignVertexIndices_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr, 100663904);
				ShadowUtility.Edge.NativeMethodInfoPtr_Compare_Public_Int32_Edge_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr, 100663905);
				ShadowUtility.Edge.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Edge_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr, 100663906);
			}

			// Token: 0x060005AC RID: 1452 RVA: 0x0001CBB3 File Offset: 0x0001ADB3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShadowUtility.Edge>.NativeClassPtr, ref this));
			}

			// Token: 0x04000460 RID: 1120
			private static readonly IntPtr NativeFieldInfoPtr_vertexIndex0;

			// Token: 0x04000461 RID: 1121
			private static readonly IntPtr NativeFieldInfoPtr_vertexIndex1;

			// Token: 0x04000462 RID: 1122
			private static readonly IntPtr NativeFieldInfoPtr_tangent;

			// Token: 0x04000463 RID: 1123
			private static readonly IntPtr NativeFieldInfoPtr_compareReversed;

			// Token: 0x04000464 RID: 1124
			private static readonly IntPtr NativeMethodInfoPtr_AssignVertexIndices_Public_Void_Int32_Int32_0;

			// Token: 0x04000465 RID: 1125
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Int32_Edge_Edge_0;

			// Token: 0x04000466 RID: 1126
			private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Edge_0;

			// Token: 0x04000467 RID: 1127
			[FieldOffset(0)]
			public int vertexIndex0;

			// Token: 0x04000468 RID: 1128
			[FieldOffset(4)]
			public int vertexIndex1;

			// Token: 0x04000469 RID: 1129
			[FieldOffset(8)]
			public Vector4 tangent;

			// Token: 0x0400046A RID: 1130
			[FieldOffset(24)]
			[MarshalAs(4)]
			public bool compareReversed;
		}

		// Token: 0x02000054 RID: 84
		[ObfuscatedName("UnityEngine.Rendering.Universal.ShadowUtility/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique : Object
		{
			// Token: 0x060005AD RID: 1453 RVA: 0x0001CBC8 File Offset: 0x0001ADC8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005AE RID: 1454 RVA: 0x0001CC14 File Offset: 0x0001AE14
			[CallerCount(0)]
			public unsafe int _GenerateShadowMesh_b__9_0(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeMethodInfoPtr__GenerateShadowMesh_b__9_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005AF RID: 1455 RVA: 0x0001CC78 File Offset: 0x0001AE78
			[CallerCount(0)]
			public unsafe Vector3 _GenerateShadowMesh_b__9_1(ContourVertex v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeMethodInfoPtr__GenerateShadowMesh_b__9_1_Internal_Vector3_ContourVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005B0 RID: 1456 RVA: 0x0001CCE4 File Offset: 0x0001AEE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725808, XrefRangeEnd = 725817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Color _GenerateShadowMesh_b__9_2(ContourVertex v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(v));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeMethodInfoPtr__GenerateShadowMesh_b__9_2_Internal_Color_ContourVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005B1 RID: 1457 RVA: 0x0001CD50 File Offset: 0x0001AF50
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique()
			{
				Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShadowUtility>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr);
				ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr, "<>9");
				ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr, "<>9__9_0");
				ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr, "<>9__9_1");
				ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9__9_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr, "<>9__9_2");
				ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr, 100663908);
				ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeMethodInfoPtr__GenerateShadowMesh_b__9_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr, 100663909);
				ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeMethodInfoPtr__GenerateShadowMesh_b__9_1_Internal_Vector3_ContourVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr, 100663910);
				ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeMethodInfoPtr__GenerateShadowMesh_b__9_2_Internal_Color_ContourVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>.NativeClassPtr, 100663911);
			}

			// Token: 0x060005B2 RID: 1458 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001F5 RID: 501
			// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001CE1C File Offset: 0x0001B01C
			// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0001CE47 File Offset: 0x0001B047
			public unsafe static ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F6 RID: 502
			// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001CE5C File Offset: 0x0001B05C
			// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0001CE87 File Offset: 0x0001B087
			public unsafe static Func<int, int> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F7 RID: 503
			// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001CE9C File Offset: 0x0001B09C
			// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0001CEC7 File Offset: 0x0001B0C7
			public unsafe static Func<ContourVertex, Vector3> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ContourVertex, Vector3>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F8 RID: 504
			// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001CEDC File Offset: 0x0001B0DC
			// (set) Token: 0x060005BA RID: 1466 RVA: 0x0001CF07 File Offset: 0x0001B107
			public unsafe static Func<ContourVertex, Color> __9__9_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9__9_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ContourVertex, Color>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ShadowUtility.ObjectCompilerGeneratedNPrivateSealedObFu2InCoInFu2VeCoUnique.NativeFieldInfoPtr___9__9_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400046B RID: 1131
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400046C RID: 1132
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400046D RID: 1133
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x0400046E RID: 1134
			private static readonly IntPtr NativeFieldInfoPtr___9__9_2;

			// Token: 0x0400046F RID: 1135
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000470 RID: 1136
			private static readonly IntPtr NativeMethodInfoPtr__GenerateShadowMesh_b__9_0_Internal_Int32_Int32_0;

			// Token: 0x04000471 RID: 1137
			private static readonly IntPtr NativeMethodInfoPtr__GenerateShadowMesh_b__9_1_Internal_Vector3_ContourVertex_0;

			// Token: 0x04000472 RID: 1138
			private static readonly IntPtr NativeMethodInfoPtr__GenerateShadowMesh_b__9_2_Internal_Color_ContourVertex_0;
		}
	}
}
