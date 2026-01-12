using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics.Tracing
{
	// Token: 0x020006B2 RID: 1714
	[OriginalName("mscorlib.dll", "System.Diagnostics.Tracing", "EventKeywords")]
	[Flags]
	public enum EventKeywords : long
	{
		// Token: 0x04004669 RID: 18025
		None = 0L,
		// Token: 0x0400466A RID: 18026
		All = -1L,
		// Token: 0x0400466B RID: 18027
		MicrosoftTelemetry = 562949953421312L,
		// Token: 0x0400466C RID: 18028
		WdiContext = 562949953421312L,
		// Token: 0x0400466D RID: 18029
		WdiDiagnostic = 1125899906842624L,
		// Token: 0x0400466E RID: 18030
		Sqm = 2251799813685248L,
		// Token: 0x0400466F RID: 18031
		AuditFailure = 4503599627370496L,
		// Token: 0x04004670 RID: 18032
		AuditSuccess = 9007199254740992L,
		// Token: 0x04004671 RID: 18033
		CorrelationHint = 4503599627370496L,
		// Token: 0x04004672 RID: 18034
		EventLogClassic = 36028797018963968L
	}
}
