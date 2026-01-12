using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMono.Btls
{
	// Token: 0x020000A2 RID: 162
	[OriginalName("System.dll", "Mono.Btls", "MonoBtlsX509TrustKind")]
	[Flags]
	public enum MonoBtlsX509TrustKind
	{
		// Token: 0x040004B4 RID: 1204
		EnumValue0 = 0,
		// Token: 0x040004B5 RID: 1205
		TRUST_CLIENT = 1,
		// Token: 0x040004B6 RID: 1206
		TRUST_SERVER = 2,
		// Token: 0x040004B7 RID: 1207
		TRUST_ALL = 4,
		// Token: 0x040004B8 RID: 1208
		REJECT_CLIENT = 32,
		// Token: 0x040004B9 RID: 1209
		REJECT_SERVER = 64,
		// Token: 0x040004BA RID: 1210
		REJECT_ALL = 128
	}
}
