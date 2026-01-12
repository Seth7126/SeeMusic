using System;

namespace UnityEngine
{
	// Token: 0x0200013A RID: 314
	public struct JointMotor2D
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0000C0E0 File Offset: 0x0000A2E0
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		public float motorSpeed
		{
			get
			{
				return this.m_MotorSpeed;
			}
			set
			{
				this.m_MotorSpeed = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0000C104 File Offset: 0x0000A304
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x0000C11C File Offset: 0x0000A31C
		public float maxMotorTorque
		{
			get
			{
				return this.m_MaximumMotorTorque;
			}
			set
			{
				this.m_MaximumMotorTorque = value;
			}
		}

		// Token: 0x040001E5 RID: 485
		public float m_MotorSpeed;

		// Token: 0x040001E6 RID: 486
		public float m_MaximumMotorTorque;
	}
}
