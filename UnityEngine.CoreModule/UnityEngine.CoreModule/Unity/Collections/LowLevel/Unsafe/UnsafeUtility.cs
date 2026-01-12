using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000095 RID: 149
	public static class UnsafeUtility : Object
	{
		// Token: 0x060002BD RID: 701 RVA: 0x0000AAA4 File Offset: 0x00008CA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 749344, RefRangeEnd = 749345, XrefRangeStart = 749342, XrefRangeEnd = 749344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void* Malloc(long size, int alignment, Allocator allocator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignment;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allocator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_Malloc_Public_Static_ptr_Void_Int64_Int32_Allocator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<void*>(intPtr3) : null;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000AB24 File Offset: 0x00008D24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 749347, RefRangeEnd = 749348, XrefRangeStart = 749345, XrefRangeEnd = 749347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Free(void* memory, Allocator allocator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allocator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_Free_Public_Static_Void_ptr_Void_Allocator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000AB84 File Offset: 0x00008D84
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 749350, RefRangeEnd = 749363, XrefRangeStart = 749348, XrefRangeEnd = 749350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MemCpy(void* destination, void* source, long size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_MemCpy_Public_Static_Void_ptr_Void_ptr_Void_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000ABFC File Offset: 0x00008DFC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 749365, RefRangeEnd = 749370, XrefRangeStart = 749363, XrefRangeEnd = 749365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MemCpyStride(void* destination, int destinationStride, void* source, int sourceStride, int elementSize, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destinationStride;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceStride;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementSize;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_MemCpyStride_Public_Static_Void_ptr_Void_Int32_ptr_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000ACAC File Offset: 0x00008EAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 749370, XrefRangeEnd = 749372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MemSet(void* destination, byte value, long size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_MemSet_Public_Static_Void_ptr_Void_Byte_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000AD1C File Offset: 0x00008F1C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 749374, RefRangeEnd = 749377, XrefRangeStart = 749372, XrefRangeEnd = 749374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MemClear(void* destination, long size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_MemClear_Public_Static_Void_ptr_Void_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000AD7C File Offset: 0x00008F7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 749379, RefRangeEnd = 749381, XrefRangeStart = 749377, XrefRangeEnd = 749379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SizeOf(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000ADD4 File Offset: 0x00008FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 749381, XrefRangeEnd = 749383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBlittable(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_IsBlittable_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000AE2C File Offset: 0x0000902C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 749383, XrefRangeEnd = 749384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBlittableValueType(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_IsBlittableValueType_Private_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000AE84 File Offset: 0x00009084
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 749403, RefRangeEnd = 749405, XrefRangeStart = 749384, XrefRangeEnd = 749403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetReasonForTypeNonBlittableImpl(Type t, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_GetReasonForTypeNonBlittableImpl_Private_Static_String_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000AEF0 File Offset: 0x000090F0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 749407, RefRangeEnd = 749411, XrefRangeStart = 749405, XrefRangeEnd = 749407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsArrayBlittable(Array arr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_IsArrayBlittable_Internal_Static_Boolean_Array_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000AF48 File Offset: 0x00009148
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 749414, RefRangeEnd = 749415, XrefRangeStart = 749411, XrefRangeEnd = 749414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetReasonForArrayNonBlittable(Array arr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.NativeMethodInfoPtr_GetReasonForArrayNonBlittable_Internal_Static_String_Array_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000AF9C File Offset: 0x0000919C
		[CallerCount(0)]
		public unsafe static int AlignOf<T>() where T : new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_AlignOf_Public_Static_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000AFE0 File Offset: 0x000091E0
		[CallerCount(0)]
		public unsafe static void CopyPtrToStructure<T>(void* ptr, out T output) where T : new()
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
			}
			ref IntPtr ptr3 = ref ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref output;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_CopyPtrToStructure_Public_Static_Void_ptr_Void_byref_T_0<T>.Pointer, 0, (void**)ptr2, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				output = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000B090 File Offset: 0x00009290
		[CallerCount(0)]
		public unsafe static void InternalCopyPtrToStructure<T>(void* ptr, out T output) where T : new()
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
			}
			ref IntPtr ptr3 = ref ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref output;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_InternalCopyPtrToStructure_Private_Static_Void_ptr_Void_byref_T_0<T>.Pointer, 0, (void**)ptr2, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				output = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000B140 File Offset: 0x00009340
		[CallerCount(0)]
		public unsafe static T ReadArrayElement<T>(void* source, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_ReadArrayElement_Public_Static_T_ptr_Void_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000B1A8 File Offset: 0x000093A8
		[CallerCount(0)]
		public unsafe static T ReadArrayElementWithStride<T>(void* source, int index, int stride)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stride;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_ReadArrayElementWithStride_Public_Static_T_ptr_Void_Int32_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000B224 File Offset: 0x00009424
		[CallerCount(0)]
		public unsafe static void WriteArrayElement<T>(void* destination, int index, T value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_WriteArrayElement_Public_Static_Void_ptr_Void_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000B2D8 File Offset: 0x000094D8
		[CallerCount(0)]
		public unsafe static void WriteArrayElementWithStride<T>(void* destination, int index, int stride, T value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stride;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_WriteArrayElementWithStride_Public_Static_Void_ptr_Void_Int32_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000B3A0 File Offset: 0x000095A0
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void* AddressOf<T>(ref T output) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(output);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_AddressOf_Public_Static_ptr_Void_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				output = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				IntPtr intPtr5 = intPtr2;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<void*>(intPtr5) : null;
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000B420 File Offset: 0x00009620
		[CallerCount(0)]
		public unsafe static int SizeOf<T>() where T : new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_SizeOf_Public_Static_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000B464 File Offset: 0x00009664
		[CallerCount(0)]
		public unsafe static int EnumToInt<T>(T enumValue) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = enumValue;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref enumValue;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_EnumToInt_Public_Static_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000B4FC File Offset: 0x000096FC
		[CallerCount(0)]
		public unsafe static void InternalEnumToInt<T>(ref T enumValue, ref int intValue)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(enumValue);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &intValue;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_InternalEnumToInt_Private_Static_Void_byref_T_byref_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			enumValue = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000B57C File Offset: 0x0000977C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 141888, RefRangeEnd = 141895, XrefRangeStart = 141888, XrefRangeEnd = 141895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EnumEquals<T>(T lhs, T rhs) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = lhs;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref lhs;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = rhs;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref rhs;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(UnsafeUtility.MethodInfoStoreGeneric_EnumEquals_Public_Static_Boolean_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000B668 File Offset: 0x00009868
		// Note: this type is marked as 'beforefieldinit'.
		static UnsafeUtility()
		{
			Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections.LowLevel.Unsafe", "UnsafeUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr);
			UnsafeUtility.NativeMethodInfoPtr_Malloc_Public_Static_ptr_Void_Int64_Int32_Allocator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663477);
			UnsafeUtility.NativeMethodInfoPtr_Free_Public_Static_Void_ptr_Void_Allocator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663478);
			UnsafeUtility.NativeMethodInfoPtr_MemCpy_Public_Static_Void_ptr_Void_ptr_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663479);
			UnsafeUtility.NativeMethodInfoPtr_MemCpyStride_Public_Static_Void_ptr_Void_Int32_ptr_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663480);
			UnsafeUtility.NativeMethodInfoPtr_MemSet_Public_Static_Void_ptr_Void_Byte_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663481);
			UnsafeUtility.NativeMethodInfoPtr_MemClear_Public_Static_Void_ptr_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663482);
			UnsafeUtility.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663483);
			UnsafeUtility.NativeMethodInfoPtr_IsBlittable_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663484);
			UnsafeUtility.NativeMethodInfoPtr_IsBlittableValueType_Private_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663485);
			UnsafeUtility.NativeMethodInfoPtr_GetReasonForTypeNonBlittableImpl_Private_Static_String_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663486);
			UnsafeUtility.NativeMethodInfoPtr_IsArrayBlittable_Internal_Static_Boolean_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663487);
			UnsafeUtility.NativeMethodInfoPtr_GetReasonForArrayNonBlittable_Internal_Static_String_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663488);
			UnsafeUtility.NativeMethodInfoPtr_AlignOf_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663489);
			UnsafeUtility.NativeMethodInfoPtr_CopyPtrToStructure_Public_Static_Void_ptr_Void_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663490);
			UnsafeUtility.NativeMethodInfoPtr_InternalCopyPtrToStructure_Private_Static_Void_ptr_Void_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663491);
			UnsafeUtility.NativeMethodInfoPtr_ReadArrayElement_Public_Static_T_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663492);
			UnsafeUtility.NativeMethodInfoPtr_ReadArrayElementWithStride_Public_Static_T_ptr_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663493);
			UnsafeUtility.NativeMethodInfoPtr_WriteArrayElement_Public_Static_Void_ptr_Void_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663494);
			UnsafeUtility.NativeMethodInfoPtr_WriteArrayElementWithStride_Public_Static_Void_ptr_Void_Int32_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663495);
			UnsafeUtility.NativeMethodInfoPtr_AddressOf_Public_Static_ptr_Void_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663496);
			UnsafeUtility.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663497);
			UnsafeUtility.NativeMethodInfoPtr_EnumToInt_Public_Static_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663498);
			UnsafeUtility.NativeMethodInfoPtr_InternalEnumToInt_Private_Static_Void_byref_T_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663499);
			UnsafeUtility.NativeMethodInfoPtr_EnumEquals_Public_Static_Boolean_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, 100663500);
			UnsafeUtility.GetFieldOffsetInStructDelegateField = IL2CPP.ResolveICall<UnsafeUtility.GetFieldOffsetInStructDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::GetFieldOffsetInStruct");
			UnsafeUtility.GetFieldOffsetInClassDelegateField = IL2CPP.ResolveICall<UnsafeUtility.GetFieldOffsetInClassDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::GetFieldOffsetInClass");
			UnsafeUtility.PinSystemArrayAndGetAddressDelegateField = IL2CPP.ResolveICall<UnsafeUtility.PinSystemArrayAndGetAddressDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::PinSystemArrayAndGetAddress");
			UnsafeUtility.PinSystemObjectAndGetAddressDelegateField = IL2CPP.ResolveICall<UnsafeUtility.PinSystemObjectAndGetAddressDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::PinSystemObjectAndGetAddress");
			UnsafeUtility.ReleaseGCObjectDelegateField = IL2CPP.ResolveICall<UnsafeUtility.ReleaseGCObjectDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::ReleaseGCObject");
			UnsafeUtility.CopyObjectAddressToPtrDelegateField = IL2CPP.ResolveICall<UnsafeUtility.CopyObjectAddressToPtrDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::CopyObjectAddressToPtr");
			UnsafeUtility.CheckForLeaksDelegateField = IL2CPP.ResolveICall<UnsafeUtility.CheckForLeaksDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::CheckForLeaks");
			UnsafeUtility.ForgiveLeaksDelegateField = IL2CPP.ResolveICall<UnsafeUtility.ForgiveLeaksDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::ForgiveLeaks");
			UnsafeUtility.GetLeakDetectionModeDelegateField = IL2CPP.ResolveICall<UnsafeUtility.GetLeakDetectionModeDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::GetLeakDetectionMode");
			UnsafeUtility.SetLeakDetectionModeDelegateField = IL2CPP.ResolveICall<UnsafeUtility.SetLeakDetectionModeDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::SetLeakDetectionMode");
			UnsafeUtility.LeakRecordDelegateField = IL2CPP.ResolveICall<UnsafeUtility.LeakRecordDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::LeakRecord");
			UnsafeUtility.LeakEraseDelegateField = IL2CPP.ResolveICall<UnsafeUtility.LeakEraseDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::LeakErase");
			UnsafeUtility.MallocTrackedDelegateField = IL2CPP.ResolveICall<UnsafeUtility.MallocTrackedDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::MallocTracked");
			UnsafeUtility.FreeTrackedDelegateField = IL2CPP.ResolveICall<UnsafeUtility.FreeTrackedDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::FreeTracked");
			UnsafeUtility.MemCpyReplicateDelegateField = IL2CPP.ResolveICall<UnsafeUtility.MemCpyReplicateDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::MemCpyReplicate");
			UnsafeUtility.MemMoveDelegateField = IL2CPP.ResolveICall<UnsafeUtility.MemMoveDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::MemMove");
			UnsafeUtility.MemCmpDelegateField = IL2CPP.ResolveICall<UnsafeUtility.MemCmpDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::MemCmp");
			UnsafeUtility.IsUnmanagedDelegateField = IL2CPP.ResolveICall<UnsafeUtility.IsUnmanagedDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::IsUnmanaged");
			UnsafeUtility.IsValidNativeContainerElementTypeDelegateField = IL2CPP.ResolveICall<UnsafeUtility.IsValidNativeContainerElementTypeDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::IsValidNativeContainerElementType");
			UnsafeUtility.LogErrorDelegateField = IL2CPP.ResolveICall<UnsafeUtility.LogErrorDelegate>("Unity.Collections.LowLevel.Unsafe.UnsafeUtility::LogError");
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000039F2 File Offset: 0x00001BF2
		public UnsafeUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000B9A4 File Offset: 0x00009BA4
		public static bool IsGenericListBlittable<T>() where T : struct
		{
			return UnsafeUtility.IsBlittable();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000B9BC File Offset: 0x00009BBC
		public static string GetReasonForGenericListNonBlittable<T>() where T : struct
		{
			Type typeFromHandle = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>());
			return UnsafeUtility.GetReasonForTypeNonBlittableImpl(typeFromHandle, typeFromHandle.Name);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000B9E8 File Offset: 0x00009BE8
		public static string GetReasonForTypeNonBlittable(Type t)
		{
			return UnsafeUtility.GetReasonForTypeNonBlittableImpl(t, t.Name);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000BA08 File Offset: 0x00009C08
		public static string GetReasonForValueTypeNonBlittable<T>() where T : struct
		{
			Type typeFromHandle = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>());
			return UnsafeUtility.GetReasonForTypeNonBlittableImpl(typeFromHandle, typeFromHandle.Name);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000386C File Offset: 0x00001A6C
		public static bool IsUnmanaged<T>()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000386C File Offset: 0x00001A6C
		public static bool IsValidNativeContainerElementType<T>()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000BA31 File Offset: 0x00009C31
		public static int GetFieldOffsetInStruct(FieldInfo field)
		{
			return UnsafeUtility.GetFieldOffsetInStructDelegateField(IL2CPP.Il2CppObjectBaseToPtr(field));
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000BA46 File Offset: 0x00009C46
		public static int GetFieldOffsetInClass(FieldInfo field)
		{
			return UnsafeUtility.GetFieldOffsetInClassDelegateField(IL2CPP.Il2CppObjectBaseToPtr(field));
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000BA5C File Offset: 0x00009C5C
		public static int GetFieldOffset(FieldInfo field)
		{
			bool isValueType = field.DeclaringType.IsValueType;
			int num;
			if (isValueType)
			{
				num = UnsafeUtility.GetFieldOffsetInStruct(field);
			}
			else
			{
				bool isClass = field.DeclaringType.IsClass;
				if (isClass)
				{
					num = UnsafeUtility.GetFieldOffsetInClass(field);
				}
				else
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000BAA0 File Offset: 0x00009CA0
		public unsafe static void* PinGCObjectAndGetAddress(Object target, out ulong gcHandle)
		{
			return UnsafeUtility.PinSystemObjectAndGetAddress(target, out gcHandle);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000BABC File Offset: 0x00009CBC
		public unsafe static void* PinGCArrayAndGetDataAddress(Array target, out ulong gcHandle)
		{
			return UnsafeUtility.PinSystemArrayAndGetAddress(target, out gcHandle);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000BAD8 File Offset: 0x00009CD8
		public unsafe static void* PinSystemArrayAndGetAddress(Object target, out ulong gcHandle)
		{
			IntPtr intPtr = UnsafeUtility.PinSystemArrayAndGetAddressDelegateField(IL2CPP.Il2CppObjectBaseToPtr(target), out gcHandle);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000BB14 File Offset: 0x00009D14
		public unsafe static void* PinSystemObjectAndGetAddress(Object target, out ulong gcHandle)
		{
			IntPtr intPtr = UnsafeUtility.PinSystemObjectAndGetAddressDelegateField(IL2CPP.Il2CppObjectBaseToPtr(target), out gcHandle);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000BB50 File Offset: 0x00009D50
		public static void ReleaseGCObject(ulong gcHandle)
		{
			UnsafeUtility.ReleaseGCObjectDelegateField(gcHandle);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000BB60 File Offset: 0x00009D60
		public unsafe static void CopyObjectAddressToPtr(Object target, void* dstPtr)
		{
			UnsafeUtility.CopyObjectAddressToPtrDelegateField(IL2CPP.Il2CppObjectBaseToPtr(target), IL2CPP.Il2CppObjectBaseToPtr(dstPtr));
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000BB80 File Offset: 0x00009D80
		public static bool IsBlittable<T>() where T : struct
		{
			return UnsafeUtility.IsBlittable(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>()));
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000BBA1 File Offset: 0x00009DA1
		public static int CheckForLeaks()
		{
			return UnsafeUtility.CheckForLeaksDelegateField();
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000BBAD File Offset: 0x00009DAD
		public static int ForgiveLeaks()
		{
			return UnsafeUtility.ForgiveLeaksDelegateField();
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000BBB9 File Offset: 0x00009DB9
		public static NativeLeakDetectionMode GetLeakDetectionMode()
		{
			return UnsafeUtility.GetLeakDetectionModeDelegateField();
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000BBC5 File Offset: 0x00009DC5
		public static void SetLeakDetectionMode(NativeLeakDetectionMode value)
		{
			UnsafeUtility.SetLeakDetectionModeDelegateField(value);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000BBD5 File Offset: 0x00009DD5
		public static int LeakRecord(IntPtr handle, LeakCategory category, int callstacksToSkip)
		{
			return UnsafeUtility.LeakRecordDelegateField(handle, category, callstacksToSkip);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000BBED File Offset: 0x00009DED
		public static int LeakErase(IntPtr handle, LeakCategory category)
		{
			return UnsafeUtility.LeakEraseDelegateField(handle, category);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000BC04 File Offset: 0x00009E04
		public unsafe static void* MallocTracked(long size, int alignment, Allocator allocator, int callstacksToSkip)
		{
			IntPtr intPtr = UnsafeUtility.MallocTrackedDelegateField(size, alignment, allocator, callstacksToSkip);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000BC43 File Offset: 0x00009E43
		public unsafe static void FreeTracked(void* memory, Allocator allocator)
		{
			UnsafeUtility.FreeTrackedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(memory), allocator);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000BC5C File Offset: 0x00009E5C
		public static bool IsValidAllocator(Allocator allocator)
		{
			return allocator > Allocator.None;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000BC72 File Offset: 0x00009E72
		public unsafe static void MemCpyReplicate(void* destination, void* source, int size, int count)
		{
			UnsafeUtility.MemCpyReplicateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(destination), IL2CPP.Il2CppObjectBaseToPtr(source), size, count);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000BC98 File Offset: 0x00009E98
		public unsafe static void MemMove(void* destination, void* source, long size)
		{
			UnsafeUtility.MemMoveDelegateField(IL2CPP.Il2CppObjectBaseToPtr(destination), IL2CPP.Il2CppObjectBaseToPtr(source), size);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000BCBA File Offset: 0x00009EBA
		public unsafe static int MemCmp(void* ptr1, void* ptr2, long size)
		{
			return UnsafeUtility.MemCmpDelegateField(IL2CPP.Il2CppObjectBaseToPtr(ptr1), IL2CPP.Il2CppObjectBaseToPtr(ptr2), size);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000BCDC File Offset: 0x00009EDC
		public static bool IsUnmanaged(Type type)
		{
			return UnsafeUtility.IsUnmanagedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(type));
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000BCF1 File Offset: 0x00009EF1
		public static bool IsValidNativeContainerElementType(Type type)
		{
			return UnsafeUtility.IsValidNativeContainerElementTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(type));
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000BD06 File Offset: 0x00009F06
		public static void LogError(string msg, string filename, int linenumber)
		{
			UnsafeUtility.LogErrorDelegateField(IL2CPP.ManagedStringToIl2Cpp(msg), IL2CPP.ManagedStringToIl2Cpp(filename), linenumber);
		}

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_Malloc_Public_Static_ptr_Void_Int64_Int32_Allocator_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_Free_Public_Static_Void_ptr_Void_Allocator_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_MemCpy_Public_Static_Void_ptr_Void_ptr_Void_Int64_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_MemCpyStride_Public_Static_Void_ptr_Void_Int32_ptr_Void_Int32_Int32_Int32_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_MemSet_Public_Static_Void_ptr_Void_Byte_Int64_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_MemClear_Public_Static_Void_ptr_Void_Int64_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_SizeOf_Public_Static_Int32_Type_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_IsBlittable_Public_Static_Boolean_Type_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_IsBlittableValueType_Private_Static_Boolean_Type_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_GetReasonForTypeNonBlittableImpl_Private_Static_String_Type_String_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_IsArrayBlittable_Internal_Static_Boolean_Array_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_GetReasonForArrayNonBlittable_Internal_Static_String_Array_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_AlignOf_Public_Static_Int32_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_CopyPtrToStructure_Public_Static_Void_ptr_Void_byref_T_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_InternalCopyPtrToStructure_Private_Static_Void_ptr_Void_byref_T_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_ReadArrayElement_Public_Static_T_ptr_Void_Int32_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_ReadArrayElementWithStride_Public_Static_T_ptr_Void_Int32_Int32_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_WriteArrayElement_Public_Static_Void_ptr_Void_Int32_T_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_WriteArrayElementWithStride_Public_Static_Void_ptr_Void_Int32_Int32_T_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_AddressOf_Public_Static_ptr_Void_byref_T_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_SizeOf_Public_Static_Int32_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr_EnumToInt_Public_Static_Int32_T_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_InternalEnumToInt_Private_Static_Void_byref_T_byref_Int32_0;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_EnumEquals_Public_Static_Boolean_T_T_0;

		// Token: 0x040001DD RID: 477
		private static readonly UnsafeUtility.GetFieldOffsetInStructDelegate GetFieldOffsetInStructDelegateField;

		// Token: 0x040001DE RID: 478
		private static readonly UnsafeUtility.GetFieldOffsetInClassDelegate GetFieldOffsetInClassDelegateField;

		// Token: 0x040001DF RID: 479
		private static readonly UnsafeUtility.PinSystemArrayAndGetAddressDelegate PinSystemArrayAndGetAddressDelegateField;

		// Token: 0x040001E0 RID: 480
		private static readonly UnsafeUtility.PinSystemObjectAndGetAddressDelegate PinSystemObjectAndGetAddressDelegateField;

		// Token: 0x040001E1 RID: 481
		private static readonly UnsafeUtility.ReleaseGCObjectDelegate ReleaseGCObjectDelegateField;

		// Token: 0x040001E2 RID: 482
		private static readonly UnsafeUtility.CopyObjectAddressToPtrDelegate CopyObjectAddressToPtrDelegateField;

		// Token: 0x040001E3 RID: 483
		private static readonly UnsafeUtility.CheckForLeaksDelegate CheckForLeaksDelegateField;

		// Token: 0x040001E4 RID: 484
		private static readonly UnsafeUtility.ForgiveLeaksDelegate ForgiveLeaksDelegateField;

		// Token: 0x040001E5 RID: 485
		private static readonly UnsafeUtility.GetLeakDetectionModeDelegate GetLeakDetectionModeDelegateField;

		// Token: 0x040001E6 RID: 486
		private static readonly UnsafeUtility.SetLeakDetectionModeDelegate SetLeakDetectionModeDelegateField;

		// Token: 0x040001E7 RID: 487
		private static readonly UnsafeUtility.LeakRecordDelegate LeakRecordDelegateField;

		// Token: 0x040001E8 RID: 488
		private static readonly UnsafeUtility.LeakEraseDelegate LeakEraseDelegateField;

		// Token: 0x040001E9 RID: 489
		private static readonly UnsafeUtility.MallocTrackedDelegate MallocTrackedDelegateField;

		// Token: 0x040001EA RID: 490
		private static readonly UnsafeUtility.FreeTrackedDelegate FreeTrackedDelegateField;

		// Token: 0x040001EB RID: 491
		private static readonly UnsafeUtility.MemCpyReplicateDelegate MemCpyReplicateDelegateField;

		// Token: 0x040001EC RID: 492
		private static readonly UnsafeUtility.MemMoveDelegate MemMoveDelegateField;

		// Token: 0x040001ED RID: 493
		private static readonly UnsafeUtility.MemCmpDelegate MemCmpDelegateField;

		// Token: 0x040001EE RID: 494
		private static readonly UnsafeUtility.IsUnmanagedDelegate IsUnmanagedDelegateField;

		// Token: 0x040001EF RID: 495
		private static readonly UnsafeUtility.IsValidNativeContainerElementTypeDelegate IsValidNativeContainerElementTypeDelegateField;

		// Token: 0x040001F0 RID: 496
		private static readonly UnsafeUtility.LogErrorDelegate LogErrorDelegateField;

		// Token: 0x02000096 RID: 150
		public sealed class AlignOfHelper<T> : ValueType where T : new()
		{
			// Token: 0x060002F6 RID: 758 RVA: 0x0000BD28 File Offset: 0x00009F28
			// Note: this type is marked as 'beforefieldinit'.
			static AlignOfHelper()
			{
				Il2CppClassPointerStore<UnsafeUtility.AlignOfHelper<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr, "AlignOfHelper`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnsafeUtility.AlignOfHelper<T>>.NativeClassPtr);
				UnsafeUtility.AlignOfHelper<T>.NativeFieldInfoPtr_dummy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnsafeUtility.AlignOfHelper<T>>.NativeClassPtr, "dummy");
				UnsafeUtility.AlignOfHelper<T>.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnsafeUtility.AlignOfHelper<T>>.NativeClassPtr, "data");
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x00004B12 File Offset: 0x00002D12
			public AlignOfHelper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002F8 RID: 760 RVA: 0x0000BDB6 File Offset: 0x00009FB6
			public AlignOfHelper()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnsafeUtility.AlignOfHelper<T>>.NativeClassPtr))
			{
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000BDC8 File Offset: 0x00009FC8
			// (set) Token: 0x060002FA RID: 762 RVA: 0x0000BDF0 File Offset: 0x00009FF0
			public unsafe byte dummy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnsafeUtility.AlignOfHelper<T>.NativeFieldInfoPtr_dummy);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnsafeUtility.AlignOfHelper<T>.NativeFieldInfoPtr_dummy)) = value;
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x060002FB RID: 763 RVA: 0x0000BE14 File Offset: 0x0000A014
			// (set) Token: 0x060002FC RID: 764 RVA: 0x0000BE40 File Offset: 0x0000A040
			public unsafe T data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnsafeUtility.AlignOfHelper<T>.NativeFieldInfoPtr_data);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnsafeUtility.AlignOfHelper<T>.NativeFieldInfoPtr_data);
					Type typeFromHandle = typeof(T);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x040001F1 RID: 497
			private static readonly IntPtr NativeFieldInfoPtr_dummy;

			// Token: 0x040001F2 RID: 498
			private static readonly IntPtr NativeFieldInfoPtr_data;
		}

		// Token: 0x02000097 RID: 151
		private sealed class MethodInfoStoreGeneric_AlignOf_Public_Static_Int32_0<T>
		{
			// Token: 0x040001F3 RID: 499
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_AlignOf_Public_Static_Int32_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000098 RID: 152
		private sealed class MethodInfoStoreGeneric_CopyPtrToStructure_Public_Static_Void_ptr_Void_byref_T_0<T>
		{
			// Token: 0x040001F4 RID: 500
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_CopyPtrToStructure_Public_Static_Void_ptr_Void_byref_T_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_InternalCopyPtrToStructure_Private_Static_Void_ptr_Void_byref_T_0<T>
		{
			// Token: 0x040001F5 RID: 501
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_InternalCopyPtrToStructure_Private_Static_Void_ptr_Void_byref_T_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009A RID: 154
		private sealed class MethodInfoStoreGeneric_ReadArrayElement_Public_Static_T_ptr_Void_Int32_0<T>
		{
			// Token: 0x040001F6 RID: 502
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_ReadArrayElement_Public_Static_T_ptr_Void_Int32_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009B RID: 155
		private sealed class MethodInfoStoreGeneric_ReadArrayElementWithStride_Public_Static_T_ptr_Void_Int32_Int32_0<T>
		{
			// Token: 0x040001F7 RID: 503
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_ReadArrayElementWithStride_Public_Static_T_ptr_Void_Int32_Int32_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009C RID: 156
		private sealed class MethodInfoStoreGeneric_WriteArrayElement_Public_Static_Void_ptr_Void_Int32_T_0<T>
		{
			// Token: 0x040001F8 RID: 504
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_WriteArrayElement_Public_Static_Void_ptr_Void_Int32_T_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009D RID: 157
		private sealed class MethodInfoStoreGeneric_WriteArrayElementWithStride_Public_Static_Void_ptr_Void_Int32_Int32_T_0<T>
		{
			// Token: 0x040001F9 RID: 505
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_WriteArrayElementWithStride_Public_Static_Void_ptr_Void_Int32_Int32_T_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009E RID: 158
		private sealed class MethodInfoStoreGeneric_AddressOf_Public_Static_ptr_Void_byref_T_0<T>
		{
			// Token: 0x040001FA RID: 506
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_AddressOf_Public_Static_ptr_Void_byref_T_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009F RID: 159
		private sealed class MethodInfoStoreGeneric_SizeOf_Public_Static_Int32_0<T>
		{
			// Token: 0x040001FB RID: 507
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A0 RID: 160
		private sealed class MethodInfoStoreGeneric_EnumToInt_Public_Static_Int32_T_0<T>
		{
			// Token: 0x040001FC RID: 508
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_EnumToInt_Public_Static_Int32_T_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A1 RID: 161
		private sealed class MethodInfoStoreGeneric_InternalEnumToInt_Private_Static_Void_byref_T_byref_Int32_0<T>
		{
			// Token: 0x040001FD RID: 509
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_InternalEnumToInt_Private_Static_Void_byref_T_byref_Int32_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A2 RID: 162
		private sealed class MethodInfoStoreGeneric_EnumEquals_Public_Static_Boolean_T_T_0<T>
		{
			// Token: 0x040001FE RID: 510
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UnsafeUtility.NativeMethodInfoPtr_EnumEquals_Public_Static_Boolean_T_T_0, Il2CppClassPointerStore<UnsafeUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A3 RID: 163
		// (Invoke) Token: 0x0600030A RID: 778
		private delegate int GetFieldOffsetInStructDelegate(IntPtr field);

		// Token: 0x020000A4 RID: 164
		// (Invoke) Token: 0x0600030C RID: 780
		private delegate int GetFieldOffsetInClassDelegate(IntPtr field);

		// Token: 0x020000A5 RID: 165
		// (Invoke) Token: 0x0600030E RID: 782
		private delegate IntPtr PinSystemArrayAndGetAddressDelegate(IntPtr target, [Out] IntPtr gcHandle);

		// Token: 0x020000A6 RID: 166
		// (Invoke) Token: 0x06000310 RID: 784
		private delegate IntPtr PinSystemObjectAndGetAddressDelegate(IntPtr target, [Out] IntPtr gcHandle);

		// Token: 0x020000A7 RID: 167
		// (Invoke) Token: 0x06000312 RID: 786
		private delegate void ReleaseGCObjectDelegate(ulong gcHandle);

		// Token: 0x020000A8 RID: 168
		// (Invoke) Token: 0x06000314 RID: 788
		private delegate void CopyObjectAddressToPtrDelegate(IntPtr target, IntPtr dstPtr);

		// Token: 0x020000A9 RID: 169
		// (Invoke) Token: 0x06000316 RID: 790
		private delegate int CheckForLeaksDelegate();

		// Token: 0x020000AA RID: 170
		// (Invoke) Token: 0x06000318 RID: 792
		private delegate int ForgiveLeaksDelegate();

		// Token: 0x020000AB RID: 171
		// (Invoke) Token: 0x0600031A RID: 794
		private delegate NativeLeakDetectionMode GetLeakDetectionModeDelegate();

		// Token: 0x020000AC RID: 172
		// (Invoke) Token: 0x0600031C RID: 796
		private delegate void SetLeakDetectionModeDelegate(NativeLeakDetectionMode value);

		// Token: 0x020000AD RID: 173
		// (Invoke) Token: 0x0600031E RID: 798
		private delegate int LeakRecordDelegate(IntPtr handle, LeakCategory category, int callstacksToSkip);

		// Token: 0x020000AE RID: 174
		// (Invoke) Token: 0x06000320 RID: 800
		private delegate int LeakEraseDelegate(IntPtr handle, LeakCategory category);

		// Token: 0x020000AF RID: 175
		// (Invoke) Token: 0x06000322 RID: 802
		private delegate IntPtr MallocTrackedDelegate(long size, int alignment, Allocator allocator, int callstacksToSkip);

		// Token: 0x020000B0 RID: 176
		// (Invoke) Token: 0x06000324 RID: 804
		private delegate void FreeTrackedDelegate(IntPtr memory, Allocator allocator);

		// Token: 0x020000B1 RID: 177
		// (Invoke) Token: 0x06000326 RID: 806
		private delegate void MemCpyReplicateDelegate(IntPtr destination, IntPtr source, int size, int count);

		// Token: 0x020000B2 RID: 178
		// (Invoke) Token: 0x06000328 RID: 808
		private delegate void MemMoveDelegate(IntPtr destination, IntPtr source, long size);

		// Token: 0x020000B3 RID: 179
		// (Invoke) Token: 0x0600032A RID: 810
		private delegate int MemCmpDelegate(IntPtr ptr1, IntPtr ptr2, long size);

		// Token: 0x020000B4 RID: 180
		// (Invoke) Token: 0x0600032C RID: 812
		private delegate bool IsUnmanagedDelegate(IntPtr type);

		// Token: 0x020000B5 RID: 181
		// (Invoke) Token: 0x0600032E RID: 814
		private delegate bool IsValidNativeContainerElementTypeDelegate(IntPtr type);

		// Token: 0x020000B6 RID: 182
		// (Invoke) Token: 0x06000330 RID: 816
		private delegate void LogErrorDelegate(IntPtr msg, IntPtr filename, int linenumber);
	}
}
