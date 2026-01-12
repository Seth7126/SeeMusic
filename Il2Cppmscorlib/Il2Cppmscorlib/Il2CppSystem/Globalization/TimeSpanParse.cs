using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000675 RID: 1653
	public static class TimeSpanParse : Object
	{
		// Token: 0x06004E1B RID: 19995 RVA: 0x001A7DD4 File Offset: 0x001A5FD4
		[CallerCount(33)]
		[CachedScanResults(RefRangeStart = 1350537, RefRangeEnd = 1350570, XrefRangeStart = 1350536, XrefRangeEnd = 1350537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Pow10(int pow)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pow;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_Pow10_Internal_Static_Int64_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E1C RID: 19996 RVA: 0x001A7E28 File Offset: 0x001A6028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350570, XrefRangeEnd = 1350573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryTimeToTicks(bool positive, TimeSpanParse.TimeSpanToken days, TimeSpanParse.TimeSpanToken hours, TimeSpanParse.TimeSpanToken minutes, TimeSpanParse.TimeSpanToken seconds, TimeSpanParse.TimeSpanToken fraction, out long result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref positive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(days));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hours));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(minutes));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(seconds));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(fraction));
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_TryTimeToTicks_Private_Static_Boolean_Boolean_TimeSpanToken_TimeSpanToken_TimeSpanToken_TimeSpanToken_TimeSpanToken_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E1D RID: 19997 RVA: 0x001A7F20 File Offset: 0x001A6120
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1350574, RefRangeEnd = 1350576, XrefRangeStart = 1350573, XrefRangeEnd = 1350574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan Parse(ReadOnlySpan<char> input, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_Parse_Internal_Static_TimeSpan_ReadOnlySpan_1_Char_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E1E RID: 19998 RVA: 0x001A7F98 File Offset: 0x001A6198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1350577, RefRangeEnd = 1350578, XrefRangeStart = 1350576, XrefRangeEnd = 1350577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(ReadOnlySpan<char> input, IFormatProvider formatProvider, out TimeSpan result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_IFormatProvider_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E1F RID: 19999 RVA: 0x001A8024 File Offset: 0x001A6224
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1350715, RefRangeEnd = 1350717, XrefRangeStart = 1350578, XrefRangeEnd = 1350715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseTimeSpan(ReadOnlySpan<char> input, TimeSpanParse.TimeSpanStandardStyles style, IFormatProvider formatProvider, ref TimeSpanParse.TimeSpanResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_TryParseTimeSpan_Private_Static_Boolean_ReadOnlySpan_1_Char_TimeSpanStandardStyles_IFormatProvider_byref_TimeSpanResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E20 RID: 20000 RVA: 0x001A80C0 File Offset: 0x001A62C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350717, XrefRangeEnd = 1350722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessTerminalState(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(raw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_ProcessTerminalState_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E21 RID: 20001 RVA: 0x001A8140 File Offset: 0x001A6340
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1350744, RefRangeEnd = 1350745, XrefRangeStart = 1350722, XrefRangeEnd = 1350744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessTerminal_DHMSF(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(raw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_DHMSF_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E22 RID: 20002 RVA: 0x001A81C0 File Offset: 0x001A63C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1350823, RefRangeEnd = 1350824, XrefRangeStart = 1350745, XrefRangeEnd = 1350823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessTerminal_HMS_F_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(raw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_HMS_F_D_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E23 RID: 20003 RVA: 0x001A8240 File Offset: 0x001A6440
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1350891, RefRangeEnd = 1350892, XrefRangeStart = 1350824, XrefRangeEnd = 1350891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessTerminal_HM_S_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(raw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_HM_S_D_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E24 RID: 20004 RVA: 0x001A82C0 File Offset: 0x001A64C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350892, XrefRangeEnd = 1350912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessTerminal_HM(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(raw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_HM_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E25 RID: 20005 RVA: 0x001A8340 File Offset: 0x001A6540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350912, XrefRangeEnd = 1350932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessTerminal_D(ref TimeSpanParse.TimeSpanRawInfo raw, TimeSpanParse.TimeSpanStandardStyles style, ref TimeSpanParse.TimeSpanResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(raw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_D_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E26 RID: 20006 RVA: 0x001A83C0 File Offset: 0x001A65C0
		// Note: this type is marked as 'beforefieldinit'.
		static TimeSpanParse()
		{
			Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "TimeSpanParse");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr);
			TimeSpanParse.NativeMethodInfoPtr_Pow10_Internal_Static_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673787);
			TimeSpanParse.NativeMethodInfoPtr_TryTimeToTicks_Private_Static_Boolean_Boolean_TimeSpanToken_TimeSpanToken_TimeSpanToken_TimeSpanToken_TimeSpanToken_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673788);
			TimeSpanParse.NativeMethodInfoPtr_Parse_Internal_Static_TimeSpan_ReadOnlySpan_1_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673789);
			TimeSpanParse.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_IFormatProvider_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673790);
			TimeSpanParse.NativeMethodInfoPtr_TryParseTimeSpan_Private_Static_Boolean_ReadOnlySpan_1_Char_TimeSpanStandardStyles_IFormatProvider_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673791);
			TimeSpanParse.NativeMethodInfoPtr_ProcessTerminalState_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673792);
			TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_DHMSF_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673793);
			TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_HMS_F_D_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673794);
			TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_HM_S_D_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673795);
			TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_HM_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673796);
			TimeSpanParse.NativeMethodInfoPtr_ProcessTerminal_D_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, 100673797);
		}

		// Token: 0x06004E27 RID: 20007 RVA: 0x0000215C File Offset: 0x0000035C
		public TimeSpanParse(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004261 RID: 16993
		private static readonly IntPtr NativeMethodInfoPtr_Pow10_Internal_Static_Int64_Int32_0;

		// Token: 0x04004262 RID: 16994
		private static readonly IntPtr NativeMethodInfoPtr_TryTimeToTicks_Private_Static_Boolean_Boolean_TimeSpanToken_TimeSpanToken_TimeSpanToken_TimeSpanToken_TimeSpanToken_byref_Int64_0;

		// Token: 0x04004263 RID: 16995
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Internal_Static_TimeSpan_ReadOnlySpan_1_Char_IFormatProvider_0;

		// Token: 0x04004264 RID: 16996
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_IFormatProvider_byref_TimeSpan_0;

		// Token: 0x04004265 RID: 16997
		private static readonly IntPtr NativeMethodInfoPtr_TryParseTimeSpan_Private_Static_Boolean_ReadOnlySpan_1_Char_TimeSpanStandardStyles_IFormatProvider_byref_TimeSpanResult_0;

		// Token: 0x04004266 RID: 16998
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTerminalState_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0;

		// Token: 0x04004267 RID: 16999
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTerminal_DHMSF_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0;

		// Token: 0x04004268 RID: 17000
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTerminal_HMS_F_D_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0;

		// Token: 0x04004269 RID: 17001
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTerminal_HM_S_D_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0;

		// Token: 0x0400426A RID: 17002
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTerminal_HM_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0;

		// Token: 0x0400426B RID: 17003
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTerminal_D_Private_Static_Boolean_byref_TimeSpanRawInfo_TimeSpanStandardStyles_byref_TimeSpanResult_0;

		// Token: 0x02000676 RID: 1654
		public enum ParseFailureKind : byte
		{
			// Token: 0x0400426D RID: 17005
			None,
			// Token: 0x0400426E RID: 17006
			ArgumentNull,
			// Token: 0x0400426F RID: 17007
			Format,
			// Token: 0x04004270 RID: 17008
			FormatWithParameter,
			// Token: 0x04004271 RID: 17009
			Overflow
		}

		// Token: 0x02000677 RID: 1655
		[Flags]
		public enum TimeSpanStandardStyles : byte
		{
			// Token: 0x04004273 RID: 17011
			None = 0,
			// Token: 0x04004274 RID: 17012
			Invariant = 1,
			// Token: 0x04004275 RID: 17013
			Localized = 2,
			// Token: 0x04004276 RID: 17014
			RequireFull = 4,
			// Token: 0x04004277 RID: 17015
			Any = 3
		}

		// Token: 0x02000678 RID: 1656
		[ObfuscatedName("System.Globalization.TimeSpanParse/TTT")]
		public enum EnumNPrivateSealedvaNoEnNuSe6vNuUnique : byte
		{
			// Token: 0x04004279 RID: 17017
			None,
			// Token: 0x0400427A RID: 17018
			End,
			// Token: 0x0400427B RID: 17019
			Num,
			// Token: 0x0400427C RID: 17020
			Sep,
			// Token: 0x0400427D RID: 17021
			NumOverflow
		}

		// Token: 0x02000679 RID: 1657
		public sealed class TimeSpanToken : ValueType
		{
			// Token: 0x06004E28 RID: 20008 RVA: 0x001A84CC File Offset: 0x001A66CC
			[CallerCount(0)]
			public unsafe TimeSpanToken(TimeSpanParse.EnumNPrivateSealedvaNoEnNuSe6vNuUnique type)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanToken.NativeMethodInfoPtr__ctor_Public_Void_EnumNPrivateSealedvaNoEnNuSe6vNuUnique_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004E29 RID: 20009 RVA: 0x001A8530 File Offset: 0x001A6730
			[CallerCount(0)]
			public unsafe TimeSpanToken(int number)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref number;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanToken.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004E2A RID: 20010 RVA: 0x001A8594 File Offset: 0x001A6794
			[CallerCount(0)]
			public unsafe TimeSpanToken(TimeSpanParse.EnumNPrivateSealedvaNoEnNuSe6vNuUnique type, int number, int leadingZeroes, ReadOnlySpan<char> separator)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref number;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leadingZeroes;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(separator));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanToken.NativeMethodInfoPtr__ctor_Public_Void_EnumNPrivateSealedvaNoEnNuSe6vNuUnique_Int32_Int32_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004E2B RID: 20011 RVA: 0x001A863C File Offset: 0x001A683C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350265, XrefRangeEnd = 1350266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsInvalidFraction()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanToken.NativeMethodInfoPtr_IsInvalidFraction_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06004E2C RID: 20012 RVA: 0x001A8694 File Offset: 0x001A6894
			// Note: this type is marked as 'beforefieldinit'.
			static TimeSpanToken()
			{
				Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, "TimeSpanToken");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr);
				TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__ttt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, "_ttt");
				TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__num = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, "_num");
				TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__zeroes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, "_zeroes");
				TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__sep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, "_sep");
				TimeSpanParse.TimeSpanToken.NativeMethodInfoPtr__ctor_Public_Void_EnumNPrivateSealedvaNoEnNuSe6vNuUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, 100673798);
				TimeSpanParse.TimeSpanToken.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, 100673799);
				TimeSpanParse.TimeSpanToken.NativeMethodInfoPtr__ctor_Public_Void_EnumNPrivateSealedvaNoEnNuSe6vNuUnique_Int32_Int32_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, 100673800);
				TimeSpanParse.TimeSpanToken.NativeMethodInfoPtr_IsInvalidFraction_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, 100673801);
			}

			// Token: 0x06004E2D RID: 20013 RVA: 0x00007B0B File Offset: 0x00005D0B
			public TimeSpanToken(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06004E2E RID: 20014 RVA: 0x001A875F File Offset: 0x001A695F
			public TimeSpanToken()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr))
			{
			}

			// Token: 0x17001309 RID: 4873
			// (get) Token: 0x06004E2F RID: 20015 RVA: 0x001A8774 File Offset: 0x001A6974
			// (set) Token: 0x06004E30 RID: 20016 RVA: 0x001A879C File Offset: 0x001A699C
			public unsafe TimeSpanParse.EnumNPrivateSealedvaNoEnNuSe6vNuUnique _ttt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__ttt);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__ttt)) = value;
				}
			}

			// Token: 0x1700130A RID: 4874
			// (get) Token: 0x06004E31 RID: 20017 RVA: 0x001A87C0 File Offset: 0x001A69C0
			// (set) Token: 0x06004E32 RID: 20018 RVA: 0x001A87E8 File Offset: 0x001A69E8
			public unsafe int _num
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__num);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__num)) = value;
				}
			}

			// Token: 0x1700130B RID: 4875
			// (get) Token: 0x06004E33 RID: 20019 RVA: 0x001A880C File Offset: 0x001A6A0C
			// (set) Token: 0x06004E34 RID: 20020 RVA: 0x001A8834 File Offset: 0x001A6A34
			public unsafe int _zeroes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__zeroes);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__zeroes)) = value;
				}
			}

			// Token: 0x1700130C RID: 4876
			// (get) Token: 0x06004E35 RID: 20021 RVA: 0x001A8858 File Offset: 0x001A6A58
			// (set) Token: 0x06004E36 RID: 20022 RVA: 0x001A888A File Offset: 0x001A6A8A
			public ReadOnlySpan<char> _sep
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__sep);
					return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanToken.NativeFieldInfoPtr__sep), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400427E RID: 17022
			private static readonly IntPtr NativeFieldInfoPtr__ttt;

			// Token: 0x0400427F RID: 17023
			private static readonly IntPtr NativeFieldInfoPtr__num;

			// Token: 0x04004280 RID: 17024
			private static readonly IntPtr NativeFieldInfoPtr__zeroes;

			// Token: 0x04004281 RID: 17025
			private static readonly IntPtr NativeFieldInfoPtr__sep;

			// Token: 0x04004282 RID: 17026
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EnumNPrivateSealedvaNoEnNuSe6vNuUnique_0;

			// Token: 0x04004283 RID: 17027
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04004284 RID: 17028
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EnumNPrivateSealedvaNoEnNuSe6vNuUnique_Int32_Int32_ReadOnlySpan_1_Char_0;

			// Token: 0x04004285 RID: 17029
			private static readonly IntPtr NativeMethodInfoPtr_IsInvalidFraction_Public_Boolean_0;
		}

		// Token: 0x0200067A RID: 1658
		public sealed class TimeSpanTokenizer : ValueType
		{
			// Token: 0x06004E37 RID: 20023 RVA: 0x001A88C0 File Offset: 0x001A6AC0
			[CallerCount(0)]
			public unsafe TimeSpanTokenizer(ReadOnlySpan<char> input)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanTokenizer.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004E38 RID: 20024 RVA: 0x001A892C File Offset: 0x001A6B2C
			[CallerCount(0)]
			public unsafe TimeSpanTokenizer(ReadOnlySpan<char> input, int startPosition)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanTokenizer.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004E39 RID: 20025 RVA: 0x001A89AC File Offset: 0x001A6BAC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1350272, RefRangeEnd = 1350274, XrefRangeStart = 1350266, XrefRangeEnd = 1350272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimeSpanParse.TimeSpanToken GetNextToken()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanTokenizer.NativeMethodInfoPtr_GetNextToken_Internal_TimeSpanToken_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new TimeSpanParse.TimeSpanToken(intPtr);
			}

			// Token: 0x06004E3A RID: 20026 RVA: 0x001A89FC File Offset: 0x001A6BFC
			// Note: this type is marked as 'beforefieldinit'.
			static TimeSpanTokenizer()
			{
				Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, "TimeSpanTokenizer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr);
				TimeSpanParse.TimeSpanTokenizer.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr, "_value");
				TimeSpanParse.TimeSpanTokenizer.NativeFieldInfoPtr__pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr, "_pos");
				TimeSpanParse.TimeSpanTokenizer.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr, 100673802);
				TimeSpanParse.TimeSpanTokenizer.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr, 100673803);
				TimeSpanParse.TimeSpanTokenizer.NativeMethodInfoPtr_GetNextToken_Internal_TimeSpanToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr, 100673804);
			}

			// Token: 0x06004E3B RID: 20027 RVA: 0x00007B0B File Offset: 0x00005D0B
			public TimeSpanTokenizer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06004E3C RID: 20028 RVA: 0x001A8A8B File Offset: 0x001A6C8B
			public TimeSpanTokenizer()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanParse.TimeSpanTokenizer>.NativeClassPtr))
			{
			}

			// Token: 0x1700130D RID: 4877
			// (get) Token: 0x06004E3D RID: 20029 RVA: 0x001A8AA0 File Offset: 0x001A6CA0
			// (set) Token: 0x06004E3E RID: 20030 RVA: 0x001A8AD2 File Offset: 0x001A6CD2
			public ReadOnlySpan<char> _value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanTokenizer.NativeFieldInfoPtr__value);
					return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanTokenizer.NativeFieldInfoPtr__value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700130E RID: 4878
			// (get) Token: 0x06004E3F RID: 20031 RVA: 0x001A8B08 File Offset: 0x001A6D08
			// (set) Token: 0x06004E40 RID: 20032 RVA: 0x001A8B30 File Offset: 0x001A6D30
			public unsafe int _pos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanTokenizer.NativeFieldInfoPtr__pos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanTokenizer.NativeFieldInfoPtr__pos)) = value;
				}
			}

			// Token: 0x04004286 RID: 17030
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x04004287 RID: 17031
			private static readonly IntPtr NativeFieldInfoPtr__pos;

			// Token: 0x04004288 RID: 17032
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_0;

			// Token: 0x04004289 RID: 17033
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_Int32_0;

			// Token: 0x0400428A RID: 17034
			private static readonly IntPtr NativeMethodInfoPtr_GetNextToken_Internal_TimeSpanToken_0;
		}

		// Token: 0x0200067B RID: 1659
		public sealed class TimeSpanRawInfo : ValueType
		{
			// Token: 0x17001324 RID: 4900
			// (get) Token: 0x06004E41 RID: 20033 RVA: 0x001A8B54 File Offset: 0x001A6D54
			public unsafe TimeSpanFormat.FormatLiterals PositiveInvariant
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350274, XrefRangeEnd = 1350278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_get_PositiveInvariant_Internal_get_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new TimeSpanFormat.FormatLiterals(intPtr);
				}
			}

			// Token: 0x17001325 RID: 4901
			// (get) Token: 0x06004E42 RID: 20034 RVA: 0x001A8BA4 File Offset: 0x001A6DA4
			public unsafe TimeSpanFormat.FormatLiterals NegativeInvariant
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350278, XrefRangeEnd = 1350282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_get_NegativeInvariant_Internal_get_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new TimeSpanFormat.FormatLiterals(intPtr);
				}
			}

			// Token: 0x17001326 RID: 4902
			// (get) Token: 0x06004E43 RID: 20035 RVA: 0x001A8BF4 File Offset: 0x001A6DF4
			public unsafe TimeSpanFormat.FormatLiterals PositiveLocalized
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 1350286, RefRangeEnd = 1350297, XrefRangeStart = 1350282, XrefRangeEnd = 1350286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_get_PositiveLocalized_Internal_get_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new TimeSpanFormat.FormatLiterals(intPtr);
				}
			}

			// Token: 0x17001327 RID: 4903
			// (get) Token: 0x06004E44 RID: 20036 RVA: 0x001A8C44 File Offset: 0x001A6E44
			public unsafe TimeSpanFormat.FormatLiterals NegativeLocalized
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 1350301, RefRangeEnd = 1350312, XrefRangeStart = 1350297, XrefRangeEnd = 1350301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_get_NegativeLocalized_Internal_get_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new TimeSpanFormat.FormatLiterals(intPtr);
				}
			}

			// Token: 0x06004E45 RID: 20037 RVA: 0x001A8C94 File Offset: 0x001A6E94
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1350333, RefRangeEnd = 1350337, XrefRangeStart = 1350312, XrefRangeEnd = 1350333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FullAppCompatMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pattern));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullAppCompatMatch_Internal_Boolean_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004E46 RID: 20038 RVA: 0x001A8D08 File Offset: 0x001A6F08
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1350354, RefRangeEnd = 1350358, XrefRangeStart = 1350337, XrefRangeEnd = 1350354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool PartialAppCompatMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pattern));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_PartialAppCompatMatch_Internal_Boolean_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004E47 RID: 20039 RVA: 0x001A8D7C File Offset: 0x001A6F7C
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1350383, RefRangeEnd = 1350387, XrefRangeStart = 1350358, XrefRangeEnd = 1350383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FullMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pattern));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullMatch_Internal_Boolean_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004E48 RID: 20040 RVA: 0x001A8DF0 File Offset: 0x001A6FF0
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1350395, RefRangeEnd = 1350399, XrefRangeStart = 1350387, XrefRangeEnd = 1350395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FullDMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pattern));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullDMatch_Internal_Boolean_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004E49 RID: 20041 RVA: 0x001A8E64 File Offset: 0x001A7064
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1350412, RefRangeEnd = 1350416, XrefRangeStart = 1350399, XrefRangeEnd = 1350412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FullHMMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pattern));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullHMMatch_Internal_Boolean_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004E4A RID: 20042 RVA: 0x001A8ED8 File Offset: 0x001A70D8
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1350433, RefRangeEnd = 1350437, XrefRangeStart = 1350416, XrefRangeEnd = 1350433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FullDHMMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pattern));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullDHMMatch_Internal_Boolean_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004E4B RID: 20043 RVA: 0x001A8F4C File Offset: 0x001A714C
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1350454, RefRangeEnd = 1350458, XrefRangeStart = 1350437, XrefRangeEnd = 1350454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FullHMSMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pattern));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullHMSMatch_Internal_Boolean_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004E4C RID: 20044 RVA: 0x001A8FC0 File Offset: 0x001A71C0
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1350479, RefRangeEnd = 1350483, XrefRangeStart = 1350458, XrefRangeEnd = 1350479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FullDHMSMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pattern));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullDHMSMatch_Internal_Boolean_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004E4D RID: 20045 RVA: 0x001A9034 File Offset: 0x001A7234
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1350504, RefRangeEnd = 1350508, XrefRangeStart = 1350483, XrefRangeEnd = 1350504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool FullHMSFMatch(TimeSpanFormat.FormatLiterals pattern)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pattern));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullHMSFMatch_Internal_Boolean_FormatLiterals_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004E4E RID: 20046 RVA: 0x001A90A8 File Offset: 0x001A72A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350508, XrefRangeEnd = 1350510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Init(DateTimeFormatInfo dtfi)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_Init_Internal_Void_DateTimeFormatInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004E4F RID: 20047 RVA: 0x001A9108 File Offset: 0x001A7308
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1350519, RefRangeEnd = 1350522, XrefRangeStart = 1350510, XrefRangeEnd = 1350519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ProcessToken(ref TimeSpanParse.TimeSpanToken tok, ref TimeSpanParse.TimeSpanResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(tok);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_ProcessToken_Internal_Boolean_byref_TimeSpanToken_byref_TimeSpanResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06004E50 RID: 20048 RVA: 0x001A918C File Offset: 0x001A738C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1350523, RefRangeEnd = 1350524, XrefRangeStart = 1350522, XrefRangeEnd = 1350523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AddSep(ReadOnlySpan<char> sep, ref TimeSpanParse.TimeSpanResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sep));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_AddSep_Private_Boolean_ReadOnlySpan_1_Char_byref_TimeSpanResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06004E51 RID: 20049 RVA: 0x001A9214 File Offset: 0x001A7414
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350524, XrefRangeEnd = 1350525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AddNum(TimeSpanParse.TimeSpanToken num, ref TimeSpanParse.TimeSpanResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(num));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_AddNum_Private_Boolean_TimeSpanToken_byref_TimeSpanResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06004E52 RID: 20050 RVA: 0x001A929C File Offset: 0x001A749C
			// Note: this type is marked as 'beforefieldinit'.
			static TimeSpanRawInfo()
			{
				Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, "TimeSpanRawInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr);
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__lastSeenTTT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_lastSeenTTT");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__tokenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_tokenCount");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__sepCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_sepCount");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_numCount");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__posLoc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_posLoc");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__negLoc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_negLoc");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__posLocInit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_posLocInit");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__negLocInit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_negLocInit");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__fullPosPattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_fullPosPattern");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__fullNegPattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_fullNegPattern");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_numbers0");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_numbers1");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_numbers2");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_numbers3");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_numbers4");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_literals0");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_literals1");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_literals2");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_literals3");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_literals4");
				TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, "_literals5");
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_get_PositiveInvariant_Internal_get_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673805);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_get_NegativeInvariant_Internal_get_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673806);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_get_PositiveLocalized_Internal_get_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673807);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_get_NegativeLocalized_Internal_get_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673808);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullAppCompatMatch_Internal_Boolean_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673809);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_PartialAppCompatMatch_Internal_Boolean_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673810);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullMatch_Internal_Boolean_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673811);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullDMatch_Internal_Boolean_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673812);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullHMMatch_Internal_Boolean_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673813);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullDHMMatch_Internal_Boolean_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673814);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullHMSMatch_Internal_Boolean_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673815);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullDHMSMatch_Internal_Boolean_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673816);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_FullHMSFMatch_Internal_Boolean_FormatLiterals_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673817);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_Init_Internal_Void_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673818);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_ProcessToken_Internal_Boolean_byref_TimeSpanToken_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673819);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_AddSep_Private_Boolean_ReadOnlySpan_1_Char_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673820);
				TimeSpanParse.TimeSpanRawInfo.NativeMethodInfoPtr_AddNum_Private_Boolean_TimeSpanToken_byref_TimeSpanResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr, 100673821);
			}

			// Token: 0x06004E53 RID: 20051 RVA: 0x00007B0B File Offset: 0x00005D0B
			public TimeSpanRawInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06004E54 RID: 20052 RVA: 0x001A95BF File Offset: 0x001A77BF
			public TimeSpanRawInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanParse.TimeSpanRawInfo>.NativeClassPtr))
			{
			}

			// Token: 0x1700130F RID: 4879
			// (get) Token: 0x06004E55 RID: 20053 RVA: 0x001A95D4 File Offset: 0x001A77D4
			// (set) Token: 0x06004E56 RID: 20054 RVA: 0x001A95FC File Offset: 0x001A77FC
			public unsafe TimeSpanParse.EnumNPrivateSealedvaNoEnNuSe6vNuUnique _lastSeenTTT
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__lastSeenTTT);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__lastSeenTTT)) = value;
				}
			}

			// Token: 0x17001310 RID: 4880
			// (get) Token: 0x06004E57 RID: 20055 RVA: 0x001A9620 File Offset: 0x001A7820
			// (set) Token: 0x06004E58 RID: 20056 RVA: 0x001A9648 File Offset: 0x001A7848
			public unsafe int _tokenCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__tokenCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__tokenCount)) = value;
				}
			}

			// Token: 0x17001311 RID: 4881
			// (get) Token: 0x06004E59 RID: 20057 RVA: 0x001A966C File Offset: 0x001A786C
			// (set) Token: 0x06004E5A RID: 20058 RVA: 0x001A9694 File Offset: 0x001A7894
			public unsafe int _sepCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__sepCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__sepCount)) = value;
				}
			}

			// Token: 0x17001312 RID: 4882
			// (get) Token: 0x06004E5B RID: 20059 RVA: 0x001A96B8 File Offset: 0x001A78B8
			// (set) Token: 0x06004E5C RID: 20060 RVA: 0x001A96E0 File Offset: 0x001A78E0
			public unsafe int _numCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numCount)) = value;
				}
			}

			// Token: 0x17001313 RID: 4883
			// (get) Token: 0x06004E5D RID: 20061 RVA: 0x001A9704 File Offset: 0x001A7904
			// (set) Token: 0x06004E5E RID: 20062 RVA: 0x001A9736 File Offset: 0x001A7936
			public TimeSpanFormat.FormatLiterals _posLoc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__posLoc);
					return new TimeSpanFormat.FormatLiterals(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__posLoc), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001314 RID: 4884
			// (get) Token: 0x06004E5F RID: 20063 RVA: 0x001A976C File Offset: 0x001A796C
			// (set) Token: 0x06004E60 RID: 20064 RVA: 0x001A979E File Offset: 0x001A799E
			public TimeSpanFormat.FormatLiterals _negLoc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__negLoc);
					return new TimeSpanFormat.FormatLiterals(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__negLoc), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeSpanFormat.FormatLiterals>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001315 RID: 4885
			// (get) Token: 0x06004E61 RID: 20065 RVA: 0x001A97D4 File Offset: 0x001A79D4
			// (set) Token: 0x06004E62 RID: 20066 RVA: 0x001A97FC File Offset: 0x001A79FC
			public unsafe bool _posLocInit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__posLocInit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__posLocInit)) = value;
				}
			}

			// Token: 0x17001316 RID: 4886
			// (get) Token: 0x06004E63 RID: 20067 RVA: 0x001A9820 File Offset: 0x001A7A20
			// (set) Token: 0x06004E64 RID: 20068 RVA: 0x001A9848 File Offset: 0x001A7A48
			public unsafe bool _negLocInit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__negLocInit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__negLocInit)) = value;
				}
			}

			// Token: 0x17001317 RID: 4887
			// (get) Token: 0x06004E65 RID: 20069 RVA: 0x001A986C File Offset: 0x001A7A6C
			// (set) Token: 0x06004E66 RID: 20070 RVA: 0x001A9895 File Offset: 0x001A7A95
			public unsafe string _fullPosPattern
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__fullPosPattern);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__fullPosPattern), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001318 RID: 4888
			// (get) Token: 0x06004E67 RID: 20071 RVA: 0x001A98BC File Offset: 0x001A7ABC
			// (set) Token: 0x06004E68 RID: 20072 RVA: 0x001A98E5 File Offset: 0x001A7AE5
			public unsafe string _fullNegPattern
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__fullNegPattern);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__fullNegPattern), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001319 RID: 4889
			// (get) Token: 0x06004E69 RID: 20073 RVA: 0x001A990C File Offset: 0x001A7B0C
			// (set) Token: 0x06004E6A RID: 20074 RVA: 0x001A993E File Offset: 0x001A7B3E
			public TimeSpanParse.TimeSpanToken _numbers0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers0);
					return new TimeSpanParse.TimeSpanToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700131A RID: 4890
			// (get) Token: 0x06004E6B RID: 20075 RVA: 0x001A9974 File Offset: 0x001A7B74
			// (set) Token: 0x06004E6C RID: 20076 RVA: 0x001A99A6 File Offset: 0x001A7BA6
			public TimeSpanParse.TimeSpanToken _numbers1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers1);
					return new TimeSpanParse.TimeSpanToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700131B RID: 4891
			// (get) Token: 0x06004E6D RID: 20077 RVA: 0x001A99DC File Offset: 0x001A7BDC
			// (set) Token: 0x06004E6E RID: 20078 RVA: 0x001A9A0E File Offset: 0x001A7C0E
			public TimeSpanParse.TimeSpanToken _numbers2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers2);
					return new TimeSpanParse.TimeSpanToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700131C RID: 4892
			// (get) Token: 0x06004E6F RID: 20079 RVA: 0x001A9A44 File Offset: 0x001A7C44
			// (set) Token: 0x06004E70 RID: 20080 RVA: 0x001A9A76 File Offset: 0x001A7C76
			public TimeSpanParse.TimeSpanToken _numbers3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers3);
					return new TimeSpanParse.TimeSpanToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers3), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700131D RID: 4893
			// (get) Token: 0x06004E71 RID: 20081 RVA: 0x001A9AAC File Offset: 0x001A7CAC
			// (set) Token: 0x06004E72 RID: 20082 RVA: 0x001A9ADE File Offset: 0x001A7CDE
			public TimeSpanParse.TimeSpanToken _numbers4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers4);
					return new TimeSpanParse.TimeSpanToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__numbers4), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeSpanParse.TimeSpanToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700131E RID: 4894
			// (get) Token: 0x06004E73 RID: 20083 RVA: 0x001A9B14 File Offset: 0x001A7D14
			// (set) Token: 0x06004E74 RID: 20084 RVA: 0x001A9B46 File Offset: 0x001A7D46
			public ReadOnlySpan<char> _literals0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals0);
					return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700131F RID: 4895
			// (get) Token: 0x06004E75 RID: 20085 RVA: 0x001A9B7C File Offset: 0x001A7D7C
			// (set) Token: 0x06004E76 RID: 20086 RVA: 0x001A9BAE File Offset: 0x001A7DAE
			public ReadOnlySpan<char> _literals1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals1);
					return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001320 RID: 4896
			// (get) Token: 0x06004E77 RID: 20087 RVA: 0x001A9BE4 File Offset: 0x001A7DE4
			// (set) Token: 0x06004E78 RID: 20088 RVA: 0x001A9C16 File Offset: 0x001A7E16
			public ReadOnlySpan<char> _literals2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals2);
					return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001321 RID: 4897
			// (get) Token: 0x06004E79 RID: 20089 RVA: 0x001A9C4C File Offset: 0x001A7E4C
			// (set) Token: 0x06004E7A RID: 20090 RVA: 0x001A9C7E File Offset: 0x001A7E7E
			public ReadOnlySpan<char> _literals3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals3);
					return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals3), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001322 RID: 4898
			// (get) Token: 0x06004E7B RID: 20091 RVA: 0x001A9CB4 File Offset: 0x001A7EB4
			// (set) Token: 0x06004E7C RID: 20092 RVA: 0x001A9CE6 File Offset: 0x001A7EE6
			public ReadOnlySpan<char> _literals4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals4);
					return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals4), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001323 RID: 4899
			// (get) Token: 0x06004E7D RID: 20093 RVA: 0x001A9D1C File Offset: 0x001A7F1C
			// (set) Token: 0x06004E7E RID: 20094 RVA: 0x001A9D4E File Offset: 0x001A7F4E
			public ReadOnlySpan<char> _literals5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals5);
					return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanParse.TimeSpanRawInfo.NativeFieldInfoPtr__literals5), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400428B RID: 17035
			private static readonly IntPtr NativeFieldInfoPtr__lastSeenTTT;

			// Token: 0x0400428C RID: 17036
			private static readonly IntPtr NativeFieldInfoPtr__tokenCount;

			// Token: 0x0400428D RID: 17037
			private static readonly IntPtr NativeFieldInfoPtr__sepCount;

			// Token: 0x0400428E RID: 17038
			private static readonly IntPtr NativeFieldInfoPtr__numCount;

			// Token: 0x0400428F RID: 17039
			private static readonly IntPtr NativeFieldInfoPtr__posLoc;

			// Token: 0x04004290 RID: 17040
			private static readonly IntPtr NativeFieldInfoPtr__negLoc;

			// Token: 0x04004291 RID: 17041
			private static readonly IntPtr NativeFieldInfoPtr__posLocInit;

			// Token: 0x04004292 RID: 17042
			private static readonly IntPtr NativeFieldInfoPtr__negLocInit;

			// Token: 0x04004293 RID: 17043
			private static readonly IntPtr NativeFieldInfoPtr__fullPosPattern;

			// Token: 0x04004294 RID: 17044
			private static readonly IntPtr NativeFieldInfoPtr__fullNegPattern;

			// Token: 0x04004295 RID: 17045
			private static readonly IntPtr NativeFieldInfoPtr__numbers0;

			// Token: 0x04004296 RID: 17046
			private static readonly IntPtr NativeFieldInfoPtr__numbers1;

			// Token: 0x04004297 RID: 17047
			private static readonly IntPtr NativeFieldInfoPtr__numbers2;

			// Token: 0x04004298 RID: 17048
			private static readonly IntPtr NativeFieldInfoPtr__numbers3;

			// Token: 0x04004299 RID: 17049
			private static readonly IntPtr NativeFieldInfoPtr__numbers4;

			// Token: 0x0400429A RID: 17050
			private static readonly IntPtr NativeFieldInfoPtr__literals0;

			// Token: 0x0400429B RID: 17051
			private static readonly IntPtr NativeFieldInfoPtr__literals1;

			// Token: 0x0400429C RID: 17052
			private static readonly IntPtr NativeFieldInfoPtr__literals2;

			// Token: 0x0400429D RID: 17053
			private static readonly IntPtr NativeFieldInfoPtr__literals3;

			// Token: 0x0400429E RID: 17054
			private static readonly IntPtr NativeFieldInfoPtr__literals4;

			// Token: 0x0400429F RID: 17055
			private static readonly IntPtr NativeFieldInfoPtr__literals5;

			// Token: 0x040042A0 RID: 17056
			private static readonly IntPtr NativeMethodInfoPtr_get_PositiveInvariant_Internal_get_FormatLiterals_0;

			// Token: 0x040042A1 RID: 17057
			private static readonly IntPtr NativeMethodInfoPtr_get_NegativeInvariant_Internal_get_FormatLiterals_0;

			// Token: 0x040042A2 RID: 17058
			private static readonly IntPtr NativeMethodInfoPtr_get_PositiveLocalized_Internal_get_FormatLiterals_0;

			// Token: 0x040042A3 RID: 17059
			private static readonly IntPtr NativeMethodInfoPtr_get_NegativeLocalized_Internal_get_FormatLiterals_0;

			// Token: 0x040042A4 RID: 17060
			private static readonly IntPtr NativeMethodInfoPtr_FullAppCompatMatch_Internal_Boolean_FormatLiterals_0;

			// Token: 0x040042A5 RID: 17061
			private static readonly IntPtr NativeMethodInfoPtr_PartialAppCompatMatch_Internal_Boolean_FormatLiterals_0;

			// Token: 0x040042A6 RID: 17062
			private static readonly IntPtr NativeMethodInfoPtr_FullMatch_Internal_Boolean_FormatLiterals_0;

			// Token: 0x040042A7 RID: 17063
			private static readonly IntPtr NativeMethodInfoPtr_FullDMatch_Internal_Boolean_FormatLiterals_0;

			// Token: 0x040042A8 RID: 17064
			private static readonly IntPtr NativeMethodInfoPtr_FullHMMatch_Internal_Boolean_FormatLiterals_0;

			// Token: 0x040042A9 RID: 17065
			private static readonly IntPtr NativeMethodInfoPtr_FullDHMMatch_Internal_Boolean_FormatLiterals_0;

			// Token: 0x040042AA RID: 17066
			private static readonly IntPtr NativeMethodInfoPtr_FullHMSMatch_Internal_Boolean_FormatLiterals_0;

			// Token: 0x040042AB RID: 17067
			private static readonly IntPtr NativeMethodInfoPtr_FullDHMSMatch_Internal_Boolean_FormatLiterals_0;

			// Token: 0x040042AC RID: 17068
			private static readonly IntPtr NativeMethodInfoPtr_FullHMSFMatch_Internal_Boolean_FormatLiterals_0;

			// Token: 0x040042AD RID: 17069
			private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_DateTimeFormatInfo_0;

			// Token: 0x040042AE RID: 17070
			private static readonly IntPtr NativeMethodInfoPtr_ProcessToken_Internal_Boolean_byref_TimeSpanToken_byref_TimeSpanResult_0;

			// Token: 0x040042AF RID: 17071
			private static readonly IntPtr NativeMethodInfoPtr_AddSep_Private_Boolean_ReadOnlySpan_1_Char_byref_TimeSpanResult_0;

			// Token: 0x040042B0 RID: 17072
			private static readonly IntPtr NativeMethodInfoPtr_AddNum_Private_Boolean_TimeSpanToken_byref_TimeSpanResult_0;
		}

		// Token: 0x0200067C RID: 1660
		[StructLayout(2)]
		public struct TimeSpanResult
		{
			// Token: 0x06004E7F RID: 20095 RVA: 0x001A9D84 File Offset: 0x001A7F84
			[CallerCount(0)]
			public unsafe TimeSpanResult(bool throwOnFailure)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref throwOnFailure;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanResult.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004E80 RID: 20096 RVA: 0x001A9DCC File Offset: 0x001A7FCC
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1350527, RefRangeEnd = 1350536, XrefRangeStart = 1350525, XrefRangeEnd = 1350527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool SetFailure(TimeSpanParse.ParseFailureKind kind, string resourceKey, Object messageArgument = null, string argumentName = null)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref kind;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(resourceKey);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(messageArgument);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(argumentName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanParse.TimeSpanResult.NativeMethodInfoPtr_SetFailure_Internal_Boolean_ParseFailureKind_String_Object_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06004E81 RID: 20097 RVA: 0x001A9E68 File Offset: 0x001A8068
			// Note: this type is marked as 'beforefieldinit'.
			static TimeSpanResult()
			{
				Il2CppClassPointerStore<TimeSpanParse.TimeSpanResult>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeSpanParse>.NativeClassPtr, "TimeSpanResult");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSpanParse.TimeSpanResult>.NativeClassPtr);
				TimeSpanParse.TimeSpanResult.NativeFieldInfoPtr_parsedTimeSpan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanResult>.NativeClassPtr, "parsedTimeSpan");
				TimeSpanParse.TimeSpanResult.NativeFieldInfoPtr__throwOnFailure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanParse.TimeSpanResult>.NativeClassPtr, "_throwOnFailure");
				TimeSpanParse.TimeSpanResult.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanResult>.NativeClassPtr, 100673822);
				TimeSpanParse.TimeSpanResult.NativeMethodInfoPtr_SetFailure_Internal_Boolean_ParseFailureKind_String_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanParse.TimeSpanResult>.NativeClassPtr, 100673823);
			}

			// Token: 0x06004E82 RID: 20098 RVA: 0x001A9EE3 File Offset: 0x001A80E3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeSpanParse.TimeSpanResult>.NativeClassPtr, ref this));
			}

			// Token: 0x040042B1 RID: 17073
			private static readonly IntPtr NativeFieldInfoPtr_parsedTimeSpan;

			// Token: 0x040042B2 RID: 17074
			private static readonly IntPtr NativeFieldInfoPtr__throwOnFailure;

			// Token: 0x040042B3 RID: 17075
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0;

			// Token: 0x040042B4 RID: 17076
			private static readonly IntPtr NativeMethodInfoPtr_SetFailure_Internal_Boolean_ParseFailureKind_String_Object_String_0;

			// Token: 0x040042B5 RID: 17077
			[FieldOffset(0)]
			public TimeSpan parsedTimeSpan;

			// Token: 0x040042B6 RID: 17078
			[FieldOffset(8)]
			[MarshalAs(4)]
			public readonly bool _throwOnFailure;
		}
	}
}
