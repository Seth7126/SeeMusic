using System;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000055 RID: 85
	[Serializable]
	public struct MarkPositionAdjustment
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00008060 File Offset: 0x00006260
		// (set) Token: 0x060001FD RID: 509 RVA: 0x00008078 File Offset: 0x00006278
		public float xPositionAdjustment
		{
			get
			{
				return this.m_XPositionAdjustment;
			}
			set
			{
				this.m_XPositionAdjustment = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00008084 File Offset: 0x00006284
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000809C File Offset: 0x0000629C
		public float yPositionAdjustment
		{
			get
			{
				return this.m_YPositionAdjustment;
			}
			set
			{
				this.m_YPositionAdjustment = value;
			}
		}

		// Token: 0x0400014C RID: 332
		public float m_XPositionAdjustment;

		// Token: 0x0400014D RID: 333
		public float m_YPositionAdjustment;
	}
}
