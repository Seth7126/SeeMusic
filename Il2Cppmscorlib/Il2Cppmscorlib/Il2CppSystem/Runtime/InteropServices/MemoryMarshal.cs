using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200051A RID: 1306
	public static class MemoryMarshal : Object
	{
		// Token: 0x0600412C RID: 16684 RVA: 0x00162258 File Offset: 0x00160458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334102, XrefRangeEnd = 1334105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Span<byte> AsBytes<T>(Span<T> span) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryMarshal.MethodInfoStoreGeneric_AsBytes_Public_Static_Span_1_Byte_Span_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Span<byte>(intPtr);
			}
		}

		// Token: 0x0600412D RID: 16685 RVA: 0x001622B0 File Offset: 0x001604B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334105, XrefRangeEnd = 1334108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<byte> AsBytes<T>(ReadOnlySpan<T> span) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryMarshal.MethodInfoStoreGeneric_AsBytes_Public_Static_ReadOnlySpan_1_Byte_ReadOnlySpan_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<byte>(intPtr);
			}
		}

		// Token: 0x0600412E RID: 16686 RVA: 0x00162308 File Offset: 0x00160508
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Memory<T> AsMemory<T>(ReadOnlyMemory<T> memory)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(memory));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryMarshal.MethodInfoStoreGeneric_AsMemory_Public_Static_Memory_1_T_ReadOnlyMemory_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Memory<T>(intPtr);
			}
		}

		// Token: 0x0600412F RID: 16687 RVA: 0x00162360 File Offset: 0x00160560
		[CallerCount(88)]
		[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref T GetReference<T>(Span<T> span)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryMarshal.MethodInfoStoreGeneric_GetReference_Public_Static_byref_T_Span_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
			}
		}

		// Token: 0x06004130 RID: 16688 RVA: 0x001623C4 File Offset: 0x001605C4
		[CallerCount(88)]
		[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref T GetReference<T>(ReadOnlySpan<T> span)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryMarshal.MethodInfoStoreGeneric_GetReference_Public_Static_byref_T_ReadOnlySpan_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
			}
		}

		// Token: 0x06004131 RID: 16689 RVA: 0x00162428 File Offset: 0x00160628
		[CallerCount(0)]
		public unsafe static ref T GetNonNullPinnableReference<T>(Span<T> span)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryMarshal.MethodInfoStoreGeneric_GetNonNullPinnableReference_Internal_Static_byref_T_Span_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
			}
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x0016248C File Offset: 0x0016068C
		[CallerCount(0)]
		public unsafe static ref T GetNonNullPinnableReference<T>(ReadOnlySpan<T> span)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryMarshal.MethodInfoStoreGeneric_GetNonNullPinnableReference_Internal_Static_byref_T_ReadOnlySpan_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
			}
		}

		// Token: 0x06004133 RID: 16691 RVA: 0x001624F0 File Offset: 0x001606F0
		[CallerCount(0)]
		public unsafe static ReadOnlySpan<T> CreateReadOnlySpan<T>(ref T reference, int length)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(reference);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MemoryMarshal.MethodInfoStoreGeneric_CreateReadOnlySpan_Public_Static_ReadOnlySpan_1_T_byref_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			reference = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			return new ReadOnlySpan<T>(intPtr2);
		}

		// Token: 0x06004134 RID: 16692 RVA: 0x00162578 File Offset: 0x00160778
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1334113, RefRangeEnd = 1334121, XrefRangeStart = 1334108, XrefRangeEnd = 1334113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetArray<T>(ReadOnlyMemory<T> memory, out ArraySegment<T> segment)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(memory));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MemoryMarshal.MethodInfoStoreGeneric_TryGetArray_Public_Static_Boolean_ReadOnlyMemory_1_T_byref_ArraySegment_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			segment = ((intPtr4 == 0) ? null : new ArraySegment(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06004135 RID: 16693 RVA: 0x00162604 File Offset: 0x00160804
		// Note: this type is marked as 'beforefieldinit'.
		static MemoryMarshal()
		{
			Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "MemoryMarshal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr);
			MemoryMarshal.NativeMethodInfoPtr_AsBytes_Public_Static_Span_1_Byte_Span_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr, 100671998);
			MemoryMarshal.NativeMethodInfoPtr_AsBytes_Public_Static_ReadOnlySpan_1_Byte_ReadOnlySpan_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr, 100671999);
			MemoryMarshal.NativeMethodInfoPtr_AsMemory_Public_Static_Memory_1_T_ReadOnlyMemory_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr, 100672000);
			MemoryMarshal.NativeMethodInfoPtr_GetReference_Public_Static_byref_T_Span_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr, 100672001);
			MemoryMarshal.NativeMethodInfoPtr_GetReference_Public_Static_byref_T_ReadOnlySpan_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr, 100672002);
			MemoryMarshal.NativeMethodInfoPtr_GetNonNullPinnableReference_Internal_Static_byref_T_Span_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr, 100672003);
			MemoryMarshal.NativeMethodInfoPtr_GetNonNullPinnableReference_Internal_Static_byref_T_ReadOnlySpan_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr, 100672004);
			MemoryMarshal.NativeMethodInfoPtr_CreateReadOnlySpan_Public_Static_ReadOnlySpan_1_T_byref_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr, 100672005);
			MemoryMarshal.NativeMethodInfoPtr_TryGetArray_Public_Static_Boolean_ReadOnlyMemory_1_T_byref_ArraySegment_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr, 100672006);
		}

		// Token: 0x06004136 RID: 16694 RVA: 0x0000215C File Offset: 0x0000035C
		public MemoryMarshal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400368A RID: 13962
		private static readonly IntPtr NativeMethodInfoPtr_AsBytes_Public_Static_Span_1_Byte_Span_1_T_0;

		// Token: 0x0400368B RID: 13963
		private static readonly IntPtr NativeMethodInfoPtr_AsBytes_Public_Static_ReadOnlySpan_1_Byte_ReadOnlySpan_1_T_0;

		// Token: 0x0400368C RID: 13964
		private static readonly IntPtr NativeMethodInfoPtr_AsMemory_Public_Static_Memory_1_T_ReadOnlyMemory_1_T_0;

		// Token: 0x0400368D RID: 13965
		private static readonly IntPtr NativeMethodInfoPtr_GetReference_Public_Static_byref_T_Span_1_T_0;

		// Token: 0x0400368E RID: 13966
		private static readonly IntPtr NativeMethodInfoPtr_GetReference_Public_Static_byref_T_ReadOnlySpan_1_T_0;

		// Token: 0x0400368F RID: 13967
		private static readonly IntPtr NativeMethodInfoPtr_GetNonNullPinnableReference_Internal_Static_byref_T_Span_1_T_0;

		// Token: 0x04003690 RID: 13968
		private static readonly IntPtr NativeMethodInfoPtr_GetNonNullPinnableReference_Internal_Static_byref_T_ReadOnlySpan_1_T_0;

		// Token: 0x04003691 RID: 13969
		private static readonly IntPtr NativeMethodInfoPtr_CreateReadOnlySpan_Public_Static_ReadOnlySpan_1_T_byref_T_Int32_0;

		// Token: 0x04003692 RID: 13970
		private static readonly IntPtr NativeMethodInfoPtr_TryGetArray_Public_Static_Boolean_ReadOnlyMemory_1_T_byref_ArraySegment_1_T_0;

		// Token: 0x0200051B RID: 1307
		private sealed class MethodInfoStoreGeneric_AsBytes_Public_Static_Span_1_Byte_Span_1_T_0<T>
		{
			// Token: 0x04003693 RID: 13971
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryMarshal.NativeMethodInfoPtr_AsBytes_Public_Static_Span_1_Byte_Span_1_T_0, Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200051C RID: 1308
		private sealed class MethodInfoStoreGeneric_AsBytes_Public_Static_ReadOnlySpan_1_Byte_ReadOnlySpan_1_T_0<T>
		{
			// Token: 0x04003694 RID: 13972
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryMarshal.NativeMethodInfoPtr_AsBytes_Public_Static_ReadOnlySpan_1_Byte_ReadOnlySpan_1_T_0, Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200051D RID: 1309
		private sealed class MethodInfoStoreGeneric_AsMemory_Public_Static_Memory_1_T_ReadOnlyMemory_1_T_0<T>
		{
			// Token: 0x04003695 RID: 13973
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryMarshal.NativeMethodInfoPtr_AsMemory_Public_Static_Memory_1_T_ReadOnlyMemory_1_T_0, Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200051E RID: 1310
		private sealed class MethodInfoStoreGeneric_GetReference_Public_Static_byref_T_Span_1_T_0<T>
		{
			// Token: 0x04003696 RID: 13974
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryMarshal.NativeMethodInfoPtr_GetReference_Public_Static_byref_T_Span_1_T_0, Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200051F RID: 1311
		private sealed class MethodInfoStoreGeneric_GetReference_Public_Static_byref_T_ReadOnlySpan_1_T_0<T>
		{
			// Token: 0x04003697 RID: 13975
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryMarshal.NativeMethodInfoPtr_GetReference_Public_Static_byref_T_ReadOnlySpan_1_T_0, Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000520 RID: 1312
		private sealed class MethodInfoStoreGeneric_GetNonNullPinnableReference_Internal_Static_byref_T_Span_1_T_0<T>
		{
			// Token: 0x04003698 RID: 13976
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryMarshal.NativeMethodInfoPtr_GetNonNullPinnableReference_Internal_Static_byref_T_Span_1_T_0, Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000521 RID: 1313
		private sealed class MethodInfoStoreGeneric_GetNonNullPinnableReference_Internal_Static_byref_T_ReadOnlySpan_1_T_0<T>
		{
			// Token: 0x04003699 RID: 13977
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryMarshal.NativeMethodInfoPtr_GetNonNullPinnableReference_Internal_Static_byref_T_ReadOnlySpan_1_T_0, Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000522 RID: 1314
		private sealed class MethodInfoStoreGeneric_CreateReadOnlySpan_Public_Static_ReadOnlySpan_1_T_byref_T_Int32_0<T>
		{
			// Token: 0x0400369A RID: 13978
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryMarshal.NativeMethodInfoPtr_CreateReadOnlySpan_Public_Static_ReadOnlySpan_1_T_byref_T_Int32_0, Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000523 RID: 1315
		private sealed class MethodInfoStoreGeneric_TryGetArray_Public_Static_Boolean_ReadOnlyMemory_1_T_byref_ArraySegment_1_T_0<T>
		{
			// Token: 0x0400369B RID: 13979
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryMarshal.NativeMethodInfoPtr_TryGetArray_Public_Static_Boolean_ReadOnlyMemory_1_T_byref_ArraySegment_1_T_0, Il2CppClassPointerStore<MemoryMarshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
