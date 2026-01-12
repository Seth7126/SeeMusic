using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001D5 RID: 469
	public sealed class Tessellator : ValueType
	{
		// Token: 0x06001FA9 RID: 8105 RVA: 0x00088F9C File Offset: 0x0008719C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 747680, RefRangeEnd = 747682, XrefRangeStart = 747671, XrefRangeEnd = 747680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float FindSplit(UHull hull, UEvent edge)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hull));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edge;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_FindSplit_Private_Static_Single_UHull_UEvent_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x0008900C File Offset: 0x0008720C
		[CallerCount(0)]
		public unsafe void SetAllocator(Allocator allocator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_SetAllocator_Private_Void_Allocator_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x00089068 File Offset: 0x00087268
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747721, RefRangeEnd = 747722, XrefRangeStart = 747682, XrefRangeEnd = 747721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddPoint(NativeArray<UHull> hulls, int hullCount, NativeArray<float2> points, float2 p, int idx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hulls));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hullCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_AddPoint_Private_Boolean_NativeArray_1_UHull_Int32_NativeArray_1_float2_float2_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x00089130 File Offset: 0x00087330
		[CallerCount(0)]
		public unsafe static void InsertHull(NativeArray<UHull> Hulls, int Pos, ref int Count, UHull Value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(Hulls));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Pos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &Count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(Value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_InsertHull_Private_Static_Void_NativeArray_1_UHull_Int32_byref_Int32_UHull_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x000891C4 File Offset: 0x000873C4
		[CallerCount(0)]
		public unsafe static void EraseHull(NativeArray<UHull> Hulls, int Pos, ref int Count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(Hulls));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Pos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &Count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_EraseHull_Private_Static_Void_NativeArray_1_UHull_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x0008923C File Offset: 0x0008743C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747746, RefRangeEnd = 747747, XrefRangeStart = 747722, XrefRangeEnd = 747746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SplitHulls(NativeArray<UHull> hulls, ref int hullCount, NativeArray<float2> points, UEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hulls));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hullCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref evt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_SplitHulls_Private_Boolean_NativeArray_1_UHull_byref_Int32_NativeArray_1_float2_UEvent_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x000892F4 File Offset: 0x000874F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747760, RefRangeEnd = 747761, XrefRangeStart = 747747, XrefRangeEnd = 747760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MergeHulls(NativeArray<UHull> hulls, ref int hullCount, NativeArray<float2> points, UEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hulls));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hullCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref evt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_MergeHulls_Private_Boolean_NativeArray_1_UHull_byref_Int32_NativeArray_1_float2_UEvent_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x000893AC File Offset: 0x000875AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747761, XrefRangeEnd = 747763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertUniqueEdge(NativeArray<int2> edges, int2 e, ref int edgeCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref e;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &edgeCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_InsertUniqueEdge_Private_Static_Void_NativeArray_1_int2_int2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x00089424 File Offset: 0x00087624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747804, RefRangeEnd = 747805, XrefRangeStart = 747763, XrefRangeEnd = 747804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareDelaunay(NativeArray<int2> edges, int edgeCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edgeCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_PrepareDelaunay_Private_Void_NativeArray_1_int2_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x0008949C File Offset: 0x0008769C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 747808, RefRangeEnd = 747812, XrefRangeStart = 747805, XrefRangeEnd = 747808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int OppositeOf(int a, int b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_OppositeOf_Private_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x00089518 File Offset: 0x00087718
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 747818, RefRangeEnd = 747821, XrefRangeStart = 747812, XrefRangeEnd = 747818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindConstraint(int a, int b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_FindConstraint_Private_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x00089594 File Offset: 0x00087794
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 747834, RefRangeEnd = 747836, XrefRangeStart = 747821, XrefRangeEnd = 747834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddTriangle(int i, int j, int k)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref j;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_AddTriangle_Private_Void_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x00089614 File Offset: 0x00087814
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 747851, RefRangeEnd = 747860, XrefRangeStart = 747836, XrefRangeEnd = 747851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemovePair(int r, int j, int k)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref j;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_RemovePair_Private_Void_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x00089694 File Offset: 0x00087894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747860, XrefRangeEnd = 747863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveTriangle(int i, int j, int k)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref j;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_RemoveTriangle_Private_Void_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x00089714 File Offset: 0x00087914
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747873, RefRangeEnd = 747874, XrefRangeStart = 747863, XrefRangeEnd = 747873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EdgeFlip(int i, int j)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref j;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_EdgeFlip_Private_Void_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x00089780 File Offset: 0x00087980
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 747881, RefRangeEnd = 747885, XrefRangeStart = 747874, XrefRangeEnd = 747881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Flip(NativeArray<float2> points, ref NativeArray<int> stack, ref int stackCount, int a, int b, int x)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(stack);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_Flip_Private_Boolean_NativeArray_1_float2_byref_NativeArray_1_Int32_byref_Int32_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x00089858 File Offset: 0x00087A58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747893, RefRangeEnd = 747894, XrefRangeStart = 747885, XrefRangeEnd = 747893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeArray<int3> GetCells(ref int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_GetCells_Private_NativeArray_1_int3_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<int3>(intPtr);
			}
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x000898BC File Offset: 0x00087ABC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747932, RefRangeEnd = 747933, XrefRangeStart = 747894, XrefRangeEnd = 747932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ApplyDelaunay(NativeArray<float2> points, NativeArray<int2> edges)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_ApplyDelaunay_Internal_Boolean_NativeArray_1_float2_NativeArray_1_int2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x0008994C File Offset: 0x00087B4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 747941, RefRangeEnd = 747942, XrefRangeStart = 747933, XrefRangeEnd = 747941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindNeighbor(NativeArray<int3> cells, int count, int a, int b, int c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cells));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_FindNeighbor_Private_Int32_NativeArray_1_int3_Int32_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x00089A0C File Offset: 0x00087C0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 747976, RefRangeEnd = 747979, XrefRangeStart = 747942, XrefRangeEnd = 747976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeArray<int3> Constrain(ref int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_Constrain_Private_NativeArray_1_int3_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<int3>(intPtr);
			}
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x00089A70 File Offset: 0x00087C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747979, XrefRangeEnd = 747986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeArray<int3> RemoveExterior(ref int cellCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cellCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_RemoveExterior_Internal_NativeArray_1_int3_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<int3>(intPtr);
			}
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x00089AD4 File Offset: 0x00087CD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747986, XrefRangeEnd = 747993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeArray<int3> RemoveInterior(int cellCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cellCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_RemoveInterior_Internal_NativeArray_1_int3_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<int3>(intPtr);
			}
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x00089B38 File Offset: 0x00087D38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748040, RefRangeEnd = 748041, XrefRangeStart = 747993, XrefRangeEnd = 748040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Triangulate(NativeArray<float2> points, int pointCount, NativeArray<int2> edges, int edgeCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref edgeCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_Triangulate_Internal_Boolean_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x00089BEC File Offset: 0x00087DEC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 748056, RefRangeEnd = 748061, XrefRangeStart = 748041, XrefRangeEnd = 748056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Tessellate(Allocator allocator, NativeArray<float2> pgPoints, int pgPointCount, NativeArray<int2> pgEdges, int pgEdgeCount, ref NativeArray<float2> outputVertices, ref int vertexCount, ref NativeArray<int> outputIndices, ref int indexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pgPoints));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pgPointCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pgEdges));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pgEdgeCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outputVertices);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outputIndices);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_Tessellate_Internal_Static_Boolean_Allocator_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x00089CFC File Offset: 0x00087EFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748087, RefRangeEnd = 748088, XrefRangeStart = 748061, XrefRangeEnd = 748087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x00089D44 File Offset: 0x00087F44
		// Note: this type is marked as 'beforefieldinit'.
		static Tessellator()
		{
			Il2CppClassPointerStore<Tessellator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "Tessellator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tessellator>.NativeClassPtr);
			Tessellator.NativeFieldInfoPtr_m_Edges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_Edges");
			Tessellator.NativeFieldInfoPtr_m_Stars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_Stars");
			Tessellator.NativeFieldInfoPtr_m_Cells = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_Cells");
			Tessellator.NativeFieldInfoPtr_m_CellCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_CellCount");
			Tessellator.NativeFieldInfoPtr_m_ILArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_ILArray");
			Tessellator.NativeFieldInfoPtr_m_IUArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_IUArray");
			Tessellator.NativeFieldInfoPtr_m_SPArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_SPArray");
			Tessellator.NativeFieldInfoPtr_m_NumEdges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_NumEdges");
			Tessellator.NativeFieldInfoPtr_m_NumHulls = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_NumHulls");
			Tessellator.NativeFieldInfoPtr_m_NumPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_NumPoints");
			Tessellator.NativeFieldInfoPtr_m_StarCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_StarCount");
			Tessellator.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_Flags");
			Tessellator.NativeFieldInfoPtr_m_Neighbors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_Neighbors");
			Tessellator.NativeFieldInfoPtr_m_Constraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_Constraints");
			Tessellator.NativeFieldInfoPtr_m_Allocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "m_Allocator");
			Tessellator.NativeMethodInfoPtr_FindSplit_Private_Static_Single_UHull_UEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665989);
			Tessellator.NativeMethodInfoPtr_SetAllocator_Private_Void_Allocator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665990);
			Tessellator.NativeMethodInfoPtr_AddPoint_Private_Boolean_NativeArray_1_UHull_Int32_NativeArray_1_float2_float2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665991);
			Tessellator.NativeMethodInfoPtr_InsertHull_Private_Static_Void_NativeArray_1_UHull_Int32_byref_Int32_UHull_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665992);
			Tessellator.NativeMethodInfoPtr_EraseHull_Private_Static_Void_NativeArray_1_UHull_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665993);
			Tessellator.NativeMethodInfoPtr_SplitHulls_Private_Boolean_NativeArray_1_UHull_byref_Int32_NativeArray_1_float2_UEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665994);
			Tessellator.NativeMethodInfoPtr_MergeHulls_Private_Boolean_NativeArray_1_UHull_byref_Int32_NativeArray_1_float2_UEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665995);
			Tessellator.NativeMethodInfoPtr_InsertUniqueEdge_Private_Static_Void_NativeArray_1_int2_int2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665996);
			Tessellator.NativeMethodInfoPtr_PrepareDelaunay_Private_Void_NativeArray_1_int2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665997);
			Tessellator.NativeMethodInfoPtr_OppositeOf_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665998);
			Tessellator.NativeMethodInfoPtr_FindConstraint_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100665999);
			Tessellator.NativeMethodInfoPtr_AddTriangle_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666000);
			Tessellator.NativeMethodInfoPtr_RemovePair_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666001);
			Tessellator.NativeMethodInfoPtr_RemoveTriangle_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666002);
			Tessellator.NativeMethodInfoPtr_EdgeFlip_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666003);
			Tessellator.NativeMethodInfoPtr_Flip_Private_Boolean_NativeArray_1_float2_byref_NativeArray_1_Int32_byref_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666004);
			Tessellator.NativeMethodInfoPtr_GetCells_Private_NativeArray_1_int3_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666005);
			Tessellator.NativeMethodInfoPtr_ApplyDelaunay_Internal_Boolean_NativeArray_1_float2_NativeArray_1_int2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666006);
			Tessellator.NativeMethodInfoPtr_FindNeighbor_Private_Int32_NativeArray_1_int3_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666007);
			Tessellator.NativeMethodInfoPtr_Constrain_Private_NativeArray_1_int3_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666008);
			Tessellator.NativeMethodInfoPtr_RemoveExterior_Internal_NativeArray_1_int3_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666009);
			Tessellator.NativeMethodInfoPtr_RemoveInterior_Internal_NativeArray_1_int3_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666010);
			Tessellator.NativeMethodInfoPtr_Triangulate_Internal_Boolean_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666011);
			Tessellator.NativeMethodInfoPtr_Tessellate_Internal_Static_Boolean_Allocator_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666012);
			Tessellator.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, 100666013);
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x0001105C File Offset: 0x0000F25C
		public Tessellator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x0008A094 File Offset: 0x00088294
		public Tessellator()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Tessellator>.NativeClassPtr))
		{
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x0008A0A8 File Offset: 0x000882A8
		// (set) Token: 0x06001FC6 RID: 8134 RVA: 0x0008A0DA File Offset: 0x000882DA
		public NativeArray<int2> m_Edges
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Edges);
				return new NativeArray<int2>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int2>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Edges), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int2>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x0008A110 File Offset: 0x00088310
		// (set) Token: 0x06001FC8 RID: 8136 RVA: 0x0008A142 File Offset: 0x00088342
		public NativeArray<UStar> m_Stars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Stars);
				return new NativeArray<UStar>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<UStar>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Stars), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<UStar>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x0008A178 File Offset: 0x00088378
		// (set) Token: 0x06001FCA RID: 8138 RVA: 0x0008A1AA File Offset: 0x000883AA
		public NativeArray<int3> m_Cells
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Cells);
				return new NativeArray<int3>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int3>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Cells), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int3>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x0008A1E0 File Offset: 0x000883E0
		// (set) Token: 0x06001FCC RID: 8140 RVA: 0x0008A208 File Offset: 0x00088408
		public unsafe int m_CellCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_CellCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_CellCount)) = value;
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06001FCD RID: 8141 RVA: 0x0008A22C File Offset: 0x0008842C
		// (set) Token: 0x06001FCE RID: 8142 RVA: 0x0008A25E File Offset: 0x0008845E
		public NativeArray<int> m_ILArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_ILArray);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_ILArray), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06001FCF RID: 8143 RVA: 0x0008A294 File Offset: 0x00088494
		// (set) Token: 0x06001FD0 RID: 8144 RVA: 0x0008A2C6 File Offset: 0x000884C6
		public NativeArray<int> m_IUArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_IUArray);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_IUArray), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x0008A2FC File Offset: 0x000884FC
		// (set) Token: 0x06001FD2 RID: 8146 RVA: 0x0008A32E File Offset: 0x0008852E
		public NativeArray<int> m_SPArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_SPArray);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_SPArray), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x0008A364 File Offset: 0x00088564
		// (set) Token: 0x06001FD4 RID: 8148 RVA: 0x0008A38C File Offset: 0x0008858C
		public unsafe int m_NumEdges
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_NumEdges);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_NumEdges)) = value;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x0008A3B0 File Offset: 0x000885B0
		// (set) Token: 0x06001FD6 RID: 8150 RVA: 0x0008A3D8 File Offset: 0x000885D8
		public unsafe int m_NumHulls
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_NumHulls);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_NumHulls)) = value;
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x0008A3FC File Offset: 0x000885FC
		// (set) Token: 0x06001FD8 RID: 8152 RVA: 0x0008A424 File Offset: 0x00088624
		public unsafe int m_NumPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_NumPoints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_NumPoints)) = value;
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x0008A448 File Offset: 0x00088648
		// (set) Token: 0x06001FDA RID: 8154 RVA: 0x0008A470 File Offset: 0x00088670
		public unsafe int m_StarCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_StarCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_StarCount)) = value;
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06001FDB RID: 8155 RVA: 0x0008A494 File Offset: 0x00088694
		// (set) Token: 0x06001FDC RID: 8156 RVA: 0x0008A4C6 File Offset: 0x000886C6
		public NativeArray<int> m_Flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Flags);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Flags), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06001FDD RID: 8157 RVA: 0x0008A4FC File Offset: 0x000886FC
		// (set) Token: 0x06001FDE RID: 8158 RVA: 0x0008A52E File Offset: 0x0008872E
		public NativeArray<int> m_Neighbors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Neighbors);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Neighbors), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06001FDF RID: 8159 RVA: 0x0008A564 File Offset: 0x00088764
		// (set) Token: 0x06001FE0 RID: 8160 RVA: 0x0008A596 File Offset: 0x00088796
		public NativeArray<int> m_Constraints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Constraints);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Constraints), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x0008A5CC File Offset: 0x000887CC
		// (set) Token: 0x06001FE2 RID: 8162 RVA: 0x0008A5F4 File Offset: 0x000887F4
		public unsafe Allocator m_Allocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Allocator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tessellator.NativeFieldInfoPtr_m_Allocator)) = value;
			}
		}

		// Token: 0x0400160E RID: 5646
		private static readonly IntPtr NativeFieldInfoPtr_m_Edges;

		// Token: 0x0400160F RID: 5647
		private static readonly IntPtr NativeFieldInfoPtr_m_Stars;

		// Token: 0x04001610 RID: 5648
		private static readonly IntPtr NativeFieldInfoPtr_m_Cells;

		// Token: 0x04001611 RID: 5649
		private static readonly IntPtr NativeFieldInfoPtr_m_CellCount;

		// Token: 0x04001612 RID: 5650
		private static readonly IntPtr NativeFieldInfoPtr_m_ILArray;

		// Token: 0x04001613 RID: 5651
		private static readonly IntPtr NativeFieldInfoPtr_m_IUArray;

		// Token: 0x04001614 RID: 5652
		private static readonly IntPtr NativeFieldInfoPtr_m_SPArray;

		// Token: 0x04001615 RID: 5653
		private static readonly IntPtr NativeFieldInfoPtr_m_NumEdges;

		// Token: 0x04001616 RID: 5654
		private static readonly IntPtr NativeFieldInfoPtr_m_NumHulls;

		// Token: 0x04001617 RID: 5655
		private static readonly IntPtr NativeFieldInfoPtr_m_NumPoints;

		// Token: 0x04001618 RID: 5656
		private static readonly IntPtr NativeFieldInfoPtr_m_StarCount;

		// Token: 0x04001619 RID: 5657
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x0400161A RID: 5658
		private static readonly IntPtr NativeFieldInfoPtr_m_Neighbors;

		// Token: 0x0400161B RID: 5659
		private static readonly IntPtr NativeFieldInfoPtr_m_Constraints;

		// Token: 0x0400161C RID: 5660
		private static readonly IntPtr NativeFieldInfoPtr_m_Allocator;

		// Token: 0x0400161D RID: 5661
		private static readonly IntPtr NativeMethodInfoPtr_FindSplit_Private_Static_Single_UHull_UEvent_0;

		// Token: 0x0400161E RID: 5662
		private static readonly IntPtr NativeMethodInfoPtr_SetAllocator_Private_Void_Allocator_0;

		// Token: 0x0400161F RID: 5663
		private static readonly IntPtr NativeMethodInfoPtr_AddPoint_Private_Boolean_NativeArray_1_UHull_Int32_NativeArray_1_float2_float2_Int32_0;

		// Token: 0x04001620 RID: 5664
		private static readonly IntPtr NativeMethodInfoPtr_InsertHull_Private_Static_Void_NativeArray_1_UHull_Int32_byref_Int32_UHull_0;

		// Token: 0x04001621 RID: 5665
		private static readonly IntPtr NativeMethodInfoPtr_EraseHull_Private_Static_Void_NativeArray_1_UHull_Int32_byref_Int32_0;

		// Token: 0x04001622 RID: 5666
		private static readonly IntPtr NativeMethodInfoPtr_SplitHulls_Private_Boolean_NativeArray_1_UHull_byref_Int32_NativeArray_1_float2_UEvent_0;

		// Token: 0x04001623 RID: 5667
		private static readonly IntPtr NativeMethodInfoPtr_MergeHulls_Private_Boolean_NativeArray_1_UHull_byref_Int32_NativeArray_1_float2_UEvent_0;

		// Token: 0x04001624 RID: 5668
		private static readonly IntPtr NativeMethodInfoPtr_InsertUniqueEdge_Private_Static_Void_NativeArray_1_int2_int2_byref_Int32_0;

		// Token: 0x04001625 RID: 5669
		private static readonly IntPtr NativeMethodInfoPtr_PrepareDelaunay_Private_Void_NativeArray_1_int2_Int32_0;

		// Token: 0x04001626 RID: 5670
		private static readonly IntPtr NativeMethodInfoPtr_OppositeOf_Private_Int32_Int32_Int32_0;

		// Token: 0x04001627 RID: 5671
		private static readonly IntPtr NativeMethodInfoPtr_FindConstraint_Private_Int32_Int32_Int32_0;

		// Token: 0x04001628 RID: 5672
		private static readonly IntPtr NativeMethodInfoPtr_AddTriangle_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x04001629 RID: 5673
		private static readonly IntPtr NativeMethodInfoPtr_RemovePair_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x0400162A RID: 5674
		private static readonly IntPtr NativeMethodInfoPtr_RemoveTriangle_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x0400162B RID: 5675
		private static readonly IntPtr NativeMethodInfoPtr_EdgeFlip_Private_Void_Int32_Int32_0;

		// Token: 0x0400162C RID: 5676
		private static readonly IntPtr NativeMethodInfoPtr_Flip_Private_Boolean_NativeArray_1_float2_byref_NativeArray_1_Int32_byref_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400162D RID: 5677
		private static readonly IntPtr NativeMethodInfoPtr_GetCells_Private_NativeArray_1_int3_byref_Int32_0;

		// Token: 0x0400162E RID: 5678
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDelaunay_Internal_Boolean_NativeArray_1_float2_NativeArray_1_int2_0;

		// Token: 0x0400162F RID: 5679
		private static readonly IntPtr NativeMethodInfoPtr_FindNeighbor_Private_Int32_NativeArray_1_int3_Int32_Int32_Int32_Int32_0;

		// Token: 0x04001630 RID: 5680
		private static readonly IntPtr NativeMethodInfoPtr_Constrain_Private_NativeArray_1_int3_byref_Int32_0;

		// Token: 0x04001631 RID: 5681
		private static readonly IntPtr NativeMethodInfoPtr_RemoveExterior_Internal_NativeArray_1_int3_byref_Int32_0;

		// Token: 0x04001632 RID: 5682
		private static readonly IntPtr NativeMethodInfoPtr_RemoveInterior_Internal_NativeArray_1_int3_Int32_0;

		// Token: 0x04001633 RID: 5683
		private static readonly IntPtr NativeMethodInfoPtr_Triangulate_Internal_Boolean_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_0;

		// Token: 0x04001634 RID: 5684
		private static readonly IntPtr NativeMethodInfoPtr_Tessellate_Internal_Static_Boolean_Allocator_NativeArray_1_float2_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_0;

		// Token: 0x04001635 RID: 5685
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;

		// Token: 0x020001D6 RID: 470
		[StructLayout(2)]
		public struct TestHullPointL
		{
			// Token: 0x06001FE3 RID: 8163 RVA: 0x0008A618 File Offset: 0x00088818
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747658, XrefRangeEnd = 747661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Test(UHull h, float2 p, ref float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(h));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.TestHullPointL.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_float2_byref_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001FE4 RID: 8164 RVA: 0x0008A69C File Offset: 0x0008889C
			// Note: this type is marked as 'beforefieldinit'.
			static TestHullPointL()
			{
				Il2CppClassPointerStore<Tessellator.TestHullPointL>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "TestHullPointL");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tessellator.TestHullPointL>.NativeClassPtr);
				Tessellator.TestHullPointL.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_float2_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator.TestHullPointL>.NativeClassPtr, 100666014);
			}

			// Token: 0x06001FE5 RID: 8165 RVA: 0x0008A6D0 File Offset: 0x000888D0
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Tessellator.TestHullPointL>.NativeClassPtr, ref this));
			}

			// Token: 0x04001636 RID: 5686
			private static readonly IntPtr NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_float2_byref_Single_0;
		}

		// Token: 0x020001D7 RID: 471
		[StructLayout(2)]
		public struct TestHullPointU
		{
			// Token: 0x06001FE6 RID: 8166 RVA: 0x0008A6E4 File Offset: 0x000888E4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 747664, RefRangeEnd = 747665, XrefRangeStart = 747661, XrefRangeEnd = 747664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Test(UHull h, float2 p, ref float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(h));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.TestHullPointU.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_float2_byref_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001FE7 RID: 8167 RVA: 0x0008A768 File Offset: 0x00088968
			// Note: this type is marked as 'beforefieldinit'.
			static TestHullPointU()
			{
				Il2CppClassPointerStore<Tessellator.TestHullPointU>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "TestHullPointU");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tessellator.TestHullPointU>.NativeClassPtr);
				Tessellator.TestHullPointU.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_float2_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator.TestHullPointU>.NativeClassPtr, 100666015);
			}

			// Token: 0x06001FE8 RID: 8168 RVA: 0x0008A79C File Offset: 0x0008899C
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Tessellator.TestHullPointU>.NativeClassPtr, ref this));
			}

			// Token: 0x04001637 RID: 5687
			private static readonly IntPtr NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_float2_byref_Single_0;
		}

		// Token: 0x020001D8 RID: 472
		[StructLayout(2)]
		public struct TestHullEventLe
		{
			// Token: 0x06001FE9 RID: 8169 RVA: 0x0008A7B0 File Offset: 0x000889B0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 747666, RefRangeEnd = 747667, XrefRangeStart = 747665, XrefRangeEnd = 747666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Test(UHull h, UEvent p, ref float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(h));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.TestHullEventLe.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_UEvent_byref_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001FEA RID: 8170 RVA: 0x0008A834 File Offset: 0x00088A34
			// Note: this type is marked as 'beforefieldinit'.
			static TestHullEventLe()
			{
				Il2CppClassPointerStore<Tessellator.TestHullEventLe>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "TestHullEventLe");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tessellator.TestHullEventLe>.NativeClassPtr);
				Tessellator.TestHullEventLe.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_UEvent_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator.TestHullEventLe>.NativeClassPtr, 100666016);
			}

			// Token: 0x06001FEB RID: 8171 RVA: 0x0008A868 File Offset: 0x00088A68
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Tessellator.TestHullEventLe>.NativeClassPtr, ref this));
			}

			// Token: 0x04001638 RID: 5688
			private static readonly IntPtr NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_UEvent_byref_Single_0;
		}

		// Token: 0x020001D9 RID: 473
		[StructLayout(2)]
		public struct TestHullEventE
		{
			// Token: 0x06001FEC RID: 8172 RVA: 0x0008A87C File Offset: 0x00088A7C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 747668, RefRangeEnd = 747669, XrefRangeStart = 747667, XrefRangeEnd = 747668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Test(UHull h, UEvent p, ref float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(h));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.TestHullEventE.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_UEvent_byref_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001FED RID: 8173 RVA: 0x0008A900 File Offset: 0x00088B00
			// Note: this type is marked as 'beforefieldinit'.
			static TestHullEventE()
			{
				Il2CppClassPointerStore<Tessellator.TestHullEventE>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "TestHullEventE");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tessellator.TestHullEventE>.NativeClassPtr);
				Tessellator.TestHullEventE.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_UEvent_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator.TestHullEventE>.NativeClassPtr, 100666017);
			}

			// Token: 0x06001FEE RID: 8174 RVA: 0x0008A934 File Offset: 0x00088B34
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Tessellator.TestHullEventE>.NativeClassPtr, ref this));
			}

			// Token: 0x04001639 RID: 5689
			private static readonly IntPtr NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_UHull_UEvent_byref_Single_0;
		}

		// Token: 0x020001DA RID: 474
		[StructLayout(2)]
		public struct TestEdgePointE
		{
			// Token: 0x06001FEF RID: 8175 RVA: 0x0008A948 File Offset: 0x00088B48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747669, XrefRangeEnd = 747670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Test(int2 h, int2 p, ref float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref h;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.TestEdgePointE.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_int2_int2_byref_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001FF0 RID: 8176 RVA: 0x0008A9C2 File Offset: 0x00088BC2
			// Note: this type is marked as 'beforefieldinit'.
			static TestEdgePointE()
			{
				Il2CppClassPointerStore<Tessellator.TestEdgePointE>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "TestEdgePointE");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tessellator.TestEdgePointE>.NativeClassPtr);
				Tessellator.TestEdgePointE.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_int2_int2_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator.TestEdgePointE>.NativeClassPtr, 100666018);
			}

			// Token: 0x06001FF1 RID: 8177 RVA: 0x0008A9F6 File Offset: 0x00088BF6
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Tessellator.TestEdgePointE>.NativeClassPtr, ref this));
			}

			// Token: 0x0400163A RID: 5690
			private static readonly IntPtr NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_int2_int2_byref_Single_0;
		}

		// Token: 0x020001DB RID: 475
		[StructLayout(2)]
		public struct TestCellE
		{
			// Token: 0x06001FF2 RID: 8178 RVA: 0x0008AA08 File Offset: 0x00088C08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 747670, XrefRangeEnd = 747671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Test(int3 h, int3 p, ref float t)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref h;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tessellator.TestCellE.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_int3_int3_byref_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001FF3 RID: 8179 RVA: 0x0008AA82 File Offset: 0x00088C82
			// Note: this type is marked as 'beforefieldinit'.
			static TestCellE()
			{
				Il2CppClassPointerStore<Tessellator.TestCellE>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Tessellator>.NativeClassPtr, "TestCellE");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tessellator.TestCellE>.NativeClassPtr);
				Tessellator.TestCellE.NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_int3_int3_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tessellator.TestCellE>.NativeClassPtr, 100666019);
			}

			// Token: 0x06001FF4 RID: 8180 RVA: 0x0008AAB6 File Offset: 0x00088CB6
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Tessellator.TestCellE>.NativeClassPtr, ref this));
			}

			// Token: 0x0400163B RID: 5691
			private static readonly IntPtr NativeMethodInfoPtr_Test_Public_Virtual_Final_New_Boolean_int3_int3_byref_Single_0;
		}
	}
}
