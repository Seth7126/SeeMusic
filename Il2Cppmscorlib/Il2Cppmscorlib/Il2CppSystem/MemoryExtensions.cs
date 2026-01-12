using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x0200011B RID: 283
	public static class MemoryExtensions : Object
	{
		// Token: 0x06000EB9 RID: 3769 RVA: 0x000584A0 File Offset: 0x000566A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236178, XrefRangeEnd = 1236182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EqualsOrdinal(this ReadOnlySpan<char> span, ReadOnlySpan<char> value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_EqualsOrdinal_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0005851C File Offset: 0x0005671C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236182, XrefRangeEnd = 1236187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EqualsOrdinalIgnoreCase(this ReadOnlySpan<char> span, ReadOnlySpan<char> value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_EqualsOrdinalIgnoreCase_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00058598 File Offset: 0x00056798
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1236188, RefRangeEnd = 1236190, XrefRangeStart = 1236187, XrefRangeEnd = 1236188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Contains(this ReadOnlySpan<char> source, char value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_Contains_Internal_Static_Boolean_ReadOnlySpan_1_Char_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x00058608 File Offset: 0x00056808
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1236204, RefRangeEnd = 1236205, XrefRangeStart = 1236190, XrefRangeEnd = 1236204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToUpperInvariant(this ReadOnlySpan<char> source, Span<char> destination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_ToUpperInvariant_Public_Static_Int32_ReadOnlySpan_1_Char_Span_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x00058684 File Offset: 0x00056884
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1236213, RefRangeEnd = 1236214, XrefRangeStart = 1236205, XrefRangeEnd = 1236213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndsWith(this ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x00058714 File Offset: 0x00056914
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1236244, RefRangeEnd = 1236245, XrefRangeStart = 1236214, XrefRangeEnd = 1236244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartsWith(this ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x000587A4 File Offset: 0x000569A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236245, XrefRangeEnd = 1236249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Span<T> AsSpan<T>(this Il2CppArrayBase<T> array, int start)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.MethodInfoStoreGeneric_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Span<T>(intPtr);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x0005880C File Offset: 0x00056A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236249, XrefRangeEnd = 1236251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> AsSpan(this string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_ReadOnlySpan_1_Char_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00058860 File Offset: 0x00056A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236251, XrefRangeEnd = 1236256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> AsSpan(this string text, int start)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_ReadOnlySpan_1_Char_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ReadOnlySpan<char>(intPtr);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x000588C8 File Offset: 0x00056AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236256, XrefRangeEnd = 1236261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> AsSpan(this string text, int start, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_ReadOnlySpan_1_Char_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ReadOnlySpan<char>(intPtr);
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00058944 File Offset: 0x00056B44
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1236279, RefRangeEnd = 1236285, XrefRangeStart = 1236261, XrefRangeEnd = 1236279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> Trim(this ReadOnlySpan<char> span)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_Trim_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0005899C File Offset: 0x00056B9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236285, XrefRangeEnd = 1236294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> TrimStart(this ReadOnlySpan<char> span)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_TrimStart_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x000589F4 File Offset: 0x00056BF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236294, XrefRangeEnd = 1236303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> TrimEnd(this ReadOnlySpan<char> span)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.NativeMethodInfoPtr_TrimEnd_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00058A4C File Offset: 0x00056C4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236303, XrefRangeEnd = 1236322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOf<T>(this ReadOnlySpan<T> span, T value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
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
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.MethodInfoStoreGeneric_IndexOf_Public_Static_Int32_ReadOnlySpan_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00058B00 File Offset: 0x00056D00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236322, XrefRangeEnd = 1236332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOfAny<T>(this ReadOnlySpan<T> span, ReadOnlySpan<T> values)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(values));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.MethodInfoStoreGeneric_IndexOfAny_Public_Static_Int32_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x00058B7C File Offset: 0x00056D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236332, XrefRangeEnd = 1236335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SequenceEqual<T>(this ReadOnlySpan<T> span, ReadOnlySpan<T> other)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.MethodInfoStoreGeneric_SequenceEqual_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00058BF8 File Offset: 0x00056DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236335, XrefRangeEnd = 1236338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartsWith<T>(this ReadOnlySpan<T> span, ReadOnlySpan<T> value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.MethodInfoStoreGeneric_StartsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00058C74 File Offset: 0x00056E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236338, XrefRangeEnd = 1236341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndsWith<T>(this ReadOnlySpan<T> span, ReadOnlySpan<T> value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.MethodInfoStoreGeneric_EndsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00058CF0 File Offset: 0x00056EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236341, XrefRangeEnd = 1236345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Span<T> AsSpan<T>(this Il2CppArrayBase<T> array, int start, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.MethodInfoStoreGeneric_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Span<T>(intPtr);
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00058D6C File Offset: 0x00056F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236345, XrefRangeEnd = 1236347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTo<T>(this Il2CppArrayBase<T> source, Span<T> destination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.MethodInfoStoreGeneric_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_Span_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00058DD4 File Offset: 0x00056FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1236347, XrefRangeEnd = 1236411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTypeComparableAsBytes<T>(out ulong size)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryExtensions.MethodInfoStoreGeneric_IsTypeComparableAsBytes_Private_Static_Boolean_byref_UInt64_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00058E28 File Offset: 0x00057028
		// Note: this type is marked as 'beforefieldinit'.
		static MemoryExtensions()
		{
			Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MemoryExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr);
			MemoryExtensions.NativeMethodInfoPtr_EqualsOrdinal_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665551);
			MemoryExtensions.NativeMethodInfoPtr_EqualsOrdinalIgnoreCase_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665552);
			MemoryExtensions.NativeMethodInfoPtr_Contains_Internal_Static_Boolean_ReadOnlySpan_1_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665553);
			MemoryExtensions.NativeMethodInfoPtr_ToUpperInvariant_Public_Static_Int32_ReadOnlySpan_1_Char_Span_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665554);
			MemoryExtensions.NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665555);
			MemoryExtensions.NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665556);
			MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665557);
			MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_ReadOnlySpan_1_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665558);
			MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_ReadOnlySpan_1_Char_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665559);
			MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_ReadOnlySpan_1_Char_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665560);
			MemoryExtensions.NativeMethodInfoPtr_Trim_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665561);
			MemoryExtensions.NativeMethodInfoPtr_TrimStart_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665562);
			MemoryExtensions.NativeMethodInfoPtr_TrimEnd_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665563);
			MemoryExtensions.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_ReadOnlySpan_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665564);
			MemoryExtensions.NativeMethodInfoPtr_IndexOfAny_Public_Static_Int32_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665565);
			MemoryExtensions.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665566);
			MemoryExtensions.NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665567);
			MemoryExtensions.NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665568);
			MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665569);
			MemoryExtensions.NativeMethodInfoPtr_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_Span_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665570);
			MemoryExtensions.NativeMethodInfoPtr_IsTypeComparableAsBytes_Private_Static_Boolean_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr, 100665571);
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0000215C File Offset: 0x0000035C
		public MemoryExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DA7 RID: 3495
		private static readonly IntPtr NativeMethodInfoPtr_EqualsOrdinal_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04000DA8 RID: 3496
		private static readonly IntPtr NativeMethodInfoPtr_EqualsOrdinalIgnoreCase_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04000DA9 RID: 3497
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Internal_Static_Boolean_ReadOnlySpan_1_Char_Char_0;

		// Token: 0x04000DAA RID: 3498
		private static readonly IntPtr NativeMethodInfoPtr_ToUpperInvariant_Public_Static_Int32_ReadOnlySpan_1_Char_Span_1_Char_0;

		// Token: 0x04000DAB RID: 3499
		private static readonly IntPtr NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_StringComparison_0;

		// Token: 0x04000DAC RID: 3500
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_StringComparison_0;

		// Token: 0x04000DAD RID: 3501
		private static readonly IntPtr NativeMethodInfoPtr_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x04000DAE RID: 3502
		private static readonly IntPtr NativeMethodInfoPtr_AsSpan_Public_Static_ReadOnlySpan_1_Char_String_0;

		// Token: 0x04000DAF RID: 3503
		private static readonly IntPtr NativeMethodInfoPtr_AsSpan_Public_Static_ReadOnlySpan_1_Char_String_Int32_0;

		// Token: 0x04000DB0 RID: 3504
		private static readonly IntPtr NativeMethodInfoPtr_AsSpan_Public_Static_ReadOnlySpan_1_Char_String_Int32_Int32_0;

		// Token: 0x04000DB1 RID: 3505
		private static readonly IntPtr NativeMethodInfoPtr_Trim_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04000DB2 RID: 3506
		private static readonly IntPtr NativeMethodInfoPtr_TrimStart_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04000DB3 RID: 3507
		private static readonly IntPtr NativeMethodInfoPtr_TrimEnd_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04000DB4 RID: 3508
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Static_Int32_ReadOnlySpan_1_T_T_0;

		// Token: 0x04000DB5 RID: 3509
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfAny_Public_Static_Int32_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0;

		// Token: 0x04000DB6 RID: 3510
		private static readonly IntPtr NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0;

		// Token: 0x04000DB7 RID: 3511
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0;

		// Token: 0x04000DB8 RID: 3512
		private static readonly IntPtr NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0;

		// Token: 0x04000DB9 RID: 3513
		private static readonly IntPtr NativeMethodInfoPtr_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_Int32_0;

		// Token: 0x04000DBA RID: 3514
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_Span_1_T_0;

		// Token: 0x04000DBB RID: 3515
		private static readonly IntPtr NativeMethodInfoPtr_IsTypeComparableAsBytes_Private_Static_Boolean_byref_UInt64_0;

		// Token: 0x0200011C RID: 284
		private sealed class MethodInfoStoreGeneric_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_0<T>
		{
			// Token: 0x04000DBC RID: 3516
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_0, Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011D RID: 285
		private sealed class MethodInfoStoreGeneric_IndexOf_Public_Static_Int32_ReadOnlySpan_1_T_T_0<T>
		{
			// Token: 0x04000DBD RID: 3517
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryExtensions.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_ReadOnlySpan_1_T_T_0, Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011E RID: 286
		private sealed class MethodInfoStoreGeneric_IndexOfAny_Public_Static_Int32_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0<T>
		{
			// Token: 0x04000DBE RID: 3518
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryExtensions.NativeMethodInfoPtr_IndexOfAny_Public_Static_Int32_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0, Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011F RID: 287
		private sealed class MethodInfoStoreGeneric_SequenceEqual_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0<T>
		{
			// Token: 0x04000DBF RID: 3519
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryExtensions.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0, Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000120 RID: 288
		private sealed class MethodInfoStoreGeneric_StartsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0<T>
		{
			// Token: 0x04000DC0 RID: 3520
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryExtensions.NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0, Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000121 RID: 289
		private sealed class MethodInfoStoreGeneric_EndsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0<T>
		{
			// Token: 0x04000DC1 RID: 3521
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryExtensions.NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_ReadOnlySpan_1_T_ReadOnlySpan_1_T_0, Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000122 RID: 290
		private sealed class MethodInfoStoreGeneric_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_Int32_0<T>
		{
			// Token: 0x04000DC2 RID: 3522
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryExtensions.NativeMethodInfoPtr_AsSpan_Public_Static_Span_1_T_Il2CppArrayBase_1_T_Int32_Int32_0, Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000123 RID: 291
		private sealed class MethodInfoStoreGeneric_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_Span_1_T_0<T>
		{
			// Token: 0x04000DC3 RID: 3523
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryExtensions.NativeMethodInfoPtr_CopyTo_Public_Static_Void_Il2CppArrayBase_1_T_Span_1_T_0, Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000124 RID: 292
		private sealed class MethodInfoStoreGeneric_IsTypeComparableAsBytes_Private_Static_Boolean_byref_UInt64_0<T>
		{
			// Token: 0x04000DC4 RID: 3524
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MemoryExtensions.NativeMethodInfoPtr_IsTypeComparableAsBytes_Private_Static_Boolean_byref_UInt64_0, Il2CppClassPointerStore<MemoryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
