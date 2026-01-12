using System;

namespace UnityEngine
{
	// Token: 0x02000168 RID: 360
	public struct SoftJointLimit
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0000B8FC File Offset: 0x00009AFC
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x000044A7 File Offset: 0x000026A7
		public float spring
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0000B914 File Offset: 0x00009B14
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x000044A7 File Offset: 0x000026A7
		public float damper
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0000B92C File Offset: 0x00009B2C
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0000B944 File Offset: 0x00009B44
		public float bouncyness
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

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0000B950 File Offset: 0x00009B50
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0000B968 File Offset: 0x00009B68
		public float limit
		{
			get
			{
				return this.m_Limit;
			}
			set
			{
				this.m_Limit = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0000B974 File Offset: 0x00009B74
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0000B944 File Offset: 0x00009B44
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

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0000B98C File Offset: 0x00009B8C
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0000B9A4 File Offset: 0x00009BA4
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

		// Token: 0x04000240 RID: 576
		public float m_Limit;

		// Token: 0x04000241 RID: 577
		public float m_Bounciness;

		// Token: 0x04000242 RID: 578
		public float m_ContactDistance;
	}
}
