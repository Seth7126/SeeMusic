using System;

namespace UnityEngine
{
	// Token: 0x02000169 RID: 361
	public struct JointDrive
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0000B9B0 File Offset: 0x00009BB0
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x000044A7 File Offset: 0x000026A7
		public JointDriveMode mode
		{
			get
			{
				return JointDriveMode.None;
			}
			set
			{
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0000B9C4 File Offset: 0x00009BC4
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x0000B9DC File Offset: 0x00009BDC
		public float positionSpring
		{
			get
			{
				return this.m_PositionSpring;
			}
			set
			{
				this.m_PositionSpring = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0000B9E8 File Offset: 0x00009BE8
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0000BA00 File Offset: 0x00009C00
		public float positionDamper
		{
			get
			{
				return this.m_PositionDamper;
			}
			set
			{
				this.m_PositionDamper = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0000BA0C File Offset: 0x00009C0C
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x0000BA24 File Offset: 0x00009C24
		public float maximumForce
		{
			get
			{
				return this.m_MaximumForce;
			}
			set
			{
				this.m_MaximumForce = value;
			}
		}

		// Token: 0x04000243 RID: 579
		public float m_PositionSpring;

		// Token: 0x04000244 RID: 580
		public float m_PositionDamper;

		// Token: 0x04000245 RID: 581
		public float m_MaximumForce;
	}
}
