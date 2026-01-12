using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004E0 RID: 1248
	[OriginalName("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "InternalParseTypeE")]
	public enum InternalParseTypeE
	{
		// Token: 0x04003338 RID: 13112
		Empty,
		// Token: 0x04003339 RID: 13113
		SerializedStreamHeader,
		// Token: 0x0400333A RID: 13114
		Object,
		// Token: 0x0400333B RID: 13115
		Member,
		// Token: 0x0400333C RID: 13116
		ObjectEnd,
		// Token: 0x0400333D RID: 13117
		MemberEnd,
		// Token: 0x0400333E RID: 13118
		Headers,
		// Token: 0x0400333F RID: 13119
		HeadersEnd,
		// Token: 0x04003340 RID: 13120
		SerializedStreamHeaderEnd,
		// Token: 0x04003341 RID: 13121
		Envelope,
		// Token: 0x04003342 RID: 13122
		EnvelopeEnd,
		// Token: 0x04003343 RID: 13123
		Body,
		// Token: 0x04003344 RID: 13124
		BodyEnd
	}
}
