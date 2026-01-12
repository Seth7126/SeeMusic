using System;

namespace UnityEngine.SocialPlatforms
{
	// Token: 0x02000006 RID: 6
	public static class ActivePlatform
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002144 File Offset: 0x00000344
		public static ISocialPlatform Instance
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000022D0 File Offset: 0x000004D0
		public static ISocialPlatform SelectSocialPlatform()
		{
			return new Local();
		}
	}
}
