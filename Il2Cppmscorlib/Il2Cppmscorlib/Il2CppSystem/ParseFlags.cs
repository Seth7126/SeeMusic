using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem
{
	// Token: 0x020000F2 RID: 242
	[OriginalName("mscorlib.dll", "System", "ParseFlags")]
	[Flags]
	public enum ParseFlags
	{
		// Token: 0x04000BC9 RID: 3017
		HaveYear = 1,
		// Token: 0x04000BCA RID: 3018
		HaveMonth = 2,
		// Token: 0x04000BCB RID: 3019
		HaveDay = 4,
		// Token: 0x04000BCC RID: 3020
		HaveHour = 8,
		// Token: 0x04000BCD RID: 3021
		HaveMinute = 16,
		// Token: 0x04000BCE RID: 3022
		HaveSecond = 32,
		// Token: 0x04000BCF RID: 3023
		HaveTime = 64,
		// Token: 0x04000BD0 RID: 3024
		HaveDate = 128,
		// Token: 0x04000BD1 RID: 3025
		TimeZoneUsed = 256,
		// Token: 0x04000BD2 RID: 3026
		TimeZoneUtc = 512,
		// Token: 0x04000BD3 RID: 3027
		ParsedMonthName = 1024,
		// Token: 0x04000BD4 RID: 3028
		CaptureOffset = 2048,
		// Token: 0x04000BD5 RID: 3029
		YearDefault = 4096,
		// Token: 0x04000BD6 RID: 3030
		Rfc1123Pattern = 8192,
		// Token: 0x04000BD7 RID: 3031
		UtcSortPattern = 16384
	}
}
