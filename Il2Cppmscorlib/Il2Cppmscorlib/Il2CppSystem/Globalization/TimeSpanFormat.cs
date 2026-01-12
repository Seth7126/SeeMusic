using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000672 RID: 1650
	public static class TimeSpanFormat : Object
	{
		// Token: 0x06004DF6 RID: 19958 RVA: 0x001A7288 File Offset: 0x001A5488
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1350103, RefRangeEnd = 1350107, XrefRangeStart = 1350101, XrefRangeEnd = 1350103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendNonNegativeInt32(StringBuilder sb, int n, int digits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.NativeMethodInfoPtr_AppendNonNegativeInt32_Private_Static_Void_StringBuilder_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004DF7 RID: 19959 RVA: 0x001A72F8 File Offset: 0x001A54F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1350115, RefRangeEnd = 1350118, XrefRangeStart = 1350107, XrefRangeEnd = 1350115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(TimeSpan value, string format, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.NativeMethodInfoPtr_Format_Internal_Static_String_TimeSpan_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004DF8 RID: 19960 RVA: 0x001A7378 File Offset: 0x001A5578
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1350125, RefRangeEnd = 1350126, XrefRangeStart = 1350118, XrefRangeEnd = 1350125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryFormat(TimeSpan value, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsWritten;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.NativeMethodInfoPtr_TryFormat_Internal_Static_Boolean_TimeSpan_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004DF9 RID: 19961 RVA: 0x001A7434 File Offset: 0x001A5634
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1350141, RefRangeEnd = 1350143, XrefRangeStart = 1350126, XrefRangeEnd = 1350141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder FormatToBuilder(TimeSpan value, ReadOnlySpan<char> format, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.NativeMethodInfoPtr_FormatToBuilder_Private_Static_StringBuilder_TimeSpan_ReadOnlySpan_1_Char_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06004DFA RID: 19962 RVA: 0x001A74C4 File Offset: 0x001A56C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350143, XrefRangeEnd = 1350187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder FormatStandard(TimeSpan value, bool isInvariant, ReadOnlySpan<char> format, TimeSpanFormat.Pattern pattern)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInvariant;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pattern;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.NativeMethodInfoPtr_FormatStandard_Private_Static_StringBuilder_TimeSpan_Boolean_ReadOnlySpan_1_Char_Pattern_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06004DFB RID: 19963 RVA: 0x001A7560 File Offset: 0x001A5760
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1350263, RefRangeEnd = 1350265, XrefRangeStart = 1350187, XrefRangeEnd = 1350263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder FormatCustomized(TimeSpan value, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, StringBuilder result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.NativeMethodInfoPtr_FormatCustomized_Private_Static_StringBuilder_TimeSpan_ReadOnlySpan_1_Char_DateTimeFormatInfo_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06004DFC RID: 19964 RVA: 0x001A7608 File Offset: 0x001A5808
		// Note: this type is marked as 'beforefieldinit'.
		static TimeSpanFormat()
		{
			Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "TimeSpanFormat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr);
			TimeSpanFormat.NativeFieldInfoPtr_PositiveInvariantFormatLiterals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr, "PositiveInvariantFormatLiterals");
			TimeSpanFormat.NativeFieldInfoPtr_NegativeInvariantFormatLiterals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr, "NegativeInvariantFormatLiterals");
			TimeSpanFormat.NativeMethodInfoPtr_AppendNonNegativeInt32_Private_Static_Void_StringBuilder_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr, 100673772);
			TimeSpanFormat.NativeMethodInfoPtr_Format_Internal_Static_String_TimeSpan_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr, 100673773);
			TimeSpanFormat.NativeMethodInfoPtr_TryFormat_Internal_Static_Boolean_TimeSpan_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr, 100673774);
			TimeSpanFormat.NativeMethodInfoPtr_FormatToBuilder_Private_Static_StringBuilder_TimeSpan_ReadOnlySpan_1_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr, 100673775);
			TimeSpanFormat.NativeMethodInfoPtr_FormatStandard_Private_Static_StringBuilder_TimeSpan_Boolean_ReadOnlySpan_1_Char_Pattern_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr, 100673776);
			TimeSpanFormat.NativeMethodInfoPtr_FormatCustomized_Private_Static_StringBuilder_TimeSpan_ReadOnlySpan_1_Char_DateTimeFormatInfo_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr, 100673777);
		}

		// Token: 0x06004DFD RID: 19965 RVA: 0x0000215C File Offset: 0x0000035C
		public TimeSpanFormat(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x06004DFE RID: 19966 RVA: 0x001A76D8 File Offset: 0x001A58D8
		// (set) Token: 0x06004DFF RID: 19967 RVA: 0x001A771B File Offset: 0x001A591B
		public unsafe static TimeSpanFormat.FormatLiterals PositiveInvariantFormatLiterals
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TimeSpanFormat.NativeFieldInfoPtr_PositiveInvariantFormatLiterals, intPtr);
				return new TimeSpanFormat.FormatLiterals(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpanFormat.NativeFieldInfoPtr_PositiveInvariantFormatLiterals, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x06004E00 RID: 19968 RVA: 0x001A7738 File Offset: 0x001A5938
		// (set) Token: 0x06004E01 RID: 19969 RVA: 0x001A777B File Offset: 0x001A597B
		public unsafe static TimeSpanFormat.FormatLiterals NegativeInvariantFormatLiterals
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TimeSpanFormat.NativeFieldInfoPtr_NegativeInvariantFormatLiterals, intPtr);
				return new TimeSpanFormat.FormatLiterals(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeSpanFormat.NativeFieldInfoPtr_NegativeInvariantFormatLiterals, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x04004246 RID: 16966
		private static readonly IntPtr NativeFieldInfoPtr_PositiveInvariantFormatLiterals;

		// Token: 0x04004247 RID: 16967
		private static readonly IntPtr NativeFieldInfoPtr_NegativeInvariantFormatLiterals;

		// Token: 0x04004248 RID: 16968
		private static readonly IntPtr NativeMethodInfoPtr_AppendNonNegativeInt32_Private_Static_Void_StringBuilder_Int32_Int32_0;

		// Token: 0x04004249 RID: 16969
		private static readonly IntPtr NativeMethodInfoPtr_Format_Internal_Static_String_TimeSpan_String_IFormatProvider_0;

		// Token: 0x0400424A RID: 16970
		private static readonly IntPtr NativeMethodInfoPtr_TryFormat_Internal_Static_Boolean_TimeSpan_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0;

		// Token: 0x0400424B RID: 16971
		private static readonly IntPtr NativeMethodInfoPtr_FormatToBuilder_Private_Static_StringBuilder_TimeSpan_ReadOnlySpan_1_Char_IFormatProvider_0;

		// Token: 0x0400424C RID: 16972
		private static readonly IntPtr NativeMethodInfoPtr_FormatStandard_Private_Static_StringBuilder_TimeSpan_Boolean_ReadOnlySpan_1_Char_Pattern_0;

		// Token: 0x0400424D RID: 16973
		private static readonly IntPtr NativeMethodInfoPtr_FormatCustomized_Private_Static_StringBuilder_TimeSpan_ReadOnlySpan_1_Char_DateTimeFormatInfo_StringBuilder_0;

		// Token: 0x02000673 RID: 1651
		public enum Pattern
		{
			// Token: 0x0400424F RID: 16975
			None,
			// Token: 0x04004250 RID: 16976
			Minimum,
			// Token: 0x04004251 RID: 16977
			Full
		}

		// Token: 0x02000674 RID: 1652
		public sealed class FormatLiterals : ValueType
		{
			// Token: 0x17001303 RID: 4867
			// (get) Token: 0x06004E02 RID: 19970 RVA: 0x001A7798 File Offset: 0x001A5998
			public unsafe string Start
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_Start_Internal_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17001304 RID: 4868
			// (get) Token: 0x06004E03 RID: 19971 RVA: 0x001A77E8 File Offset: 0x001A59E8
			public unsafe string DayHourSep
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_DayHourSep_Internal_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17001305 RID: 4869
			// (get) Token: 0x06004E04 RID: 19972 RVA: 0x001A7838 File Offset: 0x001A5A38
			public unsafe string HourMinuteSep
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_HourMinuteSep_Internal_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17001306 RID: 4870
			// (get) Token: 0x06004E05 RID: 19973 RVA: 0x001A7888 File Offset: 0x001A5A88
			public unsafe string MinuteSecondSep
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_MinuteSecondSep_Internal_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17001307 RID: 4871
			// (get) Token: 0x06004E06 RID: 19974 RVA: 0x001A78D8 File Offset: 0x001A5AD8
			public unsafe string SecondFractionSep
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_SecondFractionSep_Internal_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17001308 RID: 4872
			// (get) Token: 0x06004E07 RID: 19975 RVA: 0x001A7928 File Offset: 0x001A5B28
			public unsafe string End
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_End_Internal_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06004E08 RID: 19976 RVA: 0x001A7978 File Offset: 0x001A5B78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350035, XrefRangeEnd = 1350071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static TimeSpanFormat.FormatLiterals InitInvariant(bool isNegative)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref isNegative;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_InitInvariant_Internal_Static_FormatLiterals_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new TimeSpanFormat.FormatLiterals(intPtr);
				}
			}

			// Token: 0x06004E09 RID: 19977 RVA: 0x001A79C8 File Offset: 0x001A5BC8
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1350098, RefRangeEnd = 1350101, XrefRangeStart = 1350071, XrefRangeEnd = 1350098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Init(ReadOnlySpan<char> format, bool useInvariantFieldLengths)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useInvariantFieldLengths;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_Init_Internal_Void_ReadOnlySpan_1_Char_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004E0A RID: 19978 RVA: 0x001A7A40 File Offset: 0x001A5C40
			// Note: this type is marked as 'beforefieldinit'.
			static FormatLiterals()
			{
				Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeSpanFormat>.NativeClassPtr, "FormatLiterals");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr);
				TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_AppCompatLiteral = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, "AppCompatLiteral");
				TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_dd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, "dd");
				TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_hh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, "hh");
				TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_mm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, "mm");
				TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_ss = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, "ss");
				TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_ff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, "ff");
				TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr__literals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, "_literals");
				TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_Start_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, 100673779);
				TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_DayHourSep_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, 100673780);
				TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_HourMinuteSep_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, 100673781);
				TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_MinuteSecondSep_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, 100673782);
				TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_SecondFractionSep_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, 100673783);
				TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_get_End_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, 100673784);
				TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_InitInvariant_Internal_Static_FormatLiterals_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, 100673785);
				TimeSpanFormat.FormatLiterals.NativeMethodInfoPtr_Init_Internal_Void_ReadOnlySpan_1_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, 100673786);
			}

			// Token: 0x06004E0B RID: 19979 RVA: 0x00007B0B File Offset: 0x00005D0B
			public FormatLiterals(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06004E0C RID: 19980 RVA: 0x001A7B97 File Offset: 0x001A5D97
			public FormatLiterals()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr))
			{
			}

			// Token: 0x170012FC RID: 4860
			// (get) Token: 0x06004E0D RID: 19981 RVA: 0x001A7BAC File Offset: 0x001A5DAC
			// (set) Token: 0x06004E0E RID: 19982 RVA: 0x001A7BD5 File Offset: 0x001A5DD5
			public unsafe string AppCompatLiteral
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_AppCompatLiteral);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_AppCompatLiteral), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170012FD RID: 4861
			// (get) Token: 0x06004E0F RID: 19983 RVA: 0x001A7BFC File Offset: 0x001A5DFC
			// (set) Token: 0x06004E10 RID: 19984 RVA: 0x001A7C24 File Offset: 0x001A5E24
			public unsafe int dd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_dd);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_dd)) = value;
				}
			}

			// Token: 0x170012FE RID: 4862
			// (get) Token: 0x06004E11 RID: 19985 RVA: 0x001A7C48 File Offset: 0x001A5E48
			// (set) Token: 0x06004E12 RID: 19986 RVA: 0x001A7C70 File Offset: 0x001A5E70
			public unsafe int hh
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_hh);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_hh)) = value;
				}
			}

			// Token: 0x170012FF RID: 4863
			// (get) Token: 0x06004E13 RID: 19987 RVA: 0x001A7C94 File Offset: 0x001A5E94
			// (set) Token: 0x06004E14 RID: 19988 RVA: 0x001A7CBC File Offset: 0x001A5EBC
			public unsafe int mm
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_mm);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_mm)) = value;
				}
			}

			// Token: 0x17001300 RID: 4864
			// (get) Token: 0x06004E15 RID: 19989 RVA: 0x001A7CE0 File Offset: 0x001A5EE0
			// (set) Token: 0x06004E16 RID: 19990 RVA: 0x001A7D08 File Offset: 0x001A5F08
			public unsafe int ss
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_ss);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_ss)) = value;
				}
			}

			// Token: 0x17001301 RID: 4865
			// (get) Token: 0x06004E17 RID: 19991 RVA: 0x001A7D2C File Offset: 0x001A5F2C
			// (set) Token: 0x06004E18 RID: 19992 RVA: 0x001A7D54 File Offset: 0x001A5F54
			public unsafe int ff
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_ff);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr_ff)) = value;
				}
			}

			// Token: 0x17001302 RID: 4866
			// (get) Token: 0x06004E19 RID: 19993 RVA: 0x001A7D78 File Offset: 0x001A5F78
			// (set) Token: 0x06004E1A RID: 19994 RVA: 0x001A7DAC File Offset: 0x001A5FAC
			public unsafe Il2CppStringArray _literals
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr__literals);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanFormat.FormatLiterals.NativeFieldInfoPtr__literals), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04004252 RID: 16978
			private static readonly IntPtr NativeFieldInfoPtr_AppCompatLiteral;

			// Token: 0x04004253 RID: 16979
			private static readonly IntPtr NativeFieldInfoPtr_dd;

			// Token: 0x04004254 RID: 16980
			private static readonly IntPtr NativeFieldInfoPtr_hh;

			// Token: 0x04004255 RID: 16981
			private static readonly IntPtr NativeFieldInfoPtr_mm;

			// Token: 0x04004256 RID: 16982
			private static readonly IntPtr NativeFieldInfoPtr_ss;

			// Token: 0x04004257 RID: 16983
			private static readonly IntPtr NativeFieldInfoPtr_ff;

			// Token: 0x04004258 RID: 16984
			private static readonly IntPtr NativeFieldInfoPtr__literals;

			// Token: 0x04004259 RID: 16985
			private static readonly IntPtr NativeMethodInfoPtr_get_Start_Internal_get_String_0;

			// Token: 0x0400425A RID: 16986
			private static readonly IntPtr NativeMethodInfoPtr_get_DayHourSep_Internal_get_String_0;

			// Token: 0x0400425B RID: 16987
			private static readonly IntPtr NativeMethodInfoPtr_get_HourMinuteSep_Internal_get_String_0;

			// Token: 0x0400425C RID: 16988
			private static readonly IntPtr NativeMethodInfoPtr_get_MinuteSecondSep_Internal_get_String_0;

			// Token: 0x0400425D RID: 16989
			private static readonly IntPtr NativeMethodInfoPtr_get_SecondFractionSep_Internal_get_String_0;

			// Token: 0x0400425E RID: 16990
			private static readonly IntPtr NativeMethodInfoPtr_get_End_Internal_get_String_0;

			// Token: 0x0400425F RID: 16991
			private static readonly IntPtr NativeMethodInfoPtr_InitInvariant_Internal_Static_FormatLiterals_Boolean_0;

			// Token: 0x04004260 RID: 16992
			private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_ReadOnlySpan_1_Char_Boolean_0;
		}
	}
}
