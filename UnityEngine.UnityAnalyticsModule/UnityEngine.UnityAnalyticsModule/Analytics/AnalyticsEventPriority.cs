using System;

namespace UnityEngine.Analytics
{
	// Token: 0x0200006A RID: 106
	public enum AnalyticsEventPriority
	{
		// Token: 0x040000A0 RID: 160
		FlushQueueFlag = 1,
		// Token: 0x040000A1 RID: 161
		CacheImmediatelyFlag,
		// Token: 0x040000A2 RID: 162
		AllowInStopModeFlag = 4,
		// Token: 0x040000A3 RID: 163
		SendImmediateFlag = 8,
		// Token: 0x040000A4 RID: 164
		NoCachingFlag = 16,
		// Token: 0x040000A5 RID: 165
		NoRetryFlag = 32,
		// Token: 0x040000A6 RID: 166
		NormalPriorityEvent = 0,
		// Token: 0x040000A7 RID: 167
		NormalPriorityEvent_WithCaching = 2,
		// Token: 0x040000A8 RID: 168
		NormalPriorityEvent_NoRetryNoCaching = 48,
		// Token: 0x040000A9 RID: 169
		HighPriorityEvent = 1,
		// Token: 0x040000AA RID: 170
		HighPriorityEvent_InStopMode = 5,
		// Token: 0x040000AB RID: 171
		HighestPriorityEvent = 9,
		// Token: 0x040000AC RID: 172
		HighestPriorityEvent_NoRetryNoCaching = 49
	}
}
