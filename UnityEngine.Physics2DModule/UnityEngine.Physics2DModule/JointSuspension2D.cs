using System;

namespace UnityEngine
{
	// Token: 0x0200013B RID: 315
	public struct JointSuspension2D
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0000C128 File Offset: 0x0000A328
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0000C140 File Offset: 0x0000A340
		public float dampingRatio
		{
			get
			{
				return this.m_DampingRatio;
			}
			set
			{
				this.m_DampingRatio = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0000C14C File Offset: 0x0000A34C
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0000C164 File Offset: 0x0000A364
		public float frequency
		{
			get
			{
				return this.m_Frequency;
			}
			set
			{
				this.m_Frequency = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0000C170 File Offset: 0x0000A370
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x0000C188 File Offset: 0x0000A388
		public float angle
		{
			get
			{
				return this.m_Angle;
			}
			set
			{
				this.m_Angle = value;
			}
		}

		// Token: 0x040001E7 RID: 487
		public float m_DampingRatio;

		// Token: 0x040001E8 RID: 488
		public float m_Frequency;

		// Token: 0x040001E9 RID: 489
		public float m_Angle;
	}
}
