using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics.Tracing
{
	// Token: 0x020006B1 RID: 1713
	[OriginalName("mscorlib.dll", "System.Diagnostics.Tracing", "EventOpcode")]
	public enum EventOpcode
	{
		// Token: 0x0400465D RID: 18013
		Info,
		// Token: 0x0400465E RID: 18014
		Start,
		// Token: 0x0400465F RID: 18015
		Stop,
		// Token: 0x04004660 RID: 18016
		DataCollectionStart,
		// Token: 0x04004661 RID: 18017
		DataCollectionStop,
		// Token: 0x04004662 RID: 18018
		Extension,
		// Token: 0x04004663 RID: 18019
		Reply,
		// Token: 0x04004664 RID: 18020
		Resume,
		// Token: 0x04004665 RID: 18021
		Suspend,
		// Token: 0x04004666 RID: 18022
		Send,
		// Token: 0x04004667 RID: 18023
		Receive = 240
	}
}
