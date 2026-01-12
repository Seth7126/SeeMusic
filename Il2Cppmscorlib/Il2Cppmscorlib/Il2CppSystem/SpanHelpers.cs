using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Globalization;
using Il2CppSystem.Numerics;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x02000147 RID: 327
	public static class SpanHelpers : Object
	{
		// Token: 0x060010C6 RID: 4294 RVA: 0x00065260 File Offset: 0x00063460
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1244060, RefRangeEnd = 1244062, XrefRangeStart = 1244059, XrefRangeEnd = 1244060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOfAny(ref byte searchSpace, int searchSpaceLength, ref byte value, int valueLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &searchSpace;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchSpaceLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_IndexOfAny_Public_Static_Int32_byref_Byte_Int32_byref_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x000652F0 File Offset: 0x000634F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1244094, RefRangeEnd = 1244096, XrefRangeStart = 1244062, XrefRangeEnd = 1244094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOf(ref byte searchSpace, byte value, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &searchSpace;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_byref_Byte_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0006536C File Offset: 0x0006356C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1244105, RefRangeEnd = 1244119, XrefRangeStart = 1244096, XrefRangeEnd = 1244105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SequenceEqual(ref byte first, ref byte second, ulong length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &first;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &second;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_byref_Byte_byref_Byte_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x000653E8 File Offset: 0x000635E8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1244175, RefRangeEnd = 1244182, XrefRangeStart = 1244119, XrefRangeEnd = 1244175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SequenceCompareTo(ref char first, int firstLength, ref char second, int secondLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &first;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &second;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secondLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_SequenceCompareTo_Public_Static_Int32_byref_Char_Int32_byref_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x00065478 File Offset: 0x00063678
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1244230, RefRangeEnd = 1244234, XrefRangeStart = 1244182, XrefRangeEnd = 1244230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOf(ref char searchSpace, char value, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &searchSpace;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_byref_Char_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x000654F4 File Offset: 0x000636F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1244280, RefRangeEnd = 1244282, XrefRangeStart = 1244234, XrefRangeEnd = 1244280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LastIndexOf(ref char searchSpace, char value, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &searchSpace;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_LastIndexOf_Public_Static_Int32_byref_Char_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00065570 File Offset: 0x00063770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244282, XrefRangeEnd = 1244298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LocateFirstFoundChar(Vector<ushort> match)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(match));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_LocateFirstFoundChar_Private_Static_Int32_Vector_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x000655D0 File Offset: 0x000637D0
		[CallerCount(0)]
		public unsafe static int LocateFirstFoundChar(ulong match)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref match;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_LocateFirstFoundChar_Private_Static_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x00065624 File Offset: 0x00063824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244298, XrefRangeEnd = 1244313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LocateLastFoundChar(Vector<ushort> match)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(match));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_LocateLastFoundChar_Private_Static_Int32_Vector_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x00065684 File Offset: 0x00063884
		[CallerCount(0)]
		public unsafe static int LocateLastFoundChar(ulong match)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref match;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_LocateLastFoundChar_Private_Static_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x000656D8 File Offset: 0x000638D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244313, XrefRangeEnd = 1244376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOf<T>(ref T searchSpace, T value, int length)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(searchSpace);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr2 = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref value;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.MethodInfoStoreGeneric_IndexOf_Public_Static_Int32_byref_T_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			searchSpace = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x000657BC File Offset: 0x000639BC
		[CallerCount(0)]
		public unsafe static int IndexOfAny<T>(ref T searchSpace, int searchSpaceLength, ref T value, int valueLength)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(searchSpace);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchSpaceLength;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueLength;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.MethodInfoStoreGeneric_IndexOfAny_Public_Static_Int32_byref_T_Int32_byref_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			searchSpace = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			value = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr6, false, false));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x00065898 File Offset: 0x00063A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244376, XrefRangeEnd = 1244440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SequenceEqual<T>(ref T first, ref T second, int length)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(first);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(second);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.MethodInfoStoreGeneric_SequenceEqual_Public_Static_Boolean_byref_T_byref_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			first = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			second = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr6, false, false));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x00065960 File Offset: 0x00063B60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1244450, RefRangeEnd = 1244452, XrefRangeStart = 1244440, XrefRangeEnd = 1244450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartsWithCultureHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compareInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_StartsWithCultureHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x000659F4 File Offset: 0x00063BF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1244461, RefRangeEnd = 1244463, XrefRangeStart = 1244452, XrefRangeEnd = 1244461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartsWithCultureIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compareInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_StartsWithCultureIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00065A88 File Offset: 0x00063C88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1244471, RefRangeEnd = 1244472, XrefRangeStart = 1244463, XrefRangeEnd = 1244471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartsWithOrdinalIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_StartsWithOrdinalIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00065B04 File Offset: 0x00063D04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1244482, RefRangeEnd = 1244483, XrefRangeStart = 1244472, XrefRangeEnd = 1244482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndsWithCultureHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compareInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_EndsWithCultureHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00065B98 File Offset: 0x00063D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244483, XrefRangeEnd = 1244492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndsWithCultureIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compareInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_EndsWithCultureIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00065C2C File Offset: 0x00063E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1244492, XrefRangeEnd = 1244500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndsWithOrdinalIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(span));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_EndsWithOrdinalIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x00065CA8 File Offset: 0x00063EA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1244500, RefRangeEnd = 1244501, XrefRangeStart = 1244500, XrefRangeEnd = 1244500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearWithoutReferences(ref byte b, ulong byteLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &b;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_ClearWithoutReferences_Public_Static_Void_byref_Byte_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x00065D04 File Offset: 0x00063F04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1244513, RefRangeEnd = 1244514, XrefRangeStart = 1244501, XrefRangeEnd = 1244513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearWithReferences(ref IntPtr ip, ulong pointerSizeLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ip;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerSizeLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpanHelpers.NativeMethodInfoPtr_ClearWithReferences_Public_Static_Void_byref_IntPtr_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x00065D60 File Offset: 0x00063F60
		// Note: this type is marked as 'beforefieldinit'.
		static SpanHelpers()
		{
			Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "SpanHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr);
			SpanHelpers.NativeMethodInfoPtr_IndexOfAny_Public_Static_Int32_byref_Byte_Int32_byref_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665893);
			SpanHelpers.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_byref_Byte_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665894);
			SpanHelpers.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_byref_Byte_byref_Byte_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665895);
			SpanHelpers.NativeMethodInfoPtr_SequenceCompareTo_Public_Static_Int32_byref_Char_Int32_byref_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665896);
			SpanHelpers.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_byref_Char_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665897);
			SpanHelpers.NativeMethodInfoPtr_LastIndexOf_Public_Static_Int32_byref_Char_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665898);
			SpanHelpers.NativeMethodInfoPtr_LocateFirstFoundChar_Private_Static_Int32_Vector_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665899);
			SpanHelpers.NativeMethodInfoPtr_LocateFirstFoundChar_Private_Static_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665900);
			SpanHelpers.NativeMethodInfoPtr_LocateLastFoundChar_Private_Static_Int32_Vector_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665901);
			SpanHelpers.NativeMethodInfoPtr_LocateLastFoundChar_Private_Static_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665902);
			SpanHelpers.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_byref_T_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665903);
			SpanHelpers.NativeMethodInfoPtr_IndexOfAny_Public_Static_Int32_byref_T_Int32_byref_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665904);
			SpanHelpers.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_byref_T_byref_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665905);
			SpanHelpers.NativeMethodInfoPtr_StartsWithCultureHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665906);
			SpanHelpers.NativeMethodInfoPtr_StartsWithCultureIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665907);
			SpanHelpers.NativeMethodInfoPtr_StartsWithOrdinalIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665908);
			SpanHelpers.NativeMethodInfoPtr_EndsWithCultureHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665909);
			SpanHelpers.NativeMethodInfoPtr_EndsWithCultureIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665910);
			SpanHelpers.NativeMethodInfoPtr_EndsWithOrdinalIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665911);
			SpanHelpers.NativeMethodInfoPtr_ClearWithoutReferences_Public_Static_Void_byref_Byte_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665912);
			SpanHelpers.NativeMethodInfoPtr_ClearWithReferences_Public_Static_Void_byref_IntPtr_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr, 100665913);
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0000215C File Offset: 0x0000035C
		public SpanHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F46 RID: 3910
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfAny_Public_Static_Int32_byref_Byte_Int32_byref_Byte_Int32_0;

		// Token: 0x04000F47 RID: 3911
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Static_Int32_byref_Byte_Byte_Int32_0;

		// Token: 0x04000F48 RID: 3912
		private static readonly IntPtr NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_byref_Byte_byref_Byte_UInt64_0;

		// Token: 0x04000F49 RID: 3913
		private static readonly IntPtr NativeMethodInfoPtr_SequenceCompareTo_Public_Static_Int32_byref_Char_Int32_byref_Char_Int32_0;

		// Token: 0x04000F4A RID: 3914
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Static_Int32_byref_Char_Char_Int32_0;

		// Token: 0x04000F4B RID: 3915
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Public_Static_Int32_byref_Char_Char_Int32_0;

		// Token: 0x04000F4C RID: 3916
		private static readonly IntPtr NativeMethodInfoPtr_LocateFirstFoundChar_Private_Static_Int32_Vector_1_UInt16_0;

		// Token: 0x04000F4D RID: 3917
		private static readonly IntPtr NativeMethodInfoPtr_LocateFirstFoundChar_Private_Static_Int32_UInt64_0;

		// Token: 0x04000F4E RID: 3918
		private static readonly IntPtr NativeMethodInfoPtr_LocateLastFoundChar_Private_Static_Int32_Vector_1_UInt16_0;

		// Token: 0x04000F4F RID: 3919
		private static readonly IntPtr NativeMethodInfoPtr_LocateLastFoundChar_Private_Static_Int32_UInt64_0;

		// Token: 0x04000F50 RID: 3920
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Static_Int32_byref_T_T_Int32_0;

		// Token: 0x04000F51 RID: 3921
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfAny_Public_Static_Int32_byref_T_Int32_byref_T_Int32_0;

		// Token: 0x04000F52 RID: 3922
		private static readonly IntPtr NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_byref_T_byref_T_Int32_0;

		// Token: 0x04000F53 RID: 3923
		private static readonly IntPtr NativeMethodInfoPtr_StartsWithCultureHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0;

		// Token: 0x04000F54 RID: 3924
		private static readonly IntPtr NativeMethodInfoPtr_StartsWithCultureIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0;

		// Token: 0x04000F55 RID: 3925
		private static readonly IntPtr NativeMethodInfoPtr_StartsWithOrdinalIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04000F56 RID: 3926
		private static readonly IntPtr NativeMethodInfoPtr_EndsWithCultureHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0;

		// Token: 0x04000F57 RID: 3927
		private static readonly IntPtr NativeMethodInfoPtr_EndsWithCultureIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareInfo_0;

		// Token: 0x04000F58 RID: 3928
		private static readonly IntPtr NativeMethodInfoPtr_EndsWithOrdinalIgnoreCaseHelper_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04000F59 RID: 3929
		private static readonly IntPtr NativeMethodInfoPtr_ClearWithoutReferences_Public_Static_Void_byref_Byte_UInt64_0;

		// Token: 0x04000F5A RID: 3930
		private static readonly IntPtr NativeMethodInfoPtr_ClearWithReferences_Public_Static_Void_byref_IntPtr_UInt64_0;

		// Token: 0x02000148 RID: 328
		private sealed class MethodInfoStoreGeneric_IndexOf_Public_Static_Int32_byref_T_T_Int32_0<T>
		{
			// Token: 0x04000F5B RID: 3931
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SpanHelpers.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_byref_T_T_Int32_0, Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000149 RID: 329
		private sealed class MethodInfoStoreGeneric_IndexOfAny_Public_Static_Int32_byref_T_Int32_byref_T_Int32_0<T>
		{
			// Token: 0x04000F5C RID: 3932
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SpanHelpers.NativeMethodInfoPtr_IndexOfAny_Public_Static_Int32_byref_T_Int32_byref_T_Int32_0, Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200014A RID: 330
		private sealed class MethodInfoStoreGeneric_SequenceEqual_Public_Static_Boolean_byref_T_byref_T_Int32_0<T>
		{
			// Token: 0x04000F5D RID: 3933
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SpanHelpers.NativeMethodInfoPtr_SequenceEqual_Public_Static_Boolean_byref_T_byref_T_Int32_0, Il2CppClassPointerStore<SpanHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
