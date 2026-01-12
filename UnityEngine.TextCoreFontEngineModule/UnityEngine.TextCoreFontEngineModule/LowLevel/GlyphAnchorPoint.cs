using System;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000054 RID: 84
	[Serializable]
	public struct GlyphAnchorPoint
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00008018 File Offset: 0x00006218
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x00008030 File Offset: 0x00006230
		public float xCoordinate
		{
			get
			{
				return this.m_XCoordinate;
			}
			set
			{
				this.m_XCoordinate = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000803C File Offset: 0x0000623C
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00008054 File Offset: 0x00006254
		public float yCoordinate
		{
			get
			{
				return this.m_YCoordinate;
			}
			set
			{
				this.m_YCoordinate = value;
			}
		}

		// Token: 0x0400014A RID: 330
		public float m_XCoordinate;

		// Token: 0x0400014B RID: 331
		public float m_YCoordinate;
	}
}
