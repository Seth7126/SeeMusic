using System;

namespace UnityEngine
{
	// Token: 0x020001EC RID: 492
	public struct WheelFrictionCurve
	{
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x0000D014 File Offset: 0x0000B214
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x0000D02C File Offset: 0x0000B22C
		public float extremumSlip
		{
			get
			{
				return this.m_ExtremumSlip;
			}
			set
			{
				this.m_ExtremumSlip = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0000D038 File Offset: 0x0000B238
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x0000D050 File Offset: 0x0000B250
		public float extremumValue
		{
			get
			{
				return this.m_ExtremumValue;
			}
			set
			{
				this.m_ExtremumValue = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0000D05C File Offset: 0x0000B25C
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x0000D074 File Offset: 0x0000B274
		public float asymptoteSlip
		{
			get
			{
				return this.m_AsymptoteSlip;
			}
			set
			{
				this.m_AsymptoteSlip = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0000D080 File Offset: 0x0000B280
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x0000D098 File Offset: 0x0000B298
		public float asymptoteValue
		{
			get
			{
				return this.m_AsymptoteValue;
			}
			set
			{
				this.m_AsymptoteValue = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0000D0A4 File Offset: 0x0000B2A4
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x0000D0BC File Offset: 0x0000B2BC
		public float stiffness
		{
			get
			{
				return this.m_Stiffness;
			}
			set
			{
				this.m_Stiffness = value;
			}
		}

		// Token: 0x040002D4 RID: 724
		public float m_ExtremumSlip;

		// Token: 0x040002D5 RID: 725
		public float m_ExtremumValue;

		// Token: 0x040002D6 RID: 726
		public float m_AsymptoteSlip;

		// Token: 0x040002D7 RID: 727
		public float m_AsymptoteValue;

		// Token: 0x040002D8 RID: 728
		public float m_Stiffness;
	}
}
