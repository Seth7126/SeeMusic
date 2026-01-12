using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E9 RID: 489
	public enum PropagationPhase
	{
		// Token: 0x040011C2 RID: 4546
		None,
		// Token: 0x040011C3 RID: 4547
		TrickleDown,
		// Token: 0x040011C4 RID: 4548
		AtTarget,
		// Token: 0x040011C5 RID: 4549
		DefaultActionAtTarget = 5,
		// Token: 0x040011C6 RID: 4550
		BubbleUp = 3,
		// Token: 0x040011C7 RID: 4551
		DefaultAction
	}
}
