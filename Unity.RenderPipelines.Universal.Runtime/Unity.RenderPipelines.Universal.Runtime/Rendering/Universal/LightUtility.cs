using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000039 RID: 57
	public static class LightUtility : Object
	{
		// Token: 0x06000346 RID: 838 RVA: 0x00011F7C File Offset: 0x0001017C
		[CallerCount(0)]
		public unsafe static bool CheckForChange(Light2D.LightType a, ref Light2D.LightType b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_LightType_byref_LightType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00011FE4 File Offset: 0x000101E4
		[CallerCount(0)]
		public unsafe static bool CheckForChange(int a, ref int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0001204C File Offset: 0x0001024C
		[CallerCount(0)]
		public unsafe static bool CheckForChange(float a, ref float b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000120B4 File Offset: 0x000102B4
		[CallerCount(0)]
		public unsafe static bool CheckForChange(bool a, ref bool b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_Boolean_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0001211C File Offset: 0x0001031C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723192, RefRangeEnd = 723193, XrefRangeStart = 723187, XrefRangeEnd = 723192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TestPivot(List<IntPoint> path, int activePoint, long lastPoint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activePoint;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_TestPivot_Private_Static_Boolean_List_1_IntPoint_Int32_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0001219C File Offset: 0x0001039C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723233, RefRangeEnd = 723234, XrefRangeStart = 723193, XrefRangeEnd = 723233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<IntPoint> DegeneratePivots(List<IntPoint> path, List<IntPoint> inPath, ref int interiorStart)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inPath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &interiorStart;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_DegeneratePivots_Private_Static_List_1_IntPoint_List_1_IntPoint_List_1_IntPoint_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IntPoint>>(intPtr3) : null;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00012228 File Offset: 0x00010428
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723268, RefRangeEnd = 723269, XrefRangeStart = 723234, XrefRangeEnd = 723268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<IntPoint> SortPivots(List<IntPoint> outPath, List<IntPoint> inPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_SortPivots_Private_Static_List_1_IntPoint_List_1_IntPoint_List_1_IntPoint_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IntPoint>>(intPtr3) : null;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x000122A0 File Offset: 0x000104A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 723304, RefRangeEnd = 723306, XrefRangeStart = 723269, XrefRangeEnd = 723304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<IntPoint> FixPivots(List<IntPoint> outPath, List<IntPoint> inPath, ref int interiorStart)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inPath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &interiorStart;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_FixPivots_Private_Static_List_1_IntPoint_List_1_IntPoint_List_1_IntPoint_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IntPoint>>(intPtr3) : null;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0001232C File Offset: 0x0001052C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723306, XrefRangeEnd = 723350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<Vector2> GetOutlinePath(Il2CppStructArray<Vector3> shapePath, float offsetDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shapePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_GetOutlinePath_Internal_Static_List_1_Vector2_Il2CppStructArray_1_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Vector2>>(intPtr3) : null;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000123A0 File Offset: 0x000105A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723350, XrefRangeEnd = 723376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TransferToMesh(NativeArray<LightUtility.LightMeshVertex> vertices, int vertexCount, NativeArray<ushort> indices, int indexCount, Light2D light)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(light);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_TransferToMesh_Private_Static_Void_NativeArray_1_LightMeshVertex_Int32_NativeArray_1_UInt16_Int32_Light2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00012440 File Offset: 0x00010640
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723497, RefRangeEnd = 723498, XrefRangeStart = 723376, XrefRangeEnd = 723497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds GenerateShapeMesh(Light2D light, Il2CppStructArray<Vector3> shapePath, float falloffDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shapePath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref falloffDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_GenerateShapeMesh_Public_Static_Bounds_Light2D_Il2CppStructArray_1_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x000124C4 File Offset: 0x000106C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723553, RefRangeEnd = 723554, XrefRangeStart = 723498, XrefRangeEnd = 723553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds GenerateParametricMesh(Light2D light, float radius, float falloffDistance, float angle, int sides)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref falloffDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref angle;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sides;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_GenerateParametricMesh_Public_Static_Bounds_Light2D_Single_Single_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00012568 File Offset: 0x00010768
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 723613, RefRangeEnd = 723615, XrefRangeStart = 723554, XrefRangeEnd = 723613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds GenerateSpriteMesh(Light2D light, Sprite sprite)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprite);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_GenerateSpriteMesh_Public_Static_Bounds_Light2D_Sprite_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x000125D8 File Offset: 0x000107D8
		[CallerCount(0)]
		public unsafe static int GetShapePathHash(Il2CppStructArray<Vector3> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightUtility.NativeMethodInfoPtr_GetShapePathHash_Public_Static_Int32_Il2CppStructArray_1_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00012630 File Offset: 0x00010830
		// Note: this type is marked as 'beforefieldinit'.
		static LightUtility()
		{
			Il2CppClassPointerStore<LightUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LightUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightUtility>.NativeClassPtr);
			LightUtility.NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_LightType_byref_LightType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663678);
			LightUtility.NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663679);
			LightUtility.NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663680);
			LightUtility.NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663681);
			LightUtility.NativeMethodInfoPtr_TestPivot_Private_Static_Boolean_List_1_IntPoint_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663682);
			LightUtility.NativeMethodInfoPtr_DegeneratePivots_Private_Static_List_1_IntPoint_List_1_IntPoint_List_1_IntPoint_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663683);
			LightUtility.NativeMethodInfoPtr_SortPivots_Private_Static_List_1_IntPoint_List_1_IntPoint_List_1_IntPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663684);
			LightUtility.NativeMethodInfoPtr_FixPivots_Private_Static_List_1_IntPoint_List_1_IntPoint_List_1_IntPoint_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663685);
			LightUtility.NativeMethodInfoPtr_GetOutlinePath_Internal_Static_List_1_Vector2_Il2CppStructArray_1_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663686);
			LightUtility.NativeMethodInfoPtr_TransferToMesh_Private_Static_Void_NativeArray_1_LightMeshVertex_Int32_NativeArray_1_UInt16_Int32_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663687);
			LightUtility.NativeMethodInfoPtr_GenerateShapeMesh_Public_Static_Bounds_Light2D_Il2CppStructArray_1_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663688);
			LightUtility.NativeMethodInfoPtr_GenerateParametricMesh_Public_Static_Bounds_Light2D_Single_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663689);
			LightUtility.NativeMethodInfoPtr_GenerateSpriteMesh_Public_Static_Bounds_Light2D_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663690);
			LightUtility.NativeMethodInfoPtr_GetShapePathHash_Public_Static_Int32_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, 100663691);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public LightUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_LightType_byref_LightType_0;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_Int32_byref_Int32_0;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_Single_byref_Single_0;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeMethodInfoPtr_CheckForChange_Public_Static_Boolean_Boolean_byref_Boolean_0;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeMethodInfoPtr_TestPivot_Private_Static_Boolean_List_1_IntPoint_Int32_Int64_0;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeMethodInfoPtr_DegeneratePivots_Private_Static_List_1_IntPoint_List_1_IntPoint_List_1_IntPoint_byref_Int32_0;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr_SortPivots_Private_Static_List_1_IntPoint_List_1_IntPoint_List_1_IntPoint_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_FixPivots_Private_Static_List_1_IntPoint_List_1_IntPoint_List_1_IntPoint_byref_Int32_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_GetOutlinePath_Internal_Static_List_1_Vector2_Il2CppStructArray_1_Vector3_Single_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_TransferToMesh_Private_Static_Void_NativeArray_1_LightMeshVertex_Int32_NativeArray_1_UInt16_Int32_Light2D_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_GenerateShapeMesh_Public_Static_Bounds_Light2D_Il2CppStructArray_1_Vector3_Single_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_GenerateParametricMesh_Public_Static_Bounds_Light2D_Single_Single_Single_Int32_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_GenerateSpriteMesh_Public_Static_Bounds_Light2D_Sprite_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_GetShapePathHash_Public_Static_Int32_Il2CppStructArray_1_Vector3_0;

		// Token: 0x0200003A RID: 58
		public enum PivotType
		{
			// Token: 0x040002C5 RID: 709
			PivotBase,
			// Token: 0x040002C6 RID: 710
			PivotCurve,
			// Token: 0x040002C7 RID: 711
			PivotIntersect,
			// Token: 0x040002C8 RID: 712
			PivotSkip,
			// Token: 0x040002C9 RID: 713
			PivotClip
		}

		// Token: 0x0200003B RID: 59
		[Serializable]
		[StructLayout(2)]
		public struct LightMeshVertex
		{
			// Token: 0x06000356 RID: 854 RVA: 0x00012778 File Offset: 0x00010978
			// Note: this type is marked as 'beforefieldinit'.
			static LightMeshVertex()
			{
				Il2CppClassPointerStore<LightUtility.LightMeshVertex>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightUtility>.NativeClassPtr, "LightMeshVertex");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightUtility.LightMeshVertex>.NativeClassPtr);
				LightUtility.LightMeshVertex.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightUtility.LightMeshVertex>.NativeClassPtr, "position");
				LightUtility.LightMeshVertex.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightUtility.LightMeshVertex>.NativeClassPtr, "color");
				LightUtility.LightMeshVertex.NativeFieldInfoPtr_uv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightUtility.LightMeshVertex>.NativeClassPtr, "uv");
				LightUtility.LightMeshVertex.NativeFieldInfoPtr_VertexLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightUtility.LightMeshVertex>.NativeClassPtr, "VertexLayout");
			}

			// Token: 0x06000357 RID: 855 RVA: 0x000127F3 File Offset: 0x000109F3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightUtility.LightMeshVertex>.NativeClassPtr, ref this));
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x06000358 RID: 856 RVA: 0x00012808 File Offset: 0x00010A08
			// (set) Token: 0x06000359 RID: 857 RVA: 0x00012833 File Offset: 0x00010A33
			public unsafe static Il2CppStructArray<VertexAttributeDescriptor> VertexLayout
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LightUtility.LightMeshVertex.NativeFieldInfoPtr_VertexLayout, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<VertexAttributeDescriptor>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightUtility.LightMeshVertex.NativeFieldInfoPtr_VertexLayout, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002CA RID: 714
			private static readonly IntPtr NativeFieldInfoPtr_position;

			// Token: 0x040002CB RID: 715
			private static readonly IntPtr NativeFieldInfoPtr_color;

			// Token: 0x040002CC RID: 716
			private static readonly IntPtr NativeFieldInfoPtr_uv;

			// Token: 0x040002CD RID: 717
			private static readonly IntPtr NativeFieldInfoPtr_VertexLayout;

			// Token: 0x040002CE RID: 718
			[FieldOffset(0)]
			public Vector3 position;

			// Token: 0x040002CF RID: 719
			[FieldOffset(12)]
			public Color color;

			// Token: 0x040002D0 RID: 720
			[FieldOffset(28)]
			public Vector2 uv;
		}
	}
}
