using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001EF RID: 495
	[StructLayout(2)]
	public struct ModuleHandle
	{
		// Token: 0x06002047 RID: 8263 RVA: 0x0008BDB4 File Offset: 0x00089FB4
		[CallerCount(0)]
		public unsafe static void Copy<T>(NativeArray<T> src, int srcIndex, NativeArray<T> dst, int dstIndex, int length) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(src));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(dst));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.MethodInfoStoreGeneric_Copy_Internal_Static_Void_NativeArray_1_T_Int32_NativeArray_1_T_Int32_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x0008BE5C File Offset: 0x0008A05C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 748115, RefRangeEnd = 748119, XrefRangeStart = 748112, XrefRangeEnd = 748115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy<T>(NativeArray<T> src, NativeArray<T> dst, int length) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(src));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(dst));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.MethodInfoStoreGeneric_Copy_Internal_Static_Void_NativeArray_1_T_NativeArray_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x0008BEDC File Offset: 0x0008A0DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 748120, RefRangeEnd = 748122, XrefRangeStart = 748119, XrefRangeEnd = 748120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertionSort<T, U>(void* array, int lo, int hi, U comp) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hi;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(U).IsValueType)
			{
				U u = comp;
				intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref comp;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.MethodInfoStoreGeneric_InsertionSort_Internal_Static_Void_ptr_Void_Int32_Int32_U_0<T, U>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x0008BFA4 File Offset: 0x0008A1A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748124, RefRangeEnd = 748125, XrefRangeStart = 748122, XrefRangeEnd = 748124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLower<T, U, X>(NativeArray<T> values, int count, U check, X condition) where T : new() where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(values));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(U).IsValueType)
			{
				U u = check;
				intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref check;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(X).IsValueType)
			{
				X x = condition;
				intPtr2 = ((x is string) ? IL2CPP.ManagedStringToIl2Cpp(x as string) : IL2CPP.Il2CppObjectBaseToPtr(x as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref condition;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.MethodInfoStoreGeneric_GetLower_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0<T, U, X>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x0008C0C0 File Offset: 0x0008A2C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748127, RefRangeEnd = 748128, XrefRangeStart = 748125, XrefRangeEnd = 748127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetUpper<T, U, X>(NativeArray<T> values, int count, U check, X condition) where T : new() where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(values));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(U).IsValueType)
			{
				U u = check;
				intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref check;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(X).IsValueType)
			{
				X x = condition;
				intPtr2 = ((x is string) ? IL2CPP.ManagedStringToIl2Cpp(x as string) : IL2CPP.Il2CppObjectBaseToPtr(x as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref condition;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.MethodInfoStoreGeneric_GetUpper_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0<T, U, X>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x0008C1DC File Offset: 0x0008A3DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748130, RefRangeEnd = 748131, XrefRangeStart = 748128, XrefRangeEnd = 748130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetEqual<T, U, X>(NativeArray<T> values, int count, U check, X condition) where T : new() where U : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(values));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(U).IsValueType)
			{
				U u = check;
				intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref check;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(X).IsValueType)
			{
				X x = condition;
				intPtr2 = ((x is string) ? IL2CPP.ManagedStringToIl2Cpp(x as string) : IL2CPP.Il2CppObjectBaseToPtr(x as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref condition;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.MethodInfoStoreGeneric_GetEqual_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0<T, U, X>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x0008C2F8 File Offset: 0x0008A4F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 748131, RefRangeEnd = 748136, XrefRangeStart = 748131, XrefRangeEnd = 748131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float OrientFast(float2 a, float2 b, float2 c)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_OrientFast_Internal_Static_Single_float2_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x0008C374 File Offset: 0x0008A574
		[CallerCount(0)]
		public unsafe static double OrientFastDouble(double2 a, double2 b, double2 c)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_OrientFastDouble_Internal_Static_Double_double2_double2_double2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x0008C3F0 File Offset: 0x0008A5F0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 748137, RefRangeEnd = 748140, XrefRangeStart = 748136, XrefRangeEnd = 748137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UCircle CircumCircle(UTriangle tri)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tri;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_CircumCircle_Internal_Static_UCircle_UTriangle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x0008C444 File Offset: 0x0008A644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748140, XrefRangeEnd = 748141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInsideCircle(UCircle c, float2 v)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_IsInsideCircle_Internal_Static_Boolean_UCircle_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x0008C4AC File Offset: 0x0008A6AC
		[CallerCount(0)]
		public unsafe static float TriangleArea(float2 va, float2 vb, float2 vc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref va;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vb;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_TriangleArea_Internal_Static_Single_float2_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x0008C528 File Offset: 0x0008A728
		[CallerCount(0)]
		public unsafe static float Sign(float2 p1, float2 p2, float2 p3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_Sign_Internal_Static_Single_float2_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x0008C5A4 File Offset: 0x0008A7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748141, XrefRangeEnd = 748146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInsideTriangle(float2 pt, float2 v1, float2 v2, float2 v3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_IsInsideTriangle_Internal_Static_Boolean_float2_float2_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x0008C630 File Offset: 0x0008A830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748146, XrefRangeEnd = 748149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInsideTriangleApproximate(float2 pt, float2 v1, float2 v2, float2 v3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_IsInsideTriangleApproximate_Internal_Static_Boolean_float2_float2_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x0008C6BC File Offset: 0x0008A8BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 748151, RefRangeEnd = 748154, XrefRangeStart = 748149, XrefRangeEnd = 748151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInsideCircle(float2 a, float2 b, float2 c, float2 p)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_IsInsideCircle_Internal_Static_Boolean_float2_float2_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x0008C748 File Offset: 0x0008A948
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 748164, RefRangeEnd = 748166, XrefRangeStart = 748154, XrefRangeEnd = 748164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildTriangles(NativeArray<float2> vertices, int vertexCount, NativeArray<int> indices, int indexCount, ref NativeArray<UTriangle> triangles, ref int triangleCount, ref float maxArea, ref float avgArea, ref float minArea)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(vertices));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(indices));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(triangles);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &triangleCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxArea;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &avgArea;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minArea;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_BuildTriangles_Internal_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_UTriangle_byref_Int32_byref_Single_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x0008C844 File Offset: 0x0008AA44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748197, RefRangeEnd = 748198, XrefRangeStart = 748166, XrefRangeEnd = 748197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildTriangles(NativeArray<float2> vertices, int vertexCount, NativeArray<int> indices, int indexCount, ref NativeArray<UTriangle> triangles, ref int triangleCount, ref float maxArea, ref float avgArea, ref float minArea, ref float maxEdge, ref float avgEdge, ref float minEdge)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(vertices));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(indices));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(triangles);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &triangleCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxArea;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &avgArea;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minArea;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxEdge;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &avgEdge;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minEdge;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_BuildTriangles_Internal_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_UTriangle_byref_Int32_byref_Single_byref_Single_byref_Single_byref_Single_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x0008C980 File Offset: 0x0008AB80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748209, RefRangeEnd = 748210, XrefRangeStart = 748198, XrefRangeEnd = 748209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildTrianglesAndEdges(NativeArray<float2> vertices, int vertexCount, NativeArray<int> indices, int indexCount, ref NativeArray<UTriangle> triangles, ref int triangleCount, ref NativeArray<int4> delaEdges, ref int delaEdgeCount, ref float maxArea, ref float avgArea, ref float minArea)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(vertices));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(indices));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(triangles);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &triangleCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(delaEdges);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &delaEdgeCount;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxArea;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &avgArea;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minArea;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_BuildTrianglesAndEdges_Internal_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_UTriangle_byref_Int32_byref_NativeArray_1_int4_byref_Int32_byref_Single_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x0008CAAC File Offset: 0x0008ACAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748210, XrefRangeEnd = 748219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyGraph(NativeArray<float2> srcPoints, int srcPointCount, ref NativeArray<float2> dstPoints, ref int dstPointCount, NativeArray<int2> srcEdges, int srcEdgeCount, ref NativeArray<int2> dstEdges, ref int dstEdgeCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(srcPoints));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcPointCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dstPoints);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstPointCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(srcEdges));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcEdgeCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dstEdges);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstEdgeCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_CopyGraph_Private_Static_Void_NativeArray_1_float2_Int32_byref_NativeArray_1_float2_byref_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_int2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x0008CB98 File Offset: 0x0008AD98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748219, XrefRangeEnd = 748228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyGeometry(NativeArray<int> srcIndices, int srcIndexCount, ref NativeArray<int> dstIndices, ref int dstIndexCount, NativeArray<float2> srcVertices, int srcVertexCount, ref NativeArray<float2> dstVertices, ref int dstVertexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(srcIndices));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndexCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dstIndices);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstIndexCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(srcVertices));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcVertexCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dstVertices);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstVertexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_CopyGeometry_Private_Static_Void_NativeArray_1_Int32_Int32_byref_NativeArray_1_Int32_byref_Int32_NativeArray_1_float2_Int32_byref_NativeArray_1_float2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x0008CC84 File Offset: 0x0008AE84
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 748240, RefRangeEnd = 748244, XrefRangeStart = 748228, XrefRangeEnd = 748240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TransferOutput(NativeArray<int2> srcEdges, int srcEdgeCount, ref NativeArray<int2> dstEdges, ref int dstEdgeCount, NativeArray<int> srcIndices, int srcIndexCount, ref NativeArray<int> dstIndices, ref int dstIndexCount, NativeArray<float2> srcVertices, int srcVertexCount, ref NativeArray<float2> dstVertices, ref int dstVertexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(srcEdges));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcEdgeCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dstEdges);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstEdgeCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(srcIndices));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcIndexCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dstIndices);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstIndexCount;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(srcVertices));
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcVertexCount;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dstVertices);
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstVertexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_TransferOutput_Private_Static_Void_NativeArray_1_int2_Int32_byref_NativeArray_1_int2_byref_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_Int32_byref_Int32_NativeArray_1_float2_Int32_byref_NativeArray_1_float2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x0008CDD4 File Offset: 0x0008AFD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748250, RefRangeEnd = 748251, XrefRangeStart = 748244, XrefRangeEnd = 748250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GraphConditioner(NativeArray<float2> points, ref NativeArray<float2> pgPoints, ref int pgPointCount, ref NativeArray<int2> pgEdges, ref int pgEdgeCount, bool resetTopology)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(pgPoints);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pgPointCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(pgEdges);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pgEdgeCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resetTopology;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_GraphConditioner_Private_Static_Void_NativeArray_1_float2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x0008CE90 File Offset: 0x0008B090
		[CallerCount(0)]
		public unsafe static void Reorder(int startVertexCount, int index, ref NativeArray<int> indices, ref int indexCount, ref NativeArray<float2> vertices, ref int vertexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startVertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(indices);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(vertices);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_Reorder_Private_Static_Void_Int32_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_float2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x0008CF44 File Offset: 0x0008B144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748251, XrefRangeEnd = 748254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void VertexCleanupConditioner(int startVertexCount, ref NativeArray<int> indices, ref int indexCount, ref NativeArray<float2> vertices, ref int vertexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startVertexCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(indices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(vertices);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_VertexCleanupConditioner_Internal_Static_Void_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_float2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x0008CFE4 File Offset: 0x0008B1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748254, XrefRangeEnd = 748277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float4 ConvexQuad(Allocator allocator, NativeArray<float2> points, NativeArray<int2> edges, ref NativeArray<float2> outVertices, ref int outVertexCount, ref NativeArray<int> outIndices, ref int outIndexCount, ref NativeArray<int2> outEdges, ref int outEdgeCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outVertices);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outVertexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outIndices);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outIndexCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outEdges);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outEdgeCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_ConvexQuad_Public_Static_float4_Allocator_NativeArray_1_float2_NativeArray_1_int2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_int2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x0008D0FC File Offset: 0x0008B2FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748322, RefRangeEnd = 748323, XrefRangeStart = 748277, XrefRangeEnd = 748322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float4 Tessellate(Allocator allocator, NativeArray<float2> points, NativeArray<int2> edges, ref NativeArray<float2> outVertices, ref int outVertexCount, ref NativeArray<int> outIndices, ref int outIndexCount, ref NativeArray<int2> outEdges, ref int outEdgeCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outVertices);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outVertexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outIndices);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outIndexCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outEdges);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outEdgeCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_Tessellate_Public_Static_float4_Allocator_NativeArray_1_float2_NativeArray_1_int2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_int2_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x0008D214 File Offset: 0x0008B414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748323, XrefRangeEnd = 748457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float4 Subdivide(Allocator allocator, NativeArray<float2> points, NativeArray<int2> edges, ref NativeArray<float2> outVertices, ref int outVertexCount, ref NativeArray<int> outIndices, ref int outIndexCount, ref NativeArray<int2> outEdges, ref int outEdgeCount, float areaFactor, float targetArea, int refineIterations, int smoothenIterations)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(points));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(edges));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outVertices);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outVertexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outIndices);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outIndexCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(outEdges);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outEdgeCount;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref areaFactor;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetArea;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref refineIterations;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref smoothenIterations;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuleHandle.NativeMethodInfoPtr_Subdivide_Public_Static_float4_Allocator_NativeArray_1_float2_NativeArray_1_int2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_int2_byref_Int32_Single_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x0008D37C File Offset: 0x0008B57C
		// Note: this type is marked as 'beforefieldinit'.
		static ModuleHandle()
		{
			Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "ModuleHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr);
			ModuleHandle.NativeFieldInfoPtr_kMaxArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, "kMaxArea");
			ModuleHandle.NativeFieldInfoPtr_kMaxEdgeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, "kMaxEdgeCount");
			ModuleHandle.NativeFieldInfoPtr_kMaxIndexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, "kMaxIndexCount");
			ModuleHandle.NativeFieldInfoPtr_kMaxVertexCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, "kMaxVertexCount");
			ModuleHandle.NativeFieldInfoPtr_kMaxTriangleCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, "kMaxTriangleCount");
			ModuleHandle.NativeFieldInfoPtr_kMaxRefineIterations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, "kMaxRefineIterations");
			ModuleHandle.NativeFieldInfoPtr_kMaxSmoothenIterations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, "kMaxSmoothenIterations");
			ModuleHandle.NativeFieldInfoPtr_kIncrementAreaFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, "kIncrementAreaFactor");
			ModuleHandle.NativeMethodInfoPtr_Copy_Internal_Static_Void_NativeArray_1_T_Int32_NativeArray_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666032);
			ModuleHandle.NativeMethodInfoPtr_Copy_Internal_Static_Void_NativeArray_1_T_NativeArray_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666033);
			ModuleHandle.NativeMethodInfoPtr_InsertionSort_Internal_Static_Void_ptr_Void_Int32_Int32_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666034);
			ModuleHandle.NativeMethodInfoPtr_GetLower_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666035);
			ModuleHandle.NativeMethodInfoPtr_GetUpper_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666036);
			ModuleHandle.NativeMethodInfoPtr_GetEqual_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666037);
			ModuleHandle.NativeMethodInfoPtr_OrientFast_Internal_Static_Single_float2_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666038);
			ModuleHandle.NativeMethodInfoPtr_OrientFastDouble_Internal_Static_Double_double2_double2_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666039);
			ModuleHandle.NativeMethodInfoPtr_CircumCircle_Internal_Static_UCircle_UTriangle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666040);
			ModuleHandle.NativeMethodInfoPtr_IsInsideCircle_Internal_Static_Boolean_UCircle_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666041);
			ModuleHandle.NativeMethodInfoPtr_TriangleArea_Internal_Static_Single_float2_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666042);
			ModuleHandle.NativeMethodInfoPtr_Sign_Internal_Static_Single_float2_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666043);
			ModuleHandle.NativeMethodInfoPtr_IsInsideTriangle_Internal_Static_Boolean_float2_float2_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666044);
			ModuleHandle.NativeMethodInfoPtr_IsInsideTriangleApproximate_Internal_Static_Boolean_float2_float2_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666045);
			ModuleHandle.NativeMethodInfoPtr_IsInsideCircle_Internal_Static_Boolean_float2_float2_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666046);
			ModuleHandle.NativeMethodInfoPtr_BuildTriangles_Internal_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_UTriangle_byref_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666047);
			ModuleHandle.NativeMethodInfoPtr_BuildTriangles_Internal_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_UTriangle_byref_Int32_byref_Single_byref_Single_byref_Single_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666048);
			ModuleHandle.NativeMethodInfoPtr_BuildTrianglesAndEdges_Internal_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_UTriangle_byref_Int32_byref_NativeArray_1_int4_byref_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666049);
			ModuleHandle.NativeMethodInfoPtr_CopyGraph_Private_Static_Void_NativeArray_1_float2_Int32_byref_NativeArray_1_float2_byref_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_int2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666050);
			ModuleHandle.NativeMethodInfoPtr_CopyGeometry_Private_Static_Void_NativeArray_1_Int32_Int32_byref_NativeArray_1_Int32_byref_Int32_NativeArray_1_float2_Int32_byref_NativeArray_1_float2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666051);
			ModuleHandle.NativeMethodInfoPtr_TransferOutput_Private_Static_Void_NativeArray_1_int2_Int32_byref_NativeArray_1_int2_byref_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_Int32_byref_Int32_NativeArray_1_float2_Int32_byref_NativeArray_1_float2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666052);
			ModuleHandle.NativeMethodInfoPtr_GraphConditioner_Private_Static_Void_NativeArray_1_float2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666053);
			ModuleHandle.NativeMethodInfoPtr_Reorder_Private_Static_Void_Int32_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_float2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666054);
			ModuleHandle.NativeMethodInfoPtr_VertexCleanupConditioner_Internal_Static_Void_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_float2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666055);
			ModuleHandle.NativeMethodInfoPtr_ConvexQuad_Public_Static_float4_Allocator_NativeArray_1_float2_NativeArray_1_int2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_int2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666056);
			ModuleHandle.NativeMethodInfoPtr_Tessellate_Public_Static_float4_Allocator_NativeArray_1_float2_NativeArray_1_int2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_int2_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666057);
			ModuleHandle.NativeMethodInfoPtr_Subdivide_Public_Static_float4_Allocator_NativeArray_1_float2_NativeArray_1_int2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_int2_byref_Int32_Single_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, 100666058);
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x0008D668 File Offset: 0x0008B868
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06002064 RID: 8292 RVA: 0x0008D67C File Offset: 0x0008B87C
		// (set) Token: 0x06002065 RID: 8293 RVA: 0x0008D69A File Offset: 0x0008B89A
		public unsafe static int kMaxArea
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ModuleHandle.NativeFieldInfoPtr_kMaxArea, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuleHandle.NativeFieldInfoPtr_kMaxArea, (void*)(&value));
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06002066 RID: 8294 RVA: 0x0008D6AC File Offset: 0x0008B8AC
		// (set) Token: 0x06002067 RID: 8295 RVA: 0x0008D6CA File Offset: 0x0008B8CA
		public unsafe static int kMaxEdgeCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ModuleHandle.NativeFieldInfoPtr_kMaxEdgeCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuleHandle.NativeFieldInfoPtr_kMaxEdgeCount, (void*)(&value));
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06002068 RID: 8296 RVA: 0x0008D6DC File Offset: 0x0008B8DC
		// (set) Token: 0x06002069 RID: 8297 RVA: 0x0008D6FA File Offset: 0x0008B8FA
		public unsafe static int kMaxIndexCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ModuleHandle.NativeFieldInfoPtr_kMaxIndexCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuleHandle.NativeFieldInfoPtr_kMaxIndexCount, (void*)(&value));
			}
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600206A RID: 8298 RVA: 0x0008D70C File Offset: 0x0008B90C
		// (set) Token: 0x0600206B RID: 8299 RVA: 0x0008D72A File Offset: 0x0008B92A
		public unsafe static int kMaxVertexCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ModuleHandle.NativeFieldInfoPtr_kMaxVertexCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuleHandle.NativeFieldInfoPtr_kMaxVertexCount, (void*)(&value));
			}
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x0600206C RID: 8300 RVA: 0x0008D73C File Offset: 0x0008B93C
		// (set) Token: 0x0600206D RID: 8301 RVA: 0x0008D75A File Offset: 0x0008B95A
		public unsafe static int kMaxTriangleCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ModuleHandle.NativeFieldInfoPtr_kMaxTriangleCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuleHandle.NativeFieldInfoPtr_kMaxTriangleCount, (void*)(&value));
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x0600206E RID: 8302 RVA: 0x0008D76C File Offset: 0x0008B96C
		// (set) Token: 0x0600206F RID: 8303 RVA: 0x0008D78A File Offset: 0x0008B98A
		public unsafe static int kMaxRefineIterations
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ModuleHandle.NativeFieldInfoPtr_kMaxRefineIterations, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuleHandle.NativeFieldInfoPtr_kMaxRefineIterations, (void*)(&value));
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x0008D79C File Offset: 0x0008B99C
		// (set) Token: 0x06002071 RID: 8305 RVA: 0x0008D7BA File Offset: 0x0008B9BA
		public unsafe static int kMaxSmoothenIterations
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ModuleHandle.NativeFieldInfoPtr_kMaxSmoothenIterations, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuleHandle.NativeFieldInfoPtr_kMaxSmoothenIterations, (void*)(&value));
			}
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x0008D7CC File Offset: 0x0008B9CC
		// (set) Token: 0x06002073 RID: 8307 RVA: 0x0008D7EA File Offset: 0x0008B9EA
		public unsafe static float kIncrementAreaFactor
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(ModuleHandle.NativeFieldInfoPtr_kIncrementAreaFactor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuleHandle.NativeFieldInfoPtr_kIncrementAreaFactor, (void*)(&value));
			}
		}

		// Token: 0x04001681 RID: 5761
		private static readonly IntPtr NativeFieldInfoPtr_kMaxArea;

		// Token: 0x04001682 RID: 5762
		private static readonly IntPtr NativeFieldInfoPtr_kMaxEdgeCount;

		// Token: 0x04001683 RID: 5763
		private static readonly IntPtr NativeFieldInfoPtr_kMaxIndexCount;

		// Token: 0x04001684 RID: 5764
		private static readonly IntPtr NativeFieldInfoPtr_kMaxVertexCount;

		// Token: 0x04001685 RID: 5765
		private static readonly IntPtr NativeFieldInfoPtr_kMaxTriangleCount;

		// Token: 0x04001686 RID: 5766
		private static readonly IntPtr NativeFieldInfoPtr_kMaxRefineIterations;

		// Token: 0x04001687 RID: 5767
		private static readonly IntPtr NativeFieldInfoPtr_kMaxSmoothenIterations;

		// Token: 0x04001688 RID: 5768
		private static readonly IntPtr NativeFieldInfoPtr_kIncrementAreaFactor;

		// Token: 0x04001689 RID: 5769
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Internal_Static_Void_NativeArray_1_T_Int32_NativeArray_1_T_Int32_Int32_0;

		// Token: 0x0400168A RID: 5770
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Internal_Static_Void_NativeArray_1_T_NativeArray_1_T_Int32_0;

		// Token: 0x0400168B RID: 5771
		private static readonly IntPtr NativeMethodInfoPtr_InsertionSort_Internal_Static_Void_ptr_Void_Int32_Int32_U_0;

		// Token: 0x0400168C RID: 5772
		private static readonly IntPtr NativeMethodInfoPtr_GetLower_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0;

		// Token: 0x0400168D RID: 5773
		private static readonly IntPtr NativeMethodInfoPtr_GetUpper_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0;

		// Token: 0x0400168E RID: 5774
		private static readonly IntPtr NativeMethodInfoPtr_GetEqual_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0;

		// Token: 0x0400168F RID: 5775
		private static readonly IntPtr NativeMethodInfoPtr_OrientFast_Internal_Static_Single_float2_float2_float2_0;

		// Token: 0x04001690 RID: 5776
		private static readonly IntPtr NativeMethodInfoPtr_OrientFastDouble_Internal_Static_Double_double2_double2_double2_0;

		// Token: 0x04001691 RID: 5777
		private static readonly IntPtr NativeMethodInfoPtr_CircumCircle_Internal_Static_UCircle_UTriangle_0;

		// Token: 0x04001692 RID: 5778
		private static readonly IntPtr NativeMethodInfoPtr_IsInsideCircle_Internal_Static_Boolean_UCircle_float2_0;

		// Token: 0x04001693 RID: 5779
		private static readonly IntPtr NativeMethodInfoPtr_TriangleArea_Internal_Static_Single_float2_float2_float2_0;

		// Token: 0x04001694 RID: 5780
		private static readonly IntPtr NativeMethodInfoPtr_Sign_Internal_Static_Single_float2_float2_float2_0;

		// Token: 0x04001695 RID: 5781
		private static readonly IntPtr NativeMethodInfoPtr_IsInsideTriangle_Internal_Static_Boolean_float2_float2_float2_float2_0;

		// Token: 0x04001696 RID: 5782
		private static readonly IntPtr NativeMethodInfoPtr_IsInsideTriangleApproximate_Internal_Static_Boolean_float2_float2_float2_float2_0;

		// Token: 0x04001697 RID: 5783
		private static readonly IntPtr NativeMethodInfoPtr_IsInsideCircle_Internal_Static_Boolean_float2_float2_float2_float2_0;

		// Token: 0x04001698 RID: 5784
		private static readonly IntPtr NativeMethodInfoPtr_BuildTriangles_Internal_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_UTriangle_byref_Int32_byref_Single_byref_Single_byref_Single_0;

		// Token: 0x04001699 RID: 5785
		private static readonly IntPtr NativeMethodInfoPtr_BuildTriangles_Internal_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_UTriangle_byref_Int32_byref_Single_byref_Single_byref_Single_byref_Single_byref_Single_byref_Single_0;

		// Token: 0x0400169A RID: 5786
		private static readonly IntPtr NativeMethodInfoPtr_BuildTrianglesAndEdges_Internal_Static_Void_NativeArray_1_float2_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_UTriangle_byref_Int32_byref_NativeArray_1_int4_byref_Int32_byref_Single_byref_Single_byref_Single_0;

		// Token: 0x0400169B RID: 5787
		private static readonly IntPtr NativeMethodInfoPtr_CopyGraph_Private_Static_Void_NativeArray_1_float2_Int32_byref_NativeArray_1_float2_byref_Int32_NativeArray_1_int2_Int32_byref_NativeArray_1_int2_byref_Int32_0;

		// Token: 0x0400169C RID: 5788
		private static readonly IntPtr NativeMethodInfoPtr_CopyGeometry_Private_Static_Void_NativeArray_1_Int32_Int32_byref_NativeArray_1_Int32_byref_Int32_NativeArray_1_float2_Int32_byref_NativeArray_1_float2_byref_Int32_0;

		// Token: 0x0400169D RID: 5789
		private static readonly IntPtr NativeMethodInfoPtr_TransferOutput_Private_Static_Void_NativeArray_1_int2_Int32_byref_NativeArray_1_int2_byref_Int32_NativeArray_1_Int32_Int32_byref_NativeArray_1_Int32_byref_Int32_NativeArray_1_float2_Int32_byref_NativeArray_1_float2_byref_Int32_0;

		// Token: 0x0400169E RID: 5790
		private static readonly IntPtr NativeMethodInfoPtr_GraphConditioner_Private_Static_Void_NativeArray_1_float2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_int2_byref_Int32_Boolean_0;

		// Token: 0x0400169F RID: 5791
		private static readonly IntPtr NativeMethodInfoPtr_Reorder_Private_Static_Void_Int32_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_float2_byref_Int32_0;

		// Token: 0x040016A0 RID: 5792
		private static readonly IntPtr NativeMethodInfoPtr_VertexCleanupConditioner_Internal_Static_Void_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_float2_byref_Int32_0;

		// Token: 0x040016A1 RID: 5793
		private static readonly IntPtr NativeMethodInfoPtr_ConvexQuad_Public_Static_float4_Allocator_NativeArray_1_float2_NativeArray_1_int2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_int2_byref_Int32_0;

		// Token: 0x040016A2 RID: 5794
		private static readonly IntPtr NativeMethodInfoPtr_Tessellate_Public_Static_float4_Allocator_NativeArray_1_float2_NativeArray_1_int2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_int2_byref_Int32_0;

		// Token: 0x040016A3 RID: 5795
		private static readonly IntPtr NativeMethodInfoPtr_Subdivide_Public_Static_float4_Allocator_NativeArray_1_float2_NativeArray_1_int2_byref_NativeArray_1_float2_byref_Int32_byref_NativeArray_1_Int32_byref_Int32_byref_NativeArray_1_int2_byref_Int32_Single_Single_Int32_Int32_0;

		// Token: 0x020001F0 RID: 496
		private sealed class MethodInfoStoreGeneric_Copy_Internal_Static_Void_NativeArray_1_T_Int32_NativeArray_1_T_Int32_Int32_0<T>
		{
			// Token: 0x040016A4 RID: 5796
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ModuleHandle.NativeMethodInfoPtr_Copy_Internal_Static_Void_NativeArray_1_T_Int32_NativeArray_1_T_Int32_Int32_0, Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001F1 RID: 497
		private sealed class MethodInfoStoreGeneric_Copy_Internal_Static_Void_NativeArray_1_T_NativeArray_1_T_Int32_0<T>
		{
			// Token: 0x040016A5 RID: 5797
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ModuleHandle.NativeMethodInfoPtr_Copy_Internal_Static_Void_NativeArray_1_T_NativeArray_1_T_Int32_0, Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020001F2 RID: 498
		private sealed class MethodInfoStoreGeneric_InsertionSort_Internal_Static_Void_ptr_Void_Int32_Int32_U_0<T, U>
		{
			// Token: 0x040016A6 RID: 5798
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ModuleHandle.NativeMethodInfoPtr_InsertionSort_Internal_Static_Void_ptr_Void_Int32_Int32_U_0, Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr))
			}))));
		}

		// Token: 0x020001F3 RID: 499
		private sealed class MethodInfoStoreGeneric_GetLower_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0<T, U, X>
		{
			// Token: 0x040016A7 RID: 5799
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ModuleHandle.NativeMethodInfoPtr_GetLower_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0, Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<X>.NativeClassPtr))
			}))));
		}

		// Token: 0x020001F4 RID: 500
		private sealed class MethodInfoStoreGeneric_GetUpper_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0<T, U, X>
		{
			// Token: 0x040016A8 RID: 5800
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ModuleHandle.NativeMethodInfoPtr_GetUpper_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0, Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<X>.NativeClassPtr))
			}))));
		}

		// Token: 0x020001F5 RID: 501
		private sealed class MethodInfoStoreGeneric_GetEqual_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0<T, U, X>
		{
			// Token: 0x040016A9 RID: 5801
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ModuleHandle.NativeMethodInfoPtr_GetEqual_Internal_Static_Int32_NativeArray_1_T_Int32_U_X_0, Il2CppClassPointerStore<ModuleHandle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<X>.NativeClassPtr))
			}))));
		}
	}
}
