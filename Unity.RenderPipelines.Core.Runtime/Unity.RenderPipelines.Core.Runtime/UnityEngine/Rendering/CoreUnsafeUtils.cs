using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Unity.Collections;

namespace UnityEngine.Rendering
{
	// Token: 0x02000092 RID: 146
	public static class CoreUnsafeUtils : Object
	{
		// Token: 0x060007A7 RID: 1959 RVA: 0x00023F6C File Offset: 0x0002216C
		[CallerCount(0)]
		public unsafe static void CopyTo<T>(this List<T> list, void* dest, int count) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.MethodInfoStoreGeneric_CopyTo_Public_Static_Void_List_1_T_ptr_Void_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00023FE4 File Offset: 0x000221E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928411, RefRangeEnd = 928412, XrefRangeStart = 928411, XrefRangeEnd = 928411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTo<T>(this Il2CppArrayBase<T> list, void* dest, int count) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.MethodInfoStoreGeneric_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_ptr_Void_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002405C File Offset: 0x0002225C
		[CallerCount(0)]
		public unsafe static void CalculateRadixParams(int radixBits, out int bitStates)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref radixBits;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bitStates;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_CalculateRadixParams_Private_Static_Void_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x000240B8 File Offset: 0x000222B8
		[CallerCount(0)]
		public unsafe static int CalculateRadixSupportSize(int bitStates, int arrayLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitStates;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_CalculateRadixSupportSize_Private_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00024120 File Offset: 0x00022320
		[CallerCount(0)]
		public unsafe static void CalculateRadixSortSupportArrays(int bitStates, int arrayLength, uint* supportArray, out uint* bucketIndices, out uint* bucketSizes, out uint* bucketPrefix, out uint* arrayOutput)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitStates;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(supportArray);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bucketIndices;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bucketSizes;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bucketPrefix;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &arrayOutput;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_CalculateRadixSortSupportArrays_Private_Static_Void_Int32_Int32_ptr_UInt32_byref_ptr_UInt32_byref_ptr_UInt32_byref_ptr_UInt32_byref_ptr_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x000241E0 File Offset: 0x000223E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 928413, RefRangeEnd = 928415, XrefRangeStart = 928412, XrefRangeEnd = 928413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MergeSort(uint* array, uint* support, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(support);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_MergeSort_Private_Static_Void_ptr_UInt32_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00024258 File Offset: 0x00022458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928415, XrefRangeEnd = 928425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MergeSort(Il2CppStructArray<uint> arr, int sortSize, ref Il2CppStructArray<uint> supportArray)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(supportArray);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_MergeSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_byref_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000242D0 File Offset: 0x000224D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928425, XrefRangeEnd = 928439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MergeSort(NativeArray<uint> arr, int sortSize, ref NativeArray<uint> supportArray)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortSize;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(supportArray);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_MergeSort_Public_Static_Void_NativeArray_1_UInt32_Int32_byref_NativeArray_1_UInt32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			supportArray = ((intPtr4 == 0) ? null : new NativeArray(intPtr4));
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00024368 File Offset: 0x00022568
		[CallerCount(0)]
		public unsafe static void InsertionSort(uint* arr, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_InsertionSort_Private_Static_Void_ptr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000243C8 File Offset: 0x000225C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928439, XrefRangeEnd = 928443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertionSort(Il2CppStructArray<uint> arr, int sortSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_InsertionSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00024428 File Offset: 0x00022628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928443, XrefRangeEnd = 928451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertionSort(NativeArray<uint> arr, int sortSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_InsertionSort_Public_Static_Void_NativeArray_1_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00024488 File Offset: 0x00022688
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 928452, RefRangeEnd = 928454, XrefRangeStart = 928451, XrefRangeEnd = 928452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RadixSort(uint* array, uint* support, int radixBits, int bitStates, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(support);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radixBits;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitStates;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_RadixSort_Private_Static_Void_ptr_UInt32_ptr_UInt32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00024524 File Offset: 0x00022724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928454, XrefRangeEnd = 928465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RadixSort(Il2CppStructArray<uint> arr, int sortSize, ref Il2CppStructArray<uint> supportArray, int radixBits = 8)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(supportArray);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radixBits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_RadixSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_byref_Il2CppStructArray_1_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x000245B0 File Offset: 0x000227B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928465, XrefRangeEnd = 928479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RadixSort(NativeArray<uint> array, int sortSize, ref NativeArray<uint> supportArray, int radixBits = 8)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortSize;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(supportArray);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radixBits;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_RadixSort_Public_Static_Void_NativeArray_1_UInt32_Int32_byref_NativeArray_1_UInt32_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			supportArray = ((intPtr4 == 0) ? null : new NativeArray(intPtr4));
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00024658 File Offset: 0x00022858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928479, XrefRangeEnd = 928483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void QuickSort(Il2CppStructArray<uint> arr, int left, int right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref left;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x000246C8 File Offset: 0x000228C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928483, RefRangeEnd = 928484, XrefRangeStart = 928483, XrefRangeEnd = 928483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void QuickSort<T>(int count, void* data) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.MethodInfoStoreGeneric_QuickSort_Public_Static_Void_Int32_ptr_Void_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00024728 File Offset: 0x00022928
		[CallerCount(0)]
		public unsafe static void QuickSort<TValue, TKey, TGetter>(int count, void* data) where TValue : new() where TKey : new() where TGetter : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.MethodInfoStoreGeneric_QuickSort_Public_Static_Void_Int32_ptr_Void_0<TValue, TKey, TGetter>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00024788 File Offset: 0x00022988
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928484, RefRangeEnd = 928485, XrefRangeStart = 928484, XrefRangeEnd = 928484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void QuickSort<TValue, TKey, TGetter>(void* data, int left, int right) where TValue : new() where TKey : new() where TGetter : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref left;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.MethodInfoStoreGeneric_QuickSort_Public_Static_Void_ptr_Void_Int32_Int32_0<TValue, TKey, TGetter>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x000247F8 File Offset: 0x000229F8
		[CallerCount(0)]
		public unsafe static int IndexOf<T>(void* data, int count, T v) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = v;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref v;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.MethodInfoStoreGeneric_IndexOf_Public_Static_Int32_ptr_Void_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x000248BC File Offset: 0x00022ABC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928499, RefRangeEnd = 928500, XrefRangeStart = 928485, XrefRangeEnd = 928499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareHashes<TOldValue, TOldGetter, TNewValue, TNewGetter>(int oldHashCount, void* oldHashes, int newHashCount, void* newHashes, int* addIndices, int* removeIndices, out int addCount, out int remCount) where TOldValue : new() where TOldGetter : new() where TNewValue : new() where TNewGetter : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldHashCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldHashes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newHashCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newHashes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(addIndices);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(removeIndices);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &addCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &remCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.MethodInfoStoreGeneric_CompareHashes_Public_Static_Int32_Int32_ptr_Void_Int32_ptr_Void_ptr_Int32_ptr_Int32_byref_Int32_byref_Int32_0<TOldValue, TOldGetter, TNewValue, TNewGetter>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x000249AC File Offset: 0x00022BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928500, XrefRangeEnd = 928503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareHashes(int oldHashCount, Hash128* oldHashes, int newHashCount, Hash128* newHashes, int* addIndices, int* removeIndices, out int addCount, out int remCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldHashCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldHashes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newHashCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newHashes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(addIndices);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(removeIndices);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &addCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &remCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_CompareHashes_Public_Static_Int32_Int32_ptr_Hash128_Int32_ptr_Hash128_ptr_Int32_ptr_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00024A9C File Offset: 0x00022C9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928505, RefRangeEnd = 928506, XrefRangeStart = 928503, XrefRangeEnd = 928505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CombineHashes<TValue, TGetter>(int count, void* hashes, Hash128* outHash) where TValue : new() where TGetter : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hashes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outHash);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.MethodInfoStoreGeneric_CombineHashes_Public_Static_Void_Int32_ptr_Void_ptr_Hash128_0<TValue, TGetter>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00024B14 File Offset: 0x00022D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928506, XrefRangeEnd = 928509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CombineHashes(int count, Hash128* hashes, Hash128* outHash)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hashes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outHash);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_CombineHashes_Public_Static_Void_Int32_ptr_Hash128_ptr_Hash128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00024B8C File Offset: 0x00022D8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928509, XrefRangeEnd = 928515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Partition<TValue, TKey, TGetter>(void* data, int left, int right) where TValue : new() where TKey : new() where TGetter : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref left;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.MethodInfoStoreGeneric_Partition_Private_Static_Int32_ptr_Void_Int32_Int32_0<TValue, TKey, TGetter>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00024C0C File Offset: 0x00022E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928515, XrefRangeEnd = 928527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HaveDuplicates(Il2CppStructArray<int> arr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.NativeMethodInfoPtr_HaveDuplicates_Public_Static_Boolean_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00024C64 File Offset: 0x00022E64
		// Note: this type is marked as 'beforefieldinit'.
		static CoreUnsafeUtils()
		{
			Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "CoreUnsafeUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr);
			CoreUnsafeUtils.NativeMethodInfoPtr_CopyTo_Public_Static_Void_List_1_T_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664018);
			CoreUnsafeUtils.NativeMethodInfoPtr_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664019);
			CoreUnsafeUtils.NativeMethodInfoPtr_CalculateRadixParams_Private_Static_Void_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664020);
			CoreUnsafeUtils.NativeMethodInfoPtr_CalculateRadixSupportSize_Private_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664021);
			CoreUnsafeUtils.NativeMethodInfoPtr_CalculateRadixSortSupportArrays_Private_Static_Void_Int32_Int32_ptr_UInt32_byref_ptr_UInt32_byref_ptr_UInt32_byref_ptr_UInt32_byref_ptr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664022);
			CoreUnsafeUtils.NativeMethodInfoPtr_MergeSort_Private_Static_Void_ptr_UInt32_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664023);
			CoreUnsafeUtils.NativeMethodInfoPtr_MergeSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_byref_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664024);
			CoreUnsafeUtils.NativeMethodInfoPtr_MergeSort_Public_Static_Void_NativeArray_1_UInt32_Int32_byref_NativeArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664025);
			CoreUnsafeUtils.NativeMethodInfoPtr_InsertionSort_Private_Static_Void_ptr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664026);
			CoreUnsafeUtils.NativeMethodInfoPtr_InsertionSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664027);
			CoreUnsafeUtils.NativeMethodInfoPtr_InsertionSort_Public_Static_Void_NativeArray_1_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664028);
			CoreUnsafeUtils.NativeMethodInfoPtr_RadixSort_Private_Static_Void_ptr_UInt32_ptr_UInt32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664029);
			CoreUnsafeUtils.NativeMethodInfoPtr_RadixSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_byref_Il2CppStructArray_1_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664030);
			CoreUnsafeUtils.NativeMethodInfoPtr_RadixSort_Public_Static_Void_NativeArray_1_UInt32_Int32_byref_NativeArray_1_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664031);
			CoreUnsafeUtils.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664032);
			CoreUnsafeUtils.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Int32_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664033);
			CoreUnsafeUtils.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Int32_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664034);
			CoreUnsafeUtils.NativeMethodInfoPtr_QuickSort_Public_Static_Void_ptr_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664035);
			CoreUnsafeUtils.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_ptr_Void_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664036);
			CoreUnsafeUtils.NativeMethodInfoPtr_CompareHashes_Public_Static_Int32_Int32_ptr_Void_Int32_ptr_Void_ptr_Int32_ptr_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664037);
			CoreUnsafeUtils.NativeMethodInfoPtr_CompareHashes_Public_Static_Int32_Int32_ptr_Hash128_Int32_ptr_Hash128_ptr_Int32_ptr_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664038);
			CoreUnsafeUtils.NativeMethodInfoPtr_CombineHashes_Public_Static_Void_Int32_ptr_Void_ptr_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664039);
			CoreUnsafeUtils.NativeMethodInfoPtr_CombineHashes_Public_Static_Void_Int32_ptr_Hash128_ptr_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664040);
			CoreUnsafeUtils.NativeMethodInfoPtr_Partition_Private_Static_Int32_ptr_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664041);
			CoreUnsafeUtils.NativeMethodInfoPtr_HaveDuplicates_Public_Static_Boolean_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, 100664042);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public CoreUnsafeUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000568 RID: 1384
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Static_Void_List_1_T_ptr_Void_Int32_0;

		// Token: 0x04000569 RID: 1385
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_ptr_Void_Int32_0;

		// Token: 0x0400056A RID: 1386
		private static readonly IntPtr NativeMethodInfoPtr_CalculateRadixParams_Private_Static_Void_Int32_byref_Int32_0;

		// Token: 0x0400056B RID: 1387
		private static readonly IntPtr NativeMethodInfoPtr_CalculateRadixSupportSize_Private_Static_Int32_Int32_Int32_0;

		// Token: 0x0400056C RID: 1388
		private static readonly IntPtr NativeMethodInfoPtr_CalculateRadixSortSupportArrays_Private_Static_Void_Int32_Int32_ptr_UInt32_byref_ptr_UInt32_byref_ptr_UInt32_byref_ptr_UInt32_byref_ptr_UInt32_0;

		// Token: 0x0400056D RID: 1389
		private static readonly IntPtr NativeMethodInfoPtr_MergeSort_Private_Static_Void_ptr_UInt32_ptr_UInt32_Int32_0;

		// Token: 0x0400056E RID: 1390
		private static readonly IntPtr NativeMethodInfoPtr_MergeSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_byref_Il2CppStructArray_1_UInt32_0;

		// Token: 0x0400056F RID: 1391
		private static readonly IntPtr NativeMethodInfoPtr_MergeSort_Public_Static_Void_NativeArray_1_UInt32_Int32_byref_NativeArray_1_UInt32_0;

		// Token: 0x04000570 RID: 1392
		private static readonly IntPtr NativeMethodInfoPtr_InsertionSort_Private_Static_Void_ptr_UInt32_Int32_0;

		// Token: 0x04000571 RID: 1393
		private static readonly IntPtr NativeMethodInfoPtr_InsertionSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_0;

		// Token: 0x04000572 RID: 1394
		private static readonly IntPtr NativeMethodInfoPtr_InsertionSort_Public_Static_Void_NativeArray_1_UInt32_Int32_0;

		// Token: 0x04000573 RID: 1395
		private static readonly IntPtr NativeMethodInfoPtr_RadixSort_Private_Static_Void_ptr_UInt32_ptr_UInt32_Int32_Int32_Int32_0;

		// Token: 0x04000574 RID: 1396
		private static readonly IntPtr NativeMethodInfoPtr_RadixSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_byref_Il2CppStructArray_1_UInt32_Int32_0;

		// Token: 0x04000575 RID: 1397
		private static readonly IntPtr NativeMethodInfoPtr_RadixSort_Public_Static_Void_NativeArray_1_UInt32_Int32_byref_NativeArray_1_UInt32_Int32_0;

		// Token: 0x04000576 RID: 1398
		private static readonly IntPtr NativeMethodInfoPtr_QuickSort_Public_Static_Void_Il2CppStructArray_1_UInt32_Int32_Int32_0;

		// Token: 0x04000577 RID: 1399
		private static readonly IntPtr NativeMethodInfoPtr_QuickSort_Public_Static_Void_Int32_ptr_Void_0;

		// Token: 0x04000578 RID: 1400
		private static readonly IntPtr NativeMethodInfoPtr_QuickSort_Public_Static_Void_Int32_ptr_Void_0;

		// Token: 0x04000579 RID: 1401
		private static readonly IntPtr NativeMethodInfoPtr_QuickSort_Public_Static_Void_ptr_Void_Int32_Int32_0;

		// Token: 0x0400057A RID: 1402
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Static_Int32_ptr_Void_Int32_T_0;

		// Token: 0x0400057B RID: 1403
		private static readonly IntPtr NativeMethodInfoPtr_CompareHashes_Public_Static_Int32_Int32_ptr_Void_Int32_ptr_Void_ptr_Int32_ptr_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x0400057C RID: 1404
		private static readonly IntPtr NativeMethodInfoPtr_CompareHashes_Public_Static_Int32_Int32_ptr_Hash128_Int32_ptr_Hash128_ptr_Int32_ptr_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x0400057D RID: 1405
		private static readonly IntPtr NativeMethodInfoPtr_CombineHashes_Public_Static_Void_Int32_ptr_Void_ptr_Hash128_0;

		// Token: 0x0400057E RID: 1406
		private static readonly IntPtr NativeMethodInfoPtr_CombineHashes_Public_Static_Void_Int32_ptr_Hash128_ptr_Hash128_0;

		// Token: 0x0400057F RID: 1407
		private static readonly IntPtr NativeMethodInfoPtr_Partition_Private_Static_Int32_ptr_Void_Int32_Int32_0;

		// Token: 0x04000580 RID: 1408
		private static readonly IntPtr NativeMethodInfoPtr_HaveDuplicates_Public_Static_Boolean_Il2CppStructArray_1_Int32_0;

		// Token: 0x02000093 RID: 147
		[StructLayout(2)]
		public struct FixedBufferStringQueue
		{
			// Token: 0x1700022B RID: 555
			// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00024E88 File Offset: 0x00023088
			// (set) Token: 0x060007C3 RID: 1987 RVA: 0x00024ECC File Offset: 0x000230CC
			public unsafe int Count
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_set_Count_Private_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060007C4 RID: 1988 RVA: 0x00024F14 File Offset: 0x00023114
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928403, XrefRangeEnd = 928404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FixedBufferStringQueue(byte* ptr, int length)
			{
				IntPtr* ptr2;
				checked
				{
					ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
				}
				ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr__ctor_Public_Void_ptr_Byte_Int32_0, ref this, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007C5 RID: 1989 RVA: 0x00024F74 File Offset: 0x00023174
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928404, XrefRangeEnd = 928406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryPush(string v)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(v);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_TryPush_Public_Boolean_String_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007C6 RID: 1990 RVA: 0x00024FCC File Offset: 0x000231CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928406, XrefRangeEnd = 928407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryPop(out string v)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_TryPop_Public_Boolean_byref_String_0, ref this, (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					v = IL2CPP.Il2CppStringToManaged(intPtr);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060007C7 RID: 1991 RVA: 0x00025034 File Offset: 0x00023234
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928407, XrefRangeEnd = 928408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_Clear_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007C8 RID: 1992 RVA: 0x00025068 File Offset: 0x00023268
			// Note: this type is marked as 'beforefieldinit'.
			static FixedBufferStringQueue()
			{
				Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, "FixedBufferStringQueue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr);
				CoreUnsafeUtils.FixedBufferStringQueue.NativeFieldInfoPtr_m_ReadCursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, "m_ReadCursor");
				CoreUnsafeUtils.FixedBufferStringQueue.NativeFieldInfoPtr_m_WriteCursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, "m_WriteCursor");
				CoreUnsafeUtils.FixedBufferStringQueue.NativeFieldInfoPtr_m_BufferEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, "m_BufferEnd");
				CoreUnsafeUtils.FixedBufferStringQueue.NativeFieldInfoPtr_m_BufferStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, "m_BufferStart");
				CoreUnsafeUtils.FixedBufferStringQueue.NativeFieldInfoPtr_m_BufferLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, "m_BufferLength");
				CoreUnsafeUtils.FixedBufferStringQueue.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, "<Count>k__BackingField");
				CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, 100664043);
				CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_set_Count_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, 100664044);
				CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr__ctor_Public_Void_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, 100664045);
				CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_TryPush_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, 100664046);
				CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_TryPop_Public_Boolean_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, 100664047);
				CoreUnsafeUtils.FixedBufferStringQueue.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, 100664048);
			}

			// Token: 0x060007C9 RID: 1993 RVA: 0x00025183 File Offset: 0x00023383
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CoreUnsafeUtils.FixedBufferStringQueue>.NativeClassPtr, ref this));
			}

			// Token: 0x04000581 RID: 1409
			private static readonly IntPtr NativeFieldInfoPtr_m_ReadCursor;

			// Token: 0x04000582 RID: 1410
			private static readonly IntPtr NativeFieldInfoPtr_m_WriteCursor;

			// Token: 0x04000583 RID: 1411
			private static readonly IntPtr NativeFieldInfoPtr_m_BufferEnd;

			// Token: 0x04000584 RID: 1412
			private static readonly IntPtr NativeFieldInfoPtr_m_BufferStart;

			// Token: 0x04000585 RID: 1413
			private static readonly IntPtr NativeFieldInfoPtr_m_BufferLength;

			// Token: 0x04000586 RID: 1414
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000587 RID: 1415
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

			// Token: 0x04000588 RID: 1416
			private static readonly IntPtr NativeMethodInfoPtr_set_Count_Private_set_Void_Int32_0;

			// Token: 0x04000589 RID: 1417
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_Byte_Int32_0;

			// Token: 0x0400058A RID: 1418
			private static readonly IntPtr NativeMethodInfoPtr_TryPush_Public_Boolean_String_0;

			// Token: 0x0400058B RID: 1419
			private static readonly IntPtr NativeMethodInfoPtr_TryPop_Public_Boolean_byref_String_0;

			// Token: 0x0400058C RID: 1420
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

			// Token: 0x0400058D RID: 1421
			[FieldOffset(0)]
			public IntPtr m_ReadCursor;

			// Token: 0x0400058E RID: 1422
			[FieldOffset(8)]
			public IntPtr m_WriteCursor;

			// Token: 0x0400058F RID: 1423
			[FieldOffset(16)]
			public readonly IntPtr m_BufferEnd;

			// Token: 0x04000590 RID: 1424
			[FieldOffset(24)]
			public readonly IntPtr m_BufferStart;

			// Token: 0x04000591 RID: 1425
			[FieldOffset(32)]
			public readonly int m_BufferLength;

			// Token: 0x04000592 RID: 1426
			[FieldOffset(36)]
			public int field_Private_Int32_0;
		}

		// Token: 0x02000094 RID: 148
		public class IKeyGetter<TValue, TKey> : Il2CppObjectBase
		{
			// Token: 0x060007CA RID: 1994 RVA: 0x00025198 File Offset: 0x00023398
			[CallerCount(0)]
			public unsafe virtual TKey Get(ref TValue v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(v);
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CoreUnsafeUtils.IKeyGetter<TValue, TKey>.NativeMethodInfoPtr_Get_Public_Abstract_Virtual_New_TKey_byref_TValue_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					v = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<TValue>(intPtr4, false, false));
					return IL2CPP.PointerToValueGeneric<TKey>(intPtr2, false, true);
				}
			}

			// Token: 0x060007CB RID: 1995 RVA: 0x0002522C File Offset: 0x0002342C
			// Note: this type is marked as 'beforefieldinit'.
			static IKeyGetter()
			{
				Il2CppClassPointerStore<CoreUnsafeUtils.IKeyGetter<TValue, TKey>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, "IKeyGetter`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr))
				})).TypeHandle.value);
				CoreUnsafeUtils.IKeyGetter<TValue, TKey>.NativeMethodInfoPtr_Get_Public_Abstract_Virtual_New_TKey_byref_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils.IKeyGetter<TValue, TKey>>.NativeClassPtr, 100664049);
			}

			// Token: 0x060007CC RID: 1996 RVA: 0x000252AE File Offset: 0x000234AE
			public IKeyGetter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000593 RID: 1427
			private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Abstract_Virtual_New_TKey_byref_TValue_0;
		}

		// Token: 0x02000095 RID: 149
		public sealed class DefaultKeyGetter<T> : ValueType
		{
			// Token: 0x060007CD RID: 1997 RVA: 0x000252B8 File Offset: 0x000234B8
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 667024, RefRangeEnd = 667028, XrefRangeStart = 667024, XrefRangeEnd = 667028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T Get(ref T v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(v);
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.DefaultKeyGetter<T>.NativeMethodInfoPtr_Get_Public_Virtual_Final_New_T_byref_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					v = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
					return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
				}
			}

			// Token: 0x060007CE RID: 1998 RVA: 0x00025344 File Offset: 0x00023544
			// Note: this type is marked as 'beforefieldinit'.
			static DefaultKeyGetter()
			{
				Il2CppClassPointerStore<CoreUnsafeUtils.DefaultKeyGetter<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, "DefaultKeyGetter`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreUnsafeUtils.DefaultKeyGetter<T>>.NativeClassPtr);
				CoreUnsafeUtils.DefaultKeyGetter<T>.NativeMethodInfoPtr_Get_Public_Virtual_Final_New_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils.DefaultKeyGetter<T>>.NativeClassPtr, 100664050);
			}

			// Token: 0x060007CF RID: 1999 RVA: 0x0000415B File Offset: 0x0000235B
			public DefaultKeyGetter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060007D0 RID: 2000 RVA: 0x000253BE File Offset: 0x000235BE
			public DefaultKeyGetter()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreUnsafeUtils.DefaultKeyGetter<T>>.NativeClassPtr))
			{
			}

			// Token: 0x04000594 RID: 1428
			private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Virtual_Final_New_T_byref_T_0;
		}

		// Token: 0x02000096 RID: 150
		[StructLayout(2)]
		public struct UintKeyGetter
		{
			// Token: 0x060007D1 RID: 2001 RVA: 0x000253D0 File Offset: 0x000235D0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 928408, RefRangeEnd = 928411, XrefRangeStart = 928408, XrefRangeEnd = 928408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe uint Get(ref uint v)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &v;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreUnsafeUtils.UintKeyGetter.NativeMethodInfoPtr_Get_Public_Virtual_Final_New_UInt32_byref_UInt32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007D2 RID: 2002 RVA: 0x00025424 File Offset: 0x00023624
			// Note: this type is marked as 'beforefieldinit'.
			static UintKeyGetter()
			{
				Il2CppClassPointerStore<CoreUnsafeUtils.UintKeyGetter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr, "UintKeyGetter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreUnsafeUtils.UintKeyGetter>.NativeClassPtr);
				CoreUnsafeUtils.UintKeyGetter.NativeMethodInfoPtr_Get_Public_Virtual_Final_New_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreUnsafeUtils.UintKeyGetter>.NativeClassPtr, 100664051);
			}

			// Token: 0x060007D3 RID: 2003 RVA: 0x00025458 File Offset: 0x00023658
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CoreUnsafeUtils.UintKeyGetter>.NativeClassPtr, ref this));
			}

			// Token: 0x04000595 RID: 1429
			private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Virtual_Final_New_UInt32_byref_UInt32_0;
		}

		// Token: 0x02000097 RID: 151
		private sealed class MethodInfoStoreGeneric_CopyTo_Public_Static_Void_List_1_T_ptr_Void_Int32_0<T>
		{
			// Token: 0x04000596 RID: 1430
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUnsafeUtils.NativeMethodInfoPtr_CopyTo_Public_Static_Void_List_1_T_ptr_Void_Int32_0, Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000098 RID: 152
		private sealed class MethodInfoStoreGeneric_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_ptr_Void_Int32_0<T>
		{
			// Token: 0x04000597 RID: 1431
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUnsafeUtils.NativeMethodInfoPtr_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_ptr_Void_Int32_0, Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_QuickSort_Public_Static_Void_Int32_ptr_Void_0<T>
		{
			// Token: 0x04000598 RID: 1432
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUnsafeUtils.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Int32_ptr_Void_0, Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009A RID: 154
		private sealed class MethodInfoStoreGeneric_QuickSort_Public_Static_Void_Int32_ptr_Void_0<TValue, TKey, TGetter>
		{
			// Token: 0x04000599 RID: 1433
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUnsafeUtils.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Int32_ptr_Void_0, Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TGetter>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200009B RID: 155
		private sealed class MethodInfoStoreGeneric_QuickSort_Public_Static_Void_ptr_Void_Int32_Int32_0<TValue, TKey, TGetter>
		{
			// Token: 0x0400059A RID: 1434
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUnsafeUtils.NativeMethodInfoPtr_QuickSort_Public_Static_Void_ptr_Void_Int32_Int32_0, Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TGetter>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200009C RID: 156
		private sealed class MethodInfoStoreGeneric_IndexOf_Public_Static_Int32_ptr_Void_Int32_T_0<T>
		{
			// Token: 0x0400059B RID: 1435
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUnsafeUtils.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_ptr_Void_Int32_T_0, Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009D RID: 157
		private sealed class MethodInfoStoreGeneric_CompareHashes_Public_Static_Int32_Int32_ptr_Void_Int32_ptr_Void_ptr_Int32_ptr_Int32_byref_Int32_byref_Int32_0<TOldValue, TOldGetter, TNewValue, TNewGetter>
		{
			// Token: 0x0400059C RID: 1436
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUnsafeUtils.NativeMethodInfoPtr_CompareHashes_Public_Static_Int32_Int32_ptr_Void_Int32_ptr_Void_ptr_Int32_ptr_Int32_byref_Int32_byref_Int32_0, Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOldValue>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOldGetter>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TNewValue>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TNewGetter>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200009E RID: 158
		private sealed class MethodInfoStoreGeneric_CombineHashes_Public_Static_Void_Int32_ptr_Void_ptr_Hash128_0<TValue, TGetter>
		{
			// Token: 0x0400059D RID: 1437
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUnsafeUtils.NativeMethodInfoPtr_CombineHashes_Public_Static_Void_Int32_ptr_Void_ptr_Hash128_0, Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TGetter>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200009F RID: 159
		private sealed class MethodInfoStoreGeneric_Partition_Private_Static_Int32_ptr_Void_Int32_Int32_0<TValue, TKey, TGetter>
		{
			// Token: 0x0400059E RID: 1438
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CoreUnsafeUtils.NativeMethodInfoPtr_Partition_Private_Static_Int32_ptr_Void_Int32_Int32_0, Il2CppClassPointerStore<CoreUnsafeUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TGetter>.NativeClassPtr))
			}))));
		}
	}
}
