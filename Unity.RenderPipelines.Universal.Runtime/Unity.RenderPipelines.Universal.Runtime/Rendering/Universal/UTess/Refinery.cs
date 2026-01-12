using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001D3 RID: 467
	[StructLayout(2)]
	public struct Refinery
	{
		// Token: 0x06001F8F RID: 8079 RVA: 0x00088400 File Offset: 0x00086600
		[CallerCount(0)]
		public unsafe static bool RequiresRefining(UTriangle tri, float maxArea)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tri;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxArea;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Refinery.NativeMethodInfoPtr_RequiresRefining_Private_Static_Boolean_UTriangle_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x00088468 File Offset: 0x00086668
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747513, RefRangeEnd = 747514, XrefRangeStart = 747511, XrefRangeEnd = 747513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FetchEncroachedSegments(NativeArray<float2> pgPoints, int pgPointCount, NativeArray<int2> pgEdges, int pgEdgeCount, ref NativeArray<UEncroachingSegment> encroach, ref int encroachCount, UCircle c)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pgPoints));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pgPointCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pgEdges));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pgEdgeCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(encroach);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &encroachCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Refinery.NativeMethodInfoPtr_FetchEncroachedSegments_Private_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_UEncroachingSegment_byref_Int32_UCircle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x0008853C File Offset: 0x0008673C
		[CallerCount(0)]
		public unsafe static void InsertVertex(ref NativeArray<float2> pgPoints, ref int pgPointCount, float2 newVertex, ref int nid)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(pgPoints);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pgPointCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newVertex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Refinery.NativeMethodInfoPtr_InsertVertex_Private_Static_Void_byref_NativeArray_1_float2_byref_Int32_float2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x000885C4 File Offset: 0x000867C4
		[CallerCount(0)]
		public unsafe static int FindSegment(NativeArray<float2> pgPoints, int pgPointCount, NativeArray<int2> pgEdges, int pgEdgeCount, UEncroachingSegment es)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pgPoints));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pgPointCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pgEdges));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pgEdgeCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref es;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Refinery.NativeMethodInfoPtr_FindSegment_Private_Static_Int32_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_UEncroachingSegment_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x00088678 File Offset: 0x00086878
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747521, RefRangeEnd = 747522, XrefRangeStart = 747514, XrefRangeEnd = 747521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SplitSegments(ref NativeArray<float2> pgPoints, ref int pgPointCount, ref NativeArray<int2> pgEdges, ref int pgEdgeCount, UEncroachingSegment es)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(pgPoints);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pgPointCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(pgEdges);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pgEdgeCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref es;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Refinery.NativeMethodInfoPtr_SplitSegments_Private_Static_Void_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_UEncroachingSegment_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x00088718 File Offset: 0x00086918
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 747564, RefRangeEnd = 747566, XrefRangeStart = 747522, XrefRangeEnd = 747564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Condition(Allocator allocator, float factorArea, float targetArea, ref NativeArray<float2> pgPoints, ref int pgPointCount, ref NativeArray<int2> pgEdges, ref int pgEdgeCount, ref NativeArray<float2> vertices, ref int vertexCount, ref NativeArray<int> indices, ref int indexCount, ref float maxArea)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref factorArea;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetArea;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(pgPoints);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pgPointCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(pgEdges);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pgEdgeCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(vertices);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(indices);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxArea;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Refinery.NativeMethodInfoPtr_Condition_Internal_Static_Boolean_Allocator_Single_Single_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x00088860 File Offset: 0x00086A60
		// Note: this type is marked as 'beforefieldinit'.
		static Refinery()
		{
			Il2CppClassPointerStore<Refinery>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "Refinery");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Refinery>.NativeClassPtr);
			Refinery.NativeFieldInfoPtr_kMinAreaFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Refinery>.NativeClassPtr, "kMinAreaFactor");
			Refinery.NativeFieldInfoPtr_kMaxAreaFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Refinery>.NativeClassPtr, "kMaxAreaFactor");
			Refinery.NativeFieldInfoPtr_kMaxSteinerCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Refinery>.NativeClassPtr, "kMaxSteinerCount");
			Refinery.NativeMethodInfoPtr_RequiresRefining_Private_Static_Boolean_UTriangle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Refinery>.NativeClassPtr, 100665975);
			Refinery.NativeMethodInfoPtr_FetchEncroachedSegments_Private_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_UEncroachingSegment_byref_Int32_UCircle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Refinery>.NativeClassPtr, 100665976);
			Refinery.NativeMethodInfoPtr_InsertVertex_Private_Static_Void_byref_NativeArray_1_float2_byref_Int32_float2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Refinery>.NativeClassPtr, 100665977);
			Refinery.NativeMethodInfoPtr_FindSegment_Private_Static_Int32_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_UEncroachingSegment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Refinery>.NativeClassPtr, 100665978);
			Refinery.NativeMethodInfoPtr_SplitSegments_Private_Static_Void_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_UEncroachingSegment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Refinery>.NativeClassPtr, 100665979);
			Refinery.NativeMethodInfoPtr_Condition_Internal_Static_Boolean_Allocator_Single_Single_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Refinery>.NativeClassPtr, 100665980);
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x00088944 File Offset: 0x00086B44
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Refinery>.NativeClassPtr, ref this));
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06001F97 RID: 8087 RVA: 0x00088958 File Offset: 0x00086B58
		// (set) Token: 0x06001F98 RID: 8088 RVA: 0x00088976 File Offset: 0x00086B76
		public unsafe static float kMinAreaFactor
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Refinery.NativeFieldInfoPtr_kMinAreaFactor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Refinery.NativeFieldInfoPtr_kMinAreaFactor, (void*)(&value));
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06001F99 RID: 8089 RVA: 0x00088988 File Offset: 0x00086B88
		// (set) Token: 0x06001F9A RID: 8090 RVA: 0x000889A6 File Offset: 0x00086BA6
		public unsafe static float kMaxAreaFactor
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Refinery.NativeFieldInfoPtr_kMaxAreaFactor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Refinery.NativeFieldInfoPtr_kMaxAreaFactor, (void*)(&value));
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06001F9B RID: 8091 RVA: 0x000889B8 File Offset: 0x00086BB8
		// (set) Token: 0x06001F9C RID: 8092 RVA: 0x000889D6 File Offset: 0x00086BD6
		public unsafe static int kMaxSteinerCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Refinery.NativeFieldInfoPtr_kMaxSteinerCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Refinery.NativeFieldInfoPtr_kMaxSteinerCount, (void*)(&value));
			}
		}

		// Token: 0x040015FD RID: 5629
		private static readonly IntPtr NativeFieldInfoPtr_kMinAreaFactor;

		// Token: 0x040015FE RID: 5630
		private static readonly IntPtr NativeFieldInfoPtr_kMaxAreaFactor;

		// Token: 0x040015FF RID: 5631
		private static readonly IntPtr NativeFieldInfoPtr_kMaxSteinerCount;

		// Token: 0x04001600 RID: 5632
		private static readonly IntPtr NativeMethodInfoPtr_RequiresRefining_Private_Static_Boolean_UTriangle_Single_0;

		// Token: 0x04001601 RID: 5633
		private static readonly IntPtr NativeMethodInfoPtr_FetchEncroachedSegments_Private_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_UEncroachingSegment_byref_Int32_UCircle_0;

		// Token: 0x04001602 RID: 5634
		private static readonly IntPtr NativeMethodInfoPtr_InsertVertex_Private_Static_Void_byref_NativeArray_1_float2_byref_Int32_float2_byref_Int32_0;

		// Token: 0x04001603 RID: 5635
		private static readonly IntPtr NativeMethodInfoPtr_FindSegment_Private_Static_Int32_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_UEncroachingSegment_0;

		// Token: 0x04001604 RID: 5636
		private static readonly IntPtr NativeMethodInfoPtr_SplitSegments_Private_Static_Void_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_UEncroachingSegment_0;

		// Token: 0x04001605 RID: 5637
		private static readonly IntPtr NativeMethodInfoPtr_Condition_Internal_Static_Boolean_Allocator_Single_Single_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_Single_0;
	}
}
