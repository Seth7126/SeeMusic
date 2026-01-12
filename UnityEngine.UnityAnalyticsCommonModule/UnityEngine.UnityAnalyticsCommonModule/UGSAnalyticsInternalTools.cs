using System;

namespace UnityEngine.Analytics
{
	// Token: 0x02000005 RID: 5
	public static class UGSAnalyticsInternalTools
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000020AD File Offset: 0x000002AD
		public static void SetPrivacyStatus(bool status)
		{
			AnalyticsCommon.ugsAnalyticsEnabled = status;
		}
	}
}
