using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net
{
	// Token: 0x0200018D RID: 397
	[OriginalName("System.dll", "System.Net", "SecurityProtocolType")]
	[Flags]
	public enum SecurityProtocolType
	{
		// Token: 0x0400133A RID: 4922
		SystemDefault = 0,
		// Token: 0x0400133B RID: 4923
		Ssl3 = 48,
		// Token: 0x0400133C RID: 4924
		Tls = 192,
		// Token: 0x0400133D RID: 4925
		Tls11 = 768,
		// Token: 0x0400133E RID: 4926
		Tls12 = 3072,
		// Token: 0x0400133F RID: 4927
		Tls13 = 12288
	}
}
