using System;

namespace UnityEngine
{
	// Token: 0x02000138 RID: 312
	public struct JointAngleLimits2D
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0000C050 File Offset: 0x0000A250
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0000C068 File Offset: 0x0000A268
		public float min
		{
			get
			{
				return this.m_LowerAngle;
			}
			set
			{
				this.m_LowerAngle = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0000C074 File Offset: 0x0000A274
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0000C08C File Offset: 0x0000A28C
		public float max
		{
			get
			{
				return this.m_UpperAngle;
			}
			set
			{
				this.m_UpperAngle = value;
			}
		}

		// Token: 0x040001E1 RID: 481
		public float m_LowerAngle;

		// Token: 0x040001E2 RID: 482
		public float m_UpperAngle;
	}
}
