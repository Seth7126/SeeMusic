using System;

namespace UnityEngine
{
	// Token: 0x02000027 RID: 39
	public struct AccelerationEvent
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00004318 File Offset: 0x00002518
		public Vector3 acceleration
		{
			get
			{
				return new Vector3(this.x, this.y, this.z);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004344 File Offset: 0x00002544
		public float deltaTime
		{
			get
			{
				return this.m_TimeDelta;
			}
		}

		// Token: 0x0400009B RID: 155
		public float x;

		// Token: 0x0400009C RID: 156
		public float y;

		// Token: 0x0400009D RID: 157
		public float z;

		// Token: 0x0400009E RID: 158
		public float m_TimeDelta;
	}
}
