using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000047 RID: 71
	public static class CollectionUtils : Object
	{
		// Token: 0x0600040C RID: 1036 RVA: 0x00016E30 File Offset: 0x00015030
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 882012, RefRangeEnd = 882013, XrefRangeStart = 882012, XrefRangeEnd = 882012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullOrEmpty<T>(ICollection<T> collection)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.MethodInfoStoreGeneric_IsNullOrEmpty_Public_Static_Boolean_ICollection_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00016E88 File Offset: 0x00015088
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 882031, RefRangeEnd = 882050, XrefRangeStart = 882013, XrefRangeEnd = 882031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddRange<T>(this IList<T> initial, IEnumerable<T> collection)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initial);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(collection);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.MethodInfoStoreGeneric_AddRange_Public_Static_Void_IList_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00016EEC File Offset: 0x000150EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 882075, RefRangeEnd = 882076, XrefRangeStart = 882050, XrefRangeEnd = 882075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDictionaryType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.NativeMethodInfoPtr_IsDictionaryType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00016F44 File Offset: 0x00015144
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 882092, RefRangeEnd = 882096, XrefRangeStart = 882076, XrefRangeEnd = 882092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collectionType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(collectionItemType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.NativeMethodInfoPtr_ResolveEnumerableCollectionConstructor_Public_Static_ConstructorInfo_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00016FBC File Offset: 0x000151BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 882121, RefRangeEnd = 882123, XrefRangeStart = 882096, XrefRangeEnd = 882121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType, Type constructorArgumentType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collectionType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(collectionItemType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(constructorArgumentType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.NativeMethodInfoPtr_ResolveEnumerableCollectionConstructor_Public_Static_ConstructorInfo_Type_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0001704C File Offset: 0x0001524C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 882134, RefRangeEnd = 882137, XrefRangeStart = 882123, XrefRangeEnd = 882134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOf<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.MethodInfoStoreGeneric_IndexOf_Public_Static_Int32_IEnumerable_1_T_Func_2_T_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000170BC File Offset: 0x000152BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 882141, RefRangeEnd = 882143, XrefRangeStart = 882137, XrefRangeEnd = 882141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Contains<T>(this List<T> list, T value, IEqualityComparer comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.MethodInfoStoreGeneric_Contains_Public_Static_Boolean_List_1_T_T_IEqualityComparer_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00017184 File Offset: 0x00015384
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 882144, RefRangeEnd = 882148, XrefRangeStart = 882143, XrefRangeEnd = 882144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOfReference<T>(this List<T> list, T item)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = item;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.MethodInfoStoreGeneric_IndexOfReference_Public_Static_Int32_List_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00017234 File Offset: 0x00015434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 882148, RefRangeEnd = 882149, XrefRangeStart = 882148, XrefRangeEnd = 882148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FastReverse<T>(this List<T> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.MethodInfoStoreGeneric_FastReverse_Public_Static_Void_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00017280 File Offset: 0x00015480
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 882176, RefRangeEnd = 882177, XrefRangeStart = 882149, XrefRangeEnd = 882176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<int> GetDimensions(IList values, int dimensionsCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dimensionsCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.NativeMethodInfoPtr_GetDimensions_Private_Static_IList_1_Int32_IList_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<int>>(intPtr3) : null;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000172F4 File Offset: 0x000154F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 882196, RefRangeEnd = 882198, XrefRangeStart = 882177, XrefRangeEnd = 882196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyFromJaggedToMultidimensionalArray(IList values, Array multidimensionalArray, Il2CppStructArray<int> indices)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(multidimensionalArray);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.NativeMethodInfoPtr_CopyFromJaggedToMultidimensionalArray_Private_Static_Void_IList_Array_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00017370 File Offset: 0x00015570
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 882207, RefRangeEnd = 882209, XrefRangeStart = 882198, XrefRangeEnd = 882207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object JaggedArrayGetValue(IList values, Il2CppStructArray<int> indices)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.NativeMethodInfoPtr_JaggedArrayGetValue_Private_Static_Object_IList_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x000173E8 File Offset: 0x000155E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 882209, XrefRangeEnd = 882228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Array ToMultidimensionalArray(IList values, Type type, int rank)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rank;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.NativeMethodInfoPtr_ToMultidimensionalArray_Public_Static_Array_IList_Type_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00017474 File Offset: 0x00015674
		[CallerCount(347)]
		[CachedScanResults(RefRangeStart = 849931, RefRangeEnd = 850278, XrefRangeStart = 849931, XrefRangeEnd = 850278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> ArrayEmpty<T>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionUtils.MethodInfoStoreGeneric_ArrayEmpty_Public_Static_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000174B0 File Offset: 0x000156B0
		// Note: this type is marked as 'beforefieldinit'.
		static CollectionUtils()
		{
			Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "CollectionUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr);
			CollectionUtils.NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_ICollection_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663820);
			CollectionUtils.NativeMethodInfoPtr_AddRange_Public_Static_Void_IList_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663821);
			CollectionUtils.NativeMethodInfoPtr_IsDictionaryType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663822);
			CollectionUtils.NativeMethodInfoPtr_ResolveEnumerableCollectionConstructor_Public_Static_ConstructorInfo_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663823);
			CollectionUtils.NativeMethodInfoPtr_ResolveEnumerableCollectionConstructor_Public_Static_ConstructorInfo_Type_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663824);
			CollectionUtils.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_IEnumerable_1_T_Func_2_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663825);
			CollectionUtils.NativeMethodInfoPtr_Contains_Public_Static_Boolean_List_1_T_T_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663826);
			CollectionUtils.NativeMethodInfoPtr_IndexOfReference_Public_Static_Int32_List_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663827);
			CollectionUtils.NativeMethodInfoPtr_FastReverse_Public_Static_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663828);
			CollectionUtils.NativeMethodInfoPtr_GetDimensions_Private_Static_IList_1_Int32_IList_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663829);
			CollectionUtils.NativeMethodInfoPtr_CopyFromJaggedToMultidimensionalArray_Private_Static_Void_IList_Array_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663830);
			CollectionUtils.NativeMethodInfoPtr_JaggedArrayGetValue_Private_Static_Object_IList_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663831);
			CollectionUtils.NativeMethodInfoPtr_ToMultidimensionalArray_Public_Static_Array_IList_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663832);
			CollectionUtils.NativeMethodInfoPtr_ArrayEmpty_Public_Static_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, 100663833);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00002B3B File Offset: 0x00000D3B
		public CollectionUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_ICollection_1_T_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Static_Void_IList_1_T_IEnumerable_1_T_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_IsDictionaryType_Public_Static_Boolean_Type_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_ResolveEnumerableCollectionConstructor_Public_Static_ConstructorInfo_Type_Type_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_ResolveEnumerableCollectionConstructor_Public_Static_ConstructorInfo_Type_Type_Type_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Static_Int32_IEnumerable_1_T_Func_2_T_Boolean_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Static_Boolean_List_1_T_T_IEqualityComparer_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfReference_Public_Static_Int32_List_1_T_T_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_FastReverse_Public_Static_Void_List_1_T_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_GetDimensions_Private_Static_IList_1_Int32_IList_Int32_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_CopyFromJaggedToMultidimensionalArray_Private_Static_Void_IList_Array_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_JaggedArrayGetValue_Private_Static_Object_IList_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_ToMultidimensionalArray_Public_Static_Array_IList_Type_Int32_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_ArrayEmpty_Public_Static_Il2CppArrayBase_1_T_0;

		// Token: 0x02000048 RID: 72
		public static class EmptyArrayContainer<T> : Object
		{
			// Token: 0x0600041C RID: 1052 RVA: 0x000175F8 File Offset: 0x000157F8
			// Note: this type is marked as 'beforefieldinit'.
			static EmptyArrayContainer()
			{
				Il2CppClassPointerStore<CollectionUtils.EmptyArrayContainer<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr, "EmptyArrayContainer`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionUtils.EmptyArrayContainer<T>>.NativeClassPtr);
				CollectionUtils.EmptyArrayContainer<T>.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CollectionUtils.EmptyArrayContainer<T>>.NativeClassPtr, "Empty");
			}

			// Token: 0x0600041D RID: 1053 RVA: 0x00002B3B File Offset: 0x00000D3B
			public EmptyArrayContainer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000139 RID: 313
			// (get) Token: 0x0600041E RID: 1054 RVA: 0x00017674 File Offset: 0x00015874
			// (set) Token: 0x0600041F RID: 1055 RVA: 0x00017694 File Offset: 0x00015894
			public unsafe static Il2CppArrayBase<T> Empty
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CollectionUtils.EmptyArrayContainer<T>.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
					return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CollectionUtils.EmptyArrayContainer<T>.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400037E RID: 894
			private static readonly IntPtr NativeFieldInfoPtr_Empty;
		}

		// Token: 0x02000049 RID: 73
		private sealed class MethodInfoStoreGeneric_IsNullOrEmpty_Public_Static_Boolean_ICollection_1_T_0<T>
		{
			// Token: 0x0400037F RID: 895
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionUtils.NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_ICollection_1_T_0, Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004A RID: 74
		private sealed class MethodInfoStoreGeneric_AddRange_Public_Static_Void_IList_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x04000380 RID: 896
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionUtils.NativeMethodInfoPtr_AddRange_Public_Static_Void_IList_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004B RID: 75
		private sealed class MethodInfoStoreGeneric_IndexOf_Public_Static_Int32_IEnumerable_1_T_Func_2_T_Boolean_0<T>
		{
			// Token: 0x04000381 RID: 897
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionUtils.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_IEnumerable_1_T_Func_2_T_Boolean_0, Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004C RID: 76
		private sealed class MethodInfoStoreGeneric_Contains_Public_Static_Boolean_List_1_T_T_IEqualityComparer_0<T>
		{
			// Token: 0x04000382 RID: 898
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionUtils.NativeMethodInfoPtr_Contains_Public_Static_Boolean_List_1_T_T_IEqualityComparer_0, Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004D RID: 77
		private sealed class MethodInfoStoreGeneric_IndexOfReference_Public_Static_Int32_List_1_T_T_0<T>
		{
			// Token: 0x04000383 RID: 899
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionUtils.NativeMethodInfoPtr_IndexOfReference_Public_Static_Int32_List_1_T_T_0, Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004E RID: 78
		private sealed class MethodInfoStoreGeneric_FastReverse_Public_Static_Void_List_1_T_0<T>
		{
			// Token: 0x04000384 RID: 900
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionUtils.NativeMethodInfoPtr_FastReverse_Public_Static_Void_List_1_T_0, Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004F RID: 79
		private sealed class MethodInfoStoreGeneric_ArrayEmpty_Public_Static_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000385 RID: 901
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionUtils.NativeMethodInfoPtr_ArrayEmpty_Public_Static_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<CollectionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
