using System;

namespace UnityEngine
{
	// Token: 0x020000D0 RID: 208
	public struct PatchExtents
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00006CC8 File Offset: 0x00004EC8
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00006CE0 File Offset: 0x00004EE0
		public float min
		{
			get
			{
				return this.m_min;
			}
			set
			{
				this.m_min = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00006CEC File Offset: 0x00004EEC
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00006D04 File Offset: 0x00004F04
		public float max
		{
			get
			{
				return this.m_max;
			}
			set
			{
				this.m_max = value;
			}
		}

		// Token: 0x04000119 RID: 281
		public float m_min;

		// Token: 0x0400011A RID: 282
		public float m_max;
	}
}
