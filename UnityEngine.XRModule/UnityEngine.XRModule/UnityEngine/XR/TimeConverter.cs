using System;

namespace UnityEngine.XR
{
	// Token: 0x02000080 RID: 128
	public static class TimeConverter
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00007B50 File Offset: 0x00005D50
		public static DateTime now
		{
			get
			{
				return DateTime.Now;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00002541 File Offset: 0x00000741
		public static long LocalDateTimeToUnixTimeMilliseconds(DateTime date)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00002541 File Offset: 0x00000741
		public static DateTime UnixTimeMillisecondsToLocalDateTime(long unixTimeInMilliseconds)
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
