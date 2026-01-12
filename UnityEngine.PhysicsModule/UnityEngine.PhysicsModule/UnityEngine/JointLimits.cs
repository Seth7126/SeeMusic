using System;

namespace UnityEngine
{
	// Token: 0x020001F1 RID: 497
	public struct JointLimits
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x0000D184 File Offset: 0x0000B384
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x0000D19C File Offset: 0x0000B39C
		public float min
		{
			get
			{
				return this.m_Min;
			}
			set
			{
				this.m_Min = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x0000D1A8 File Offset: 0x0000B3A8
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
		public float max
		{
			get
			{
				return this.m_Max;
			}
			set
			{
				this.m_Max = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0000D1CC File Offset: 0x0000B3CC
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x0000D1E4 File Offset: 0x0000B3E4
		public float bounciness
		{
			get
			{
				return this.m_Bounciness;
			}
			set
			{
				this.m_Bounciness = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0000D1F0 File Offset: 0x0000B3F0
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x0000D208 File Offset: 0x0000B408
		public float bounceMinVelocity
		{
			get
			{
				return this.m_BounceMinVelocity;
			}
			set
			{
				this.m_BounceMinVelocity = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0000D214 File Offset: 0x0000B414
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x0000D22C File Offset: 0x0000B42C
		public float contactDistance
		{
			get
			{
				return this.m_ContactDistance;
			}
			set
			{
				this.m_ContactDistance = value;
			}
		}

		// Token: 0x040002E5 RID: 741
		public float m_Min;

		// Token: 0x040002E6 RID: 742
		public float m_Max;

		// Token: 0x040002E7 RID: 743
		public float m_Bounciness;

		// Token: 0x040002E8 RID: 744
		public float m_BounceMinVelocity;

		// Token: 0x040002E9 RID: 745
		public float m_ContactDistance;

		// Token: 0x040002EA RID: 746
		public float minBounce;

		// Token: 0x040002EB RID: 747
		public float maxBounce;
	}
}
