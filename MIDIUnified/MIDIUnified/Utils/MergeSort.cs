using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace ForieroEngine.MIDIUnified.Utils
{
	// Token: 0x020000CB RID: 203
	public class MergeSort : Object
	{
		// Token: 0x06000FAF RID: 4015 RVA: 0x00047114 File Offset: 0x00045314
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 94803, RefRangeEnd = 94804, XrefRangeStart = 94803, XrefRangeEnd = 94804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Sort<T>(IList<T> list, int lowIndex, int highIndex, IComparer<T> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MergeSort.MethodInfoStoreGeneric_Sort_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0004719C File Offset: 0x0004539C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Sort<T>(IList<T> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MergeSort.MethodInfoStoreGeneric_Sort_Public_Static_Void_IList_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x000471E8 File Offset: 0x000453E8
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 159286, RefRangeEnd = 159315, XrefRangeStart = 159286, XrefRangeEnd = 159315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Sort<T>(IList<T> list, IComparer<T> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MergeSort.MethodInfoStoreGeneric_Sort_Public_Static_Void_IList_1_T_IComparer_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0004724C File Offset: 0x0004544C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MergeSort()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MergeSort>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MergeSort.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00047298 File Offset: 0x00045498
		// Note: this type is marked as 'beforefieldinit'.
		static MergeSort()
		{
			Il2CppClassPointerStore<MergeSort>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Utils", "MergeSort");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MergeSort>.NativeClassPtr);
			MergeSort.NativeMethodInfoPtr_Sort_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MergeSort>.NativeClassPtr, 100664922);
			MergeSort.NativeMethodInfoPtr_Sort_Public_Static_Void_IList_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MergeSort>.NativeClassPtr, 100664923);
			MergeSort.NativeMethodInfoPtr_Sort_Public_Static_Void_IList_1_T_IComparer_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MergeSort>.NativeClassPtr, 100664924);
			MergeSort.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MergeSort>.NativeClassPtr, 100664925);
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x000024BB File Offset: 0x000006BB
		public MergeSort(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C57 RID: 3159
		private static readonly IntPtr NativeMethodInfoPtr_Sort_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0;

		// Token: 0x04000C58 RID: 3160
		private static readonly IntPtr NativeMethodInfoPtr_Sort_Public_Static_Void_IList_1_T_0;

		// Token: 0x04000C59 RID: 3161
		private static readonly IntPtr NativeMethodInfoPtr_Sort_Public_Static_Void_IList_1_T_IComparer_1_T_0;

		// Token: 0x04000C5A RID: 3162
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000CC RID: 204
		private sealed class MethodInfoStoreGeneric_Sort_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0<T>
		{
			// Token: 0x04000C5B RID: 3163
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MergeSort.NativeMethodInfoPtr_Sort_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0, Il2CppClassPointerStore<MergeSort>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CD RID: 205
		private sealed class MethodInfoStoreGeneric_Sort_Public_Static_Void_IList_1_T_0<T>
		{
			// Token: 0x04000C5C RID: 3164
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MergeSort.NativeMethodInfoPtr_Sort_Public_Static_Void_IList_1_T_0, Il2CppClassPointerStore<MergeSort>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000CE RID: 206
		private sealed class MethodInfoStoreGeneric_Sort_Public_Static_Void_IList_1_T_IComparer_1_T_0<T>
		{
			// Token: 0x04000C5D RID: 3165
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MergeSort.NativeMethodInfoPtr_Sort_Public_Static_Void_IList_1_T_IComparer_1_T_0, Il2CppClassPointerStore<MergeSort>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
