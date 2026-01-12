using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem
{
	// Token: 0x020000F5 RID: 245
	[OriginalName("mscorlib.dll", "System", "TokenType")]
	public enum TokenType
	{
		// Token: 0x04000BFD RID: 3069
		NumberToken = 1,
		// Token: 0x04000BFE RID: 3070
		YearNumberToken,
		// Token: 0x04000BFF RID: 3071
		Am,
		// Token: 0x04000C00 RID: 3072
		Pm,
		// Token: 0x04000C01 RID: 3073
		MonthToken,
		// Token: 0x04000C02 RID: 3074
		EndOfString,
		// Token: 0x04000C03 RID: 3075
		DayOfWeekToken,
		// Token: 0x04000C04 RID: 3076
		TimeZoneToken,
		// Token: 0x04000C05 RID: 3077
		EraToken,
		// Token: 0x04000C06 RID: 3078
		DateWordToken,
		// Token: 0x04000C07 RID: 3079
		UnknownToken,
		// Token: 0x04000C08 RID: 3080
		HebrewNumber,
		// Token: 0x04000C09 RID: 3081
		JapaneseEraToken,
		// Token: 0x04000C0A RID: 3082
		TEraToken,
		// Token: 0x04000C0B RID: 3083
		IgnorableSymbol,
		// Token: 0x04000C0C RID: 3084
		SEP_Unk = 256,
		// Token: 0x04000C0D RID: 3085
		SEP_End = 512,
		// Token: 0x04000C0E RID: 3086
		SEP_Space = 768,
		// Token: 0x04000C0F RID: 3087
		SEP_Am = 1024,
		// Token: 0x04000C10 RID: 3088
		SEP_Pm = 1280,
		// Token: 0x04000C11 RID: 3089
		SEP_Date = 1536,
		// Token: 0x04000C12 RID: 3090
		SEP_Time = 1792,
		// Token: 0x04000C13 RID: 3091
		SEP_YearSuff = 2048,
		// Token: 0x04000C14 RID: 3092
		SEP_MonthSuff = 2304,
		// Token: 0x04000C15 RID: 3093
		SEP_DaySuff = 2560,
		// Token: 0x04000C16 RID: 3094
		SEP_HourSuff = 2816,
		// Token: 0x04000C17 RID: 3095
		SEP_MinuteSuff = 3072,
		// Token: 0x04000C18 RID: 3096
		SEP_SecondSuff = 3328,
		// Token: 0x04000C19 RID: 3097
		SEP_LocalTimeMark = 3584,
		// Token: 0x04000C1A RID: 3098
		SEP_DateOrOffset = 3840,
		// Token: 0x04000C1B RID: 3099
		RegularTokenMask = 255,
		// Token: 0x04000C1C RID: 3100
		SeparatorTokenMask = 65280
	}
}
