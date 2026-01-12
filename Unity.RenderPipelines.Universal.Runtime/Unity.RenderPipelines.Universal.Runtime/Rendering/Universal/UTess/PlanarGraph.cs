using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001D2 RID: 466
	[StructLayout(2)]
	public struct PlanarGraph
	{
		// Token: 0x06001F80 RID: 8064 RVA: 0x00087BB4 File Offset: 0x00085DB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747311, RefRangeEnd = 747312, XrefRangeStart = 747301, XrefRangeEnd = 747311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveDuplicateEdges(ref NativeArray<int2> edges, ref int edgeCount, NativeArray<int> duplicates, int duplicateCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(edges);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &edgeCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(duplicates));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duplicateCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlanarGraph.NativeMethodInfoPtr_RemoveDuplicateEdges_Internal_Static_Void_byref_NativeArray_1_int2_byref_Int32_NativeArray_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x00087C44 File Offset: 0x00085E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747312, XrefRangeEnd = 747319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckCollinear(double2 a0, double2 a1, double2 b0, double2 b1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlanarGraph.NativeMethodInfoPtr_CheckCollinear_Internal_Static_Boolean_double2_double2_double2_double2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x00087CD0 File Offset: 0x00085ED0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 747361, RefRangeEnd = 747363, XrefRangeStart = 747319, XrefRangeEnd = 747361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LineLineIntersection(double2 a0, double2 a1, double2 b0, double2 b1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlanarGraph.NativeMethodInfoPtr_LineLineIntersection_Internal_Static_Boolean_double2_double2_double2_double2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x00087D5C File Offset: 0x00085F5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747372, RefRangeEnd = 747373, XrefRangeStart = 747363, XrefRangeEnd = 747372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LineLineIntersection(double2 p1, double2 p2, double2 p3, double2 p4, ref double2 result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p3;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p4;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlanarGraph.NativeMethodInfoPtr_LineLineIntersection_Internal_Static_Boolean_double2_double2_double2_double2_byref_double2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x00087DFC File Offset: 0x00085FFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747395, RefRangeEnd = 747396, XrefRangeStart = 747373, XrefRangeEnd = 747395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CalculateEdgeIntersections(NativeArray<int2> edges, int edgeCount, NativeArray<double2> points, int pointCount, ref NativeArray<int2> results, ref NativeArray<double2> intersects, ref int resultCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edgeCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(results);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(intersects);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &resultCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlanarGraph.NativeMethodInfoPtr_CalculateEdgeIntersections_Internal_Static_Boolean_NativeArray_1_int2_Int32_NativeArray_1_double2_Int32_byref_NativeArray_1_int2_byref_NativeArray_1_double2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x00087EE4 File Offset: 0x000860E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747402, RefRangeEnd = 747403, XrefRangeStart = 747396, XrefRangeEnd = 747402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CalculateTJunctions(NativeArray<int2> edges, int edgeCount, NativeArray<double2> points, int pointCount, NativeArray<int2> results, ref int resultCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edgeCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(results));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &resultCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlanarGraph.NativeMethodInfoPtr_CalculateTJunctions_Internal_Static_Boolean_NativeArray_1_int2_Int32_NativeArray_1_double2_Int32_NativeArray_1_int2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x00087FB8 File Offset: 0x000861B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747413, RefRangeEnd = 747414, XrefRangeStart = 747403, XrefRangeEnd = 747413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CutEdges(ref NativeArray<double2> points, ref int pointCount, ref NativeArray<int2> edges, ref int edgeCount, ref NativeArray<int2> tJunctions, ref int tJunctionCount, NativeArray<int2> intersections, NativeArray<double2> intersects, int intersectionCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(points);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pointCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(edges);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &edgeCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(tJunctions);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tJunctionCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(intersections));
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(intersects));
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref intersectionCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlanarGraph.NativeMethodInfoPtr_CutEdges_Internal_Static_Boolean_byref_NativeArray_1_double2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_NativeArray_1_int2_NativeArray_1_double2_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x000880D0 File Offset: 0x000862D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747437, RefRangeEnd = 747438, XrefRangeStart = 747414, XrefRangeEnd = 747437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveDuplicatePoints(ref NativeArray<double2> points, ref int pointCount, ref NativeArray<int> duplicates, ref int duplicateCount, Allocator allocator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(points);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pointCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(duplicates);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &duplicateCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allocator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlanarGraph.NativeMethodInfoPtr_RemoveDuplicatePoints_Internal_Static_Void_byref_NativeArray_1_double2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_Allocator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x00088170 File Offset: 0x00086370
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747510, RefRangeEnd = 747511, XrefRangeStart = 747438, XrefRangeEnd = 747510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Validate(Allocator allocator, NativeArray<float2> inputPoints, int pointCount, NativeArray<int2> inputEdges, int edgeCount, ref NativeArray<float2> outputPoints, ref int outputPointCount, ref NativeArray<int2> outputEdges, ref int outputEdgeCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(inputPoints));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(inputEdges));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edgeCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outputPoints);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outputPointCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outputEdges);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outputEdgeCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlanarGraph.NativeMethodInfoPtr_Validate_Internal_Static_Boolean_Allocator_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x00088280 File Offset: 0x00086480
		// Note: this type is marked as 'beforefieldinit'.
		static PlanarGraph()
		{
			Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "PlanarGraph");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr);
			PlanarGraph.NativeFieldInfoPtr_kEpsilon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, "kEpsilon");
			PlanarGraph.NativeFieldInfoPtr_kMaxIntersectionTolerance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, "kMaxIntersectionTolerance");
			PlanarGraph.NativeMethodInfoPtr_RemoveDuplicateEdges_Internal_Static_Void_byref_NativeArray_1_int2_byref_Int32_NativeArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, 100665965);
			PlanarGraph.NativeMethodInfoPtr_CheckCollinear_Internal_Static_Boolean_double2_double2_double2_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, 100665966);
			PlanarGraph.NativeMethodInfoPtr_LineLineIntersection_Internal_Static_Boolean_double2_double2_double2_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, 100665967);
			PlanarGraph.NativeMethodInfoPtr_LineLineIntersection_Internal_Static_Boolean_double2_double2_double2_double2_byref_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, 100665968);
			PlanarGraph.NativeMethodInfoPtr_CalculateEdgeIntersections_Internal_Static_Boolean_NativeArray_1_int2_Int32_NativeArray_1_double2_Int32_byref_NativeArray_1_int2_byref_NativeArray_1_double2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, 100665969);
			PlanarGraph.NativeMethodInfoPtr_CalculateTJunctions_Internal_Static_Boolean_NativeArray_1_int2_Int32_NativeArray_1_double2_Int32_NativeArray_1_int2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, 100665970);
			PlanarGraph.NativeMethodInfoPtr_CutEdges_Internal_Static_Boolean_byref_NativeArray_1_double2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_NativeArray_1_int2_NativeArray_1_double2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, 100665971);
			PlanarGraph.NativeMethodInfoPtr_RemoveDuplicatePoints_Internal_Static_Void_byref_NativeArray_1_double2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_Allocator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, 100665972);
			PlanarGraph.NativeMethodInfoPtr_Validate_Internal_Static_Boolean_Allocator_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, 100665973);
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x0008838C File Offset: 0x0008658C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PlanarGraph>.NativeClassPtr, ref this));
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06001F8B RID: 8075 RVA: 0x000883A0 File Offset: 0x000865A0
		// (set) Token: 0x06001F8C RID: 8076 RVA: 0x000883BE File Offset: 0x000865BE
		public unsafe static double kEpsilon
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(PlanarGraph.NativeFieldInfoPtr_kEpsilon, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlanarGraph.NativeFieldInfoPtr_kEpsilon, (void*)(&value));
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06001F8D RID: 8077 RVA: 0x000883D0 File Offset: 0x000865D0
		// (set) Token: 0x06001F8E RID: 8078 RVA: 0x000883EE File Offset: 0x000865EE
		public unsafe static int kMaxIntersectionTolerance
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PlanarGraph.NativeFieldInfoPtr_kMaxIntersectionTolerance, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlanarGraph.NativeFieldInfoPtr_kMaxIntersectionTolerance, (void*)(&value));
			}
		}

		// Token: 0x040015F2 RID: 5618
		private static readonly IntPtr NativeFieldInfoPtr_kEpsilon;

		// Token: 0x040015F3 RID: 5619
		private static readonly IntPtr NativeFieldInfoPtr_kMaxIntersectionTolerance;

		// Token: 0x040015F4 RID: 5620
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDuplicateEdges_Internal_Static_Void_byref_NativeArray_1_int2_byref_Int32_NativeArray_1_Int32_Int32_0;

		// Token: 0x040015F5 RID: 5621
		private static readonly IntPtr NativeMethodInfoPtr_CheckCollinear_Internal_Static_Boolean_double2_double2_double2_double2_0;

		// Token: 0x040015F6 RID: 5622
		private static readonly IntPtr NativeMethodInfoPtr_LineLineIntersection_Internal_Static_Boolean_double2_double2_double2_double2_0;

		// Token: 0x040015F7 RID: 5623
		private static readonly IntPtr NativeMethodInfoPtr_LineLineIntersection_Internal_Static_Boolean_double2_double2_double2_double2_byref_double2_0;

		// Token: 0x040015F8 RID: 5624
		private static readonly IntPtr NativeMethodInfoPtr_CalculateEdgeIntersections_Internal_Static_Boolean_NativeArray_1_int2_Int32_NativeArray_1_double2_Int32_byref_NativeArray_1_int2_byref_NativeArray_1_double2_byref_Int32_0;

		// Token: 0x040015F9 RID: 5625
		private static readonly IntPtr NativeMethodInfoPtr_CalculateTJunctions_Internal_Static_Boolean_NativeArray_1_int2_Int32_NativeArray_1_double2_Int32_NativeArray_1_int2_byref_Int32_0;

		// Token: 0x040015FA RID: 5626
		private static readonly IntPtr NativeMethodInfoPtr_CutEdges_Internal_Static_Boolean_byref_NativeArray_1_double2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_NativeArray_1_int2_NativeArray_1_double2_Int32_0;

		// Token: 0x040015FB RID: 5627
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDuplicatePoints_Internal_Static_Void_byref_NativeArray_1_double2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_Allocator_0;

		// Token: 0x040015FC RID: 5628
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Internal_Static_Boolean_Allocator_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_0;
	}
}
