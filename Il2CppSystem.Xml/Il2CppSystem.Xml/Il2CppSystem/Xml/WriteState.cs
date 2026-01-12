using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000081 RID: 129
	[OriginalName("System.Xml.dll", "System.Xml", "WriteState")]
	public enum WriteState
	{
		// Token: 0x04000A22 RID: 2594
		Start,
		// Token: 0x04000A23 RID: 2595
		Prolog,
		// Token: 0x04000A24 RID: 2596
		Element,
		// Token: 0x04000A25 RID: 2597
		Attribute,
		// Token: 0x04000A26 RID: 2598
		Content,
		// Token: 0x04000A27 RID: 2599
		Closed,
		// Token: 0x04000A28 RID: 2600
		Error
	}
}
