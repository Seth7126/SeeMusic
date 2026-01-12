using System;

namespace UnityEngine.AI
{
	// Token: 0x020000BC RID: 188
	public struct NavMeshHit
	{
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00004584 File Offset: 0x00002784
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0000459C File Offset: 0x0000279C
		public Vector3 position
		{
			get
			{
				return this.m_Position;
			}
			set
			{
				this.m_Position = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600027F RID: 639 RVA: 0x000045A8 File Offset: 0x000027A8
		// (set) Token: 0x06000280 RID: 640 RVA: 0x000045C0 File Offset: 0x000027C0
		public Vector3 normal
		{
			get
			{
				return this.m_Normal;
			}
			set
			{
				this.m_Normal = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000281 RID: 641 RVA: 0x000045CC File Offset: 0x000027CC
		// (set) Token: 0x06000282 RID: 642 RVA: 0x000045E4 File Offset: 0x000027E4
		public float distance
		{
			get
			{
				return this.m_Distance;
			}
			set
			{
				this.m_Distance = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000283 RID: 643 RVA: 0x000045F0 File Offset: 0x000027F0
		// (set) Token: 0x06000284 RID: 644 RVA: 0x00004608 File Offset: 0x00002808
		public int mask
		{
			get
			{
				return this.m_Mask;
			}
			set
			{
				this.m_Mask = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00004614 File Offset: 0x00002814
		// (set) Token: 0x06000286 RID: 646 RVA: 0x0000462F File Offset: 0x0000282F
		public bool hit
		{
			get
			{
				return this.m_Hit != 0;
			}
			set
			{
				this.m_Hit = (value ? 1 : 0);
			}
		}

		// Token: 0x040000FE RID: 254
		public Vector3 m_Position;

		// Token: 0x040000FF RID: 255
		public Vector3 m_Normal;

		// Token: 0x04000100 RID: 256
		public float m_Distance;

		// Token: 0x04000101 RID: 257
		public int m_Mask;

		// Token: 0x04000102 RID: 258
		public int m_Hit;
	}
}
