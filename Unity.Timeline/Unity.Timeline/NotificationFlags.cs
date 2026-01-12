using System;

namespace UnityEngine.Timeline
{
	// Token: 0x02000033 RID: 51
	[Flags]
	[Serializable]
	public enum NotificationFlags : short
	{
		// Token: 0x040002B1 RID: 689
		TriggerInEditMode = 1,
		// Token: 0x040002B2 RID: 690
		Retroactive = 2,
		// Token: 0x040002B3 RID: 691
		TriggerOnce = 4
	}
}
