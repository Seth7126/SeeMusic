using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;

namespace Il2CppSystem
{
	// Token: 0x020000F4 RID: 244
	public sealed class ParsingInfo : ValueType
	{
		// Token: 0x06000CF9 RID: 3321 RVA: 0x0004DE68 File Offset: 0x0004C068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230012, RefRangeEnd = 1230013, XrefRangeStart = 1230012, XrefRangeEnd = 1230012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsingInfo.NativeMethodInfoPtr_Init_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0004DEB0 File Offset: 0x0004C0B0
		// Note: this type is marked as 'beforefieldinit'.
		static ParsingInfo()
		{
			Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ParsingInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr);
			ParsingInfo.NativeFieldInfoPtr_calendar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, "calendar");
			ParsingInfo.NativeFieldInfoPtr_dayOfWeek = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, "dayOfWeek");
			ParsingInfo.NativeFieldInfoPtr_timeMark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, "timeMark");
			ParsingInfo.NativeFieldInfoPtr_fUseHour12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, "fUseHour12");
			ParsingInfo.NativeFieldInfoPtr_fUseTwoDigitYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, "fUseTwoDigitYear");
			ParsingInfo.NativeFieldInfoPtr_fAllowInnerWhite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, "fAllowInnerWhite");
			ParsingInfo.NativeFieldInfoPtr_fAllowTrailingWhite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, "fAllowTrailingWhite");
			ParsingInfo.NativeFieldInfoPtr_fCustomNumberParser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, "fCustomNumberParser");
			ParsingInfo.NativeFieldInfoPtr_parseNumberDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, "parseNumberDelegate");
			ParsingInfo.NativeMethodInfoPtr_Init_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr, 100665251);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ParsingInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0004DFA8 File Offset: 0x0004C1A8
		public ParsingInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsingInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x0004DFBC File Offset: 0x0004C1BC
		// (set) Token: 0x06000CFE RID: 3326 RVA: 0x0004DFF0 File Offset: 0x0004C1F0
		public unsafe Calendar calendar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_calendar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_calendar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x0004E018 File Offset: 0x0004C218
		// (set) Token: 0x06000D00 RID: 3328 RVA: 0x0004E040 File Offset: 0x0004C240
		public unsafe int dayOfWeek
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_dayOfWeek);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_dayOfWeek)) = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x0004E064 File Offset: 0x0004C264
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x0004E08C File Offset: 0x0004C28C
		public unsafe DateTimeParse.TM timeMark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_timeMark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_timeMark)) = value;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x0004E0B0 File Offset: 0x0004C2B0
		// (set) Token: 0x06000D04 RID: 3332 RVA: 0x0004E0D8 File Offset: 0x0004C2D8
		public unsafe bool fUseHour12
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fUseHour12);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fUseHour12)) = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x0004E0FC File Offset: 0x0004C2FC
		// (set) Token: 0x06000D06 RID: 3334 RVA: 0x0004E124 File Offset: 0x0004C324
		public unsafe bool fUseTwoDigitYear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fUseTwoDigitYear);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fUseTwoDigitYear)) = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x0004E148 File Offset: 0x0004C348
		// (set) Token: 0x06000D08 RID: 3336 RVA: 0x0004E170 File Offset: 0x0004C370
		public unsafe bool fAllowInnerWhite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fAllowInnerWhite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fAllowInnerWhite)) = value;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x0004E194 File Offset: 0x0004C394
		// (set) Token: 0x06000D0A RID: 3338 RVA: 0x0004E1BC File Offset: 0x0004C3BC
		public unsafe bool fAllowTrailingWhite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fAllowTrailingWhite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fAllowTrailingWhite)) = value;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x0004E1E0 File Offset: 0x0004C3E0
		// (set) Token: 0x06000D0C RID: 3340 RVA: 0x0004E208 File Offset: 0x0004C408
		public unsafe bool fCustomNumberParser
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fCustomNumberParser);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_fCustomNumberParser)) = value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x0004E22C File Offset: 0x0004C42C
		// (set) Token: 0x06000D0E RID: 3342 RVA: 0x0004E260 File Offset: 0x0004C460
		public unsafe DateTimeParse.MatchNumberDelegate parseNumberDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_parseNumberDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DateTimeParse.MatchNumberDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsingInfo.NativeFieldInfoPtr_parseNumberDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BF2 RID: 3058
		private static readonly IntPtr NativeFieldInfoPtr_calendar;

		// Token: 0x04000BF3 RID: 3059
		private static readonly IntPtr NativeFieldInfoPtr_dayOfWeek;

		// Token: 0x04000BF4 RID: 3060
		private static readonly IntPtr NativeFieldInfoPtr_timeMark;

		// Token: 0x04000BF5 RID: 3061
		private static readonly IntPtr NativeFieldInfoPtr_fUseHour12;

		// Token: 0x04000BF6 RID: 3062
		private static readonly IntPtr NativeFieldInfoPtr_fUseTwoDigitYear;

		// Token: 0x04000BF7 RID: 3063
		private static readonly IntPtr NativeFieldInfoPtr_fAllowInnerWhite;

		// Token: 0x04000BF8 RID: 3064
		private static readonly IntPtr NativeFieldInfoPtr_fAllowTrailingWhite;

		// Token: 0x04000BF9 RID: 3065
		private static readonly IntPtr NativeFieldInfoPtr_fCustomNumberParser;

		// Token: 0x04000BFA RID: 3066
		private static readonly IntPtr NativeFieldInfoPtr_parseNumberDelegate;

		// Token: 0x04000BFB RID: 3067
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_0;
	}
}
