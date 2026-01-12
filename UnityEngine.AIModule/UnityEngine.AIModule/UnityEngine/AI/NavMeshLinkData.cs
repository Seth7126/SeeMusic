using System;

namespace UnityEngine.AI
{
	// Token: 0x020000C5 RID: 197
	public struct NavMeshLinkData
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00004820 File Offset: 0x00002A20
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x00004838 File Offset: 0x00002A38
		public Vector3 startPosition
		{
			get
			{
				return this.m_StartPosition;
			}
			set
			{
				this.m_StartPosition = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00004844 File Offset: 0x00002A44
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000485C File Offset: 0x00002A5C
		public Vector3 endPosition
		{
			get
			{
				return this.m_EndPosition;
			}
			set
			{
				this.m_EndPosition = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00004868 File Offset: 0x00002A68
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00004880 File Offset: 0x00002A80
		public float costModifier
		{
			get
			{
				return this.m_CostModifier;
			}
			set
			{
				this.m_CostModifier = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000488C File Offset: 0x00002A8C
		// (set) Token: 0x060002AC RID: 684 RVA: 0x000048A7 File Offset: 0x00002AA7
		public bool bidirectional
		{
			get
			{
				return this.m_Bidirectional != 0;
			}
			set
			{
				this.m_Bidirectional = (value ? 1 : 0);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002AD RID: 685 RVA: 0x000048B8 File Offset: 0x00002AB8
		// (set) Token: 0x060002AE RID: 686 RVA: 0x000048D0 File Offset: 0x00002AD0
		public float width
		{
			get
			{
				return this.m_Width;
			}
			set
			{
				this.m_Width = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002AF RID: 687 RVA: 0x000048DC File Offset: 0x00002ADC
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x000048F4 File Offset: 0x00002AF4
		public int area
		{
			get
			{
				return this.m_Area;
			}
			set
			{
				this.m_Area = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x00004900 File Offset: 0x00002B00
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x00004918 File Offset: 0x00002B18
		public int agentTypeID
		{
			get
			{
				return this.m_AgentTypeID;
			}
			set
			{
				this.m_AgentTypeID = value;
			}
		}

		// Token: 0x0400010A RID: 266
		public Vector3 m_StartPosition;

		// Token: 0x0400010B RID: 267
		public Vector3 m_EndPosition;

		// Token: 0x0400010C RID: 268
		public float m_CostModifier;

		// Token: 0x0400010D RID: 269
		public int m_Bidirectional;

		// Token: 0x0400010E RID: 270
		public float m_Width;

		// Token: 0x0400010F RID: 271
		public int m_Area;

		// Token: 0x04000110 RID: 272
		public int m_AgentTypeID;
	}
}
