using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000033 RID: 51
	[OriginalName("System.Net.Http.dll", "System.Net.Http.Headers", "HttpHeaderKind")]
	[Flags]
	public enum HttpHeaderKind
	{
		// Token: 0x040001BD RID: 445
		None = 0,
		// Token: 0x040001BE RID: 446
		Request = 1,
		// Token: 0x040001BF RID: 447
		Response = 2,
		// Token: 0x040001C0 RID: 448
		Content = 4
	}
}
