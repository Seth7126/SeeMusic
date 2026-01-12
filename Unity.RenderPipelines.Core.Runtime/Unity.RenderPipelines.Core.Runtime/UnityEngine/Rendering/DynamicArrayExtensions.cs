using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering
{
	// Token: 0x020000A1 RID: 161
	public static class DynamicArrayExtensions : Object
	{
		// Token: 0x060007F7 RID: 2039 RVA: 0x000263F0 File Offset: 0x000245F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928624, XrefRangeEnd = 928633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Partition<T>(Il2CppArrayBase<T> data, int left, int right) where T : new()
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicArrayExtensions.MethodInfoStoreGeneric_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00026470 File Offset: 0x00024670
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928484, RefRangeEnd = 928485, XrefRangeStart = 928484, XrefRangeEnd = 928485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void QuickSort<T>(Il2CppArrayBase<T> data, int left, int right) where T : new()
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicArrayExtensions.MethodInfoStoreGeneric_QuickSort_Private_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x000264E0 File Offset: 0x000246E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928633, XrefRangeEnd = 928634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void QuickSort<T>(this DynamicArray<T> array) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicArrayExtensions.MethodInfoStoreGeneric_QuickSort_Public_Static_Void_DynamicArray_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0002652C File Offset: 0x0002472C
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicArrayExtensions()
		{
			Il2CppClassPointerStore<DynamicArrayExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DynamicArrayExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicArrayExtensions>.NativeClassPtr);
			DynamicArrayExtensions.NativeMethodInfoPtr_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicArrayExtensions>.NativeClassPtr, 100664072);
			DynamicArrayExtensions.NativeMethodInfoPtr_QuickSort_Private_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicArrayExtensions>.NativeClassPtr, 100664073);
			DynamicArrayExtensions.NativeMethodInfoPtr_QuickSort_Public_Static_Void_DynamicArray_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicArrayExtensions>.NativeClassPtr, 100664074);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DynamicArrayExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040005B5 RID: 1461
		private static readonly IntPtr NativeMethodInfoPtr_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_0;

		// Token: 0x040005B6 RID: 1462
		private static readonly IntPtr NativeMethodInfoPtr_QuickSort_Private_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_0;

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeMethodInfoPtr_QuickSort_Public_Static_Void_DynamicArray_1_T_0;

		// Token: 0x020000A2 RID: 162
		private sealed class MethodInfoStoreGeneric_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_0<T>
		{
			// Token: 0x040005B8 RID: 1464
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DynamicArrayExtensions.NativeMethodInfoPtr_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_0, Il2CppClassPointerStore<DynamicArrayExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A3 RID: 163
		private sealed class MethodInfoStoreGeneric_QuickSort_Private_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_0<T>
		{
			// Token: 0x040005B9 RID: 1465
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DynamicArrayExtensions.NativeMethodInfoPtr_QuickSort_Private_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_0, Il2CppClassPointerStore<DynamicArrayExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A4 RID: 164
		private sealed class MethodInfoStoreGeneric_QuickSort_Public_Static_Void_DynamicArray_1_T_0<T>
		{
			// Token: 0x040005BA RID: 1466
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DynamicArrayExtensions.NativeMethodInfoPtr_QuickSort_Public_Static_Void_DynamicArray_1_T_0, Il2CppClassPointerStore<DynamicArrayExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
