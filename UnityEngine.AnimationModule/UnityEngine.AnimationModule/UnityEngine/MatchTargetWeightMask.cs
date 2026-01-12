using System;

namespace UnityEngine
{
	// Token: 0x020001D4 RID: 468
	public struct MatchTargetWeightMask
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x0000ECFC File Offset: 0x0000CEFC
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x0000ED14 File Offset: 0x0000CF14
		public Vector3 positionXYZWeight
		{
			get
			{
				return this.m_PositionXYZWeight;
			}
			set
			{
				this.m_PositionXYZWeight = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0000ED20 File Offset: 0x0000CF20
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x0000ED38 File Offset: 0x0000CF38
		public float rotationWeight
		{
			get
			{
				return this.m_RotationWeight;
			}
			set
			{
				this.m_RotationWeight = value;
			}
		}

		// Token: 0x04000389 RID: 905
		public Vector3 m_PositionXYZWeight;

		// Token: 0x0400038A RID: 906
		public float m_RotationWeight;
	}
}
