using System;

namespace UnityEngine
{
	// Token: 0x020001EF RID: 495
	public struct JointMotor
	{
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0000D110 File Offset: 0x0000B310
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x0000D128 File Offset: 0x0000B328
		public float targetVelocity
		{
			get
			{
				return this.m_TargetVelocity;
			}
			set
			{
				this.m_TargetVelocity = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0000D134 File Offset: 0x0000B334
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x0000D14C File Offset: 0x0000B34C
		public float force
		{
			get
			{
				return this.m_Force;
			}
			set
			{
				this.m_Force = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x0000D158 File Offset: 0x0000B358
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x0000D173 File Offset: 0x0000B373
		public bool freeSpin
		{
			get
			{
				return this.m_FreeSpin == 1;
			}
			set
			{
				this.m_FreeSpin = (value ? 1 : 0);
			}
		}

		// Token: 0x040002DF RID: 735
		public float m_TargetVelocity;

		// Token: 0x040002E0 RID: 736
		public float m_Force;

		// Token: 0x040002E1 RID: 737
		public int m_FreeSpin;
	}
}
