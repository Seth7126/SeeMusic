using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Collections;
using UnityEngine.Jobs;

namespace UnityEngine.Rendering
{
	// Token: 0x02000134 RID: 308
	public static class ArrayExtensions : Object
	{
		// Token: 0x06000EE0 RID: 3808 RVA: 0x00047A58 File Offset: 0x00045C58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 934211, RefRangeEnd = 934212, XrefRangeStart = 934209, XrefRangeEnd = 934211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResizeArray<T>(this NativeArray<T> array, int capacity) where T : new()
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(array);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ArrayExtensions.MethodInfoStoreGeneric_ResizeArray_Public_Static_Void_byref_NativeArray_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			array = ((intPtr4 == 0) ? null : new NativeArray(intPtr4));
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00047AD8 File Offset: 0x00045CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 934212, XrefRangeEnd = 934219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResizeArray(this TransformAccessArray array, int capacity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &array;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayExtensions.NativeMethodInfoPtr_ResizeArray_Public_Static_Void_byref_TransformAccessArray_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00047B34 File Offset: 0x00045D34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 934224, RefRangeEnd = 934227, XrefRangeStart = 934219, XrefRangeEnd = 934224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResizeArray<T>(ref Il2CppArrayBase<T> array, int capacity)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(array);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ArrayExtensions.MethodInfoStoreGeneric_ResizeArray_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			array = ((intPtr4 == 0) ? null : new Il2CppArrayBase(intPtr4));
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00047BB4 File Offset: 0x00045DB4
		// Note: this type is marked as 'beforefieldinit'.
		static ArrayExtensions()
		{
			Il2CppClassPointerStore<ArrayExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ArrayExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArrayExtensions>.NativeClassPtr);
			ArrayExtensions.NativeMethodInfoPtr_ResizeArray_Public_Static_Void_byref_NativeArray_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayExtensions>.NativeClassPtr, 100664810);
			ArrayExtensions.NativeMethodInfoPtr_ResizeArray_Public_Static_Void_byref_TransformAccessArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayExtensions>.NativeClassPtr, 100664811);
			ArrayExtensions.NativeMethodInfoPtr_ResizeArray_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayExtensions>.NativeClassPtr, 100664812);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ArrayExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeMethodInfoPtr_ResizeArray_Public_Static_Void_byref_NativeArray_1_T_Int32_0;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeMethodInfoPtr_ResizeArray_Public_Static_Void_byref_TransformAccessArray_Int32_0;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeMethodInfoPtr_ResizeArray_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x02000135 RID: 309
		private sealed class MethodInfoStoreGeneric_ResizeArray_Public_Static_Void_byref_NativeArray_1_T_Int32_0<T>
		{
			// Token: 0x04000AEA RID: 2794
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ArrayExtensions.NativeMethodInfoPtr_ResizeArray_Public_Static_Void_byref_NativeArray_1_T_Int32_0, Il2CppClassPointerStore<ArrayExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000136 RID: 310
		private sealed class MethodInfoStoreGeneric_ResizeArray_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0<T>
		{
			// Token: 0x04000AEB RID: 2795
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ArrayExtensions.NativeMethodInfoPtr_ResizeArray_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0, Il2CppClassPointerStore<ArrayExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
