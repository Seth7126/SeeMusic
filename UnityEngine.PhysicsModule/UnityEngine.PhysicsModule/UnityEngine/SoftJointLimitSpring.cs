using System;

namespace UnityEngine
{
	// Token: 0x020001ED RID: 493
	public struct SoftJointLimitSpring
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0000D0C8 File Offset: 0x0000B2C8
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
		public float spring
		{
			get
			{
				return this.m_Spring;
			}
			set
			{
				this.m_Spring = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x0000D0EC File Offset: 0x0000B2EC
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x0000D104 File Offset: 0x0000B304
		public float damper
		{
			get
			{
				return this.m_Damper;
			}
			set
			{
				this.m_Damper = value;
			}
		}

		// Token: 0x040002D9 RID: 729
		public float m_Spring;

		// Token: 0x040002DA RID: 730
		public float m_Damper;
	}
}
