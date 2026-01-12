using System;

namespace UnityEngine
{
	// Token: 0x02000137 RID: 311
	public struct ColliderDistance2D
	{
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0000BF80 File Offset: 0x0000A180
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x0000BF98 File Offset: 0x0000A198
		public Vector2 pointA
		{
			get
			{
				return this.m_PointA;
			}
			set
			{
				this.m_PointA = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0000BFA4 File Offset: 0x0000A1A4
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x0000BFBC File Offset: 0x0000A1BC
		public Vector2 pointB
		{
			get
			{
				return this.m_PointB;
			}
			set
			{
				this.m_PointB = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0000BFC8 File Offset: 0x0000A1C8
		public Vector2 normal
		{
			get
			{
				return this.m_Normal;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0000BFE0 File Offset: 0x0000A1E0
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x0000BFF8 File Offset: 0x0000A1F8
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0000C004 File Offset: 0x0000A204
		public bool isOverlapped
		{
			get
			{
				return this.m_Distance < 0f;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0000C024 File Offset: 0x0000A224
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x0000C03F File Offset: 0x0000A23F
		public bool isValid
		{
			get
			{
				return this.m_IsValid != 0;
			}
			set
			{
				this.m_IsValid = (value ? 1 : 0);
			}
		}

		// Token: 0x040001DC RID: 476
		public Vector2 m_PointA;

		// Token: 0x040001DD RID: 477
		public Vector2 m_PointB;

		// Token: 0x040001DE RID: 478
		public Vector2 m_Normal;

		// Token: 0x040001DF RID: 479
		public float m_Distance;

		// Token: 0x040001E0 RID: 480
		public int m_IsValid;
	}
}
