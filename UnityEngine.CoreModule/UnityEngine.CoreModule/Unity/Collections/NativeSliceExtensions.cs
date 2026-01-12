using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Unity.Collections
{
	// Token: 0x02000079 RID: 121
	public static class NativeSliceExtensions : Object
	{
		// Token: 0x06000256 RID: 598 RVA: 0x00008E28 File Offset: 0x00007028
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 749088, RefRangeEnd = 749095, XrefRangeStart = 749087, XrefRangeEnd = 749088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NativeSlice<T> Slice<T>(this NativeArray<T> thisArray, int start, int length) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(thisArray));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeSliceExtensions.MethodInfoStoreGeneric_Slice_Public_Static_NativeSlice_1_T_NativeArray_1_T_Int32_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeSlice<T>(intPtr);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00008EA8 File Offset: 0x000070A8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 749096, RefRangeEnd = 749103, XrefRangeStart = 749095, XrefRangeEnd = 749096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NativeSlice<T> Slice<T>(this NativeSlice<T> thisSlice, int start, int length) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(thisSlice));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeSliceExtensions.MethodInfoStoreGeneric_Slice_Public_Static_NativeSlice_1_T_NativeSlice_1_T_Int32_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeSlice<T>(intPtr);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00008F28 File Offset: 0x00007128
		// Note: this type is marked as 'beforefieldinit'.
		static NativeSliceExtensions()
		{
			Il2CppClassPointerStore<NativeSliceExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "NativeSliceExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeSliceExtensions>.NativeClassPtr);
			NativeSliceExtensions.NativeMethodInfoPtr_Slice_Public_Static_NativeSlice_1_T_NativeArray_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeSliceExtensions>.NativeClassPtr, 100663435);
			NativeSliceExtensions.NativeMethodInfoPtr_Slice_Public_Static_NativeSlice_1_T_NativeSlice_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeSliceExtensions>.NativeClassPtr, 100663436);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x000039F2 File Offset: 0x00001BF2
		public NativeSliceExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_Slice_Public_Static_NativeSlice_1_T_NativeArray_1_T_Int32_Int32_0;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeMethodInfoPtr_Slice_Public_Static_NativeSlice_1_T_NativeSlice_1_T_Int32_Int32_0;

		// Token: 0x0200007A RID: 122
		private sealed class MethodInfoStoreGeneric_Slice_Public_Static_NativeSlice_1_T_NativeArray_1_T_Int32_Int32_0<T>
		{
			// Token: 0x0400018E RID: 398
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(NativeSliceExtensions.NativeMethodInfoPtr_Slice_Public_Static_NativeSlice_1_T_NativeArray_1_T_Int32_Int32_0, Il2CppClassPointerStore<NativeSliceExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200007B RID: 123
		private sealed class MethodInfoStoreGeneric_Slice_Public_Static_NativeSlice_1_T_NativeSlice_1_T_Int32_Int32_0<T>
		{
			// Token: 0x0400018F RID: 399
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(NativeSliceExtensions.NativeMethodInfoPtr_Slice_Public_Static_NativeSlice_1_T_NativeSlice_1_T_Int32_Int32_0, Il2CppClassPointerStore<NativeSliceExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
