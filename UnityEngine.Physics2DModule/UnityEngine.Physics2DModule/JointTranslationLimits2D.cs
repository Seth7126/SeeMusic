using System;

namespace UnityEngine
{
	// Token: 0x02000139 RID: 313
	public struct JointTranslationLimits2D
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0000C098 File Offset: 0x0000A298
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		public float min
		{
			get
			{
				return this.m_LowerTranslation;
			}
			set
			{
				this.m_LowerTranslation = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0000C0BC File Offset: 0x0000A2BC
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0000C0D4 File Offset: 0x0000A2D4
		public float max
		{
			get
			{
				return this.m_UpperTranslation;
			}
			set
			{
				this.m_UpperTranslation = value;
			}
		}

		// Token: 0x040001E3 RID: 483
		public float m_LowerTranslation;

		// Token: 0x040001E4 RID: 484
		public float m_UpperTranslation;
	}
}
