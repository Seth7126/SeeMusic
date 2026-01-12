using System;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000135 RID: 309
	public struct PhysicsShape2D
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000BCD4 File Offset: 0x00009ED4
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0000BCEC File Offset: 0x00009EEC
		public PhysicsShapeType2D shapeType
		{
			get
			{
				return this.m_ShapeType;
			}
			set
			{
				this.m_ShapeType = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0000BCF8 File Offset: 0x00009EF8
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0000BD10 File Offset: 0x00009F10
		public float radius
		{
			get
			{
				return this.m_Radius;
			}
			set
			{
				bool flag = value < 0f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("radius cannot be negative.");
				}
				bool flag2 = float.IsNaN(value) || float.IsInfinity(value);
				if (flag2)
				{
					throw new ArgumentException("radius contains an invalid value.");
				}
				this.m_Radius = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0000BD5C File Offset: 0x00009F5C
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x0000BD74 File Offset: 0x00009F74
		public int vertexStartIndex
		{
			get
			{
				return this.m_VertexStartIndex;
			}
			set
			{
				bool flag = value < 0;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("vertexStartIndex cannot be negative.");
				}
				this.m_VertexStartIndex = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0000BD9C File Offset: 0x00009F9C
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x0000BDB4 File Offset: 0x00009FB4
		public int vertexCount
		{
			get
			{
				return this.m_VertexCount;
			}
			set
			{
				bool flag = value < 1;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("vertexCount cannot be less than one.");
				}
				this.m_VertexCount = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0000BDDC File Offset: 0x00009FDC
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x0000BDF7 File Offset: 0x00009FF7
		public bool useAdjacentStart
		{
			get
			{
				return this.m_UseAdjacentStart != 0;
			}
			set
			{
				this.m_UseAdjacentStart = (value ? 1 : 0);
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0000BE08 File Offset: 0x0000A008
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x0000BE23 File Offset: 0x0000A023
		public bool useAdjacentEnd
		{
			get
			{
				return this.m_UseAdjacentEnd != 0;
			}
			set
			{
				this.m_UseAdjacentEnd = (value ? 1 : 0);
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0000BE34 File Offset: 0x0000A034
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0000BE4C File Offset: 0x0000A04C
		public Vector2 adjacentStart
		{
			get
			{
				return this.m_AdjacentStart;
			}
			set
			{
				bool flag = float.IsNaN(value.x) || float.IsNaN(value.y) || float.IsInfinity(value.x) || float.IsInfinity(value.y);
				if (flag)
				{
					throw new ArgumentException("adjacentStart contains an invalid value.");
				}
				this.m_AdjacentStart = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0000BEA8 File Offset: 0x0000A0A8
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		public Vector2 adjacentEnd
		{
			get
			{
				return this.m_AdjacentEnd;
			}
			set
			{
				bool flag = float.IsNaN(value.x) || float.IsNaN(value.y) || float.IsInfinity(value.x) || float.IsInfinity(value.y);
				if (flag)
				{
					throw new ArgumentException("adjacentEnd contains an invalid value.");
				}
				this.m_AdjacentEnd = value;
			}
		}

		// Token: 0x040001D4 RID: 468
		public PhysicsShapeType2D m_ShapeType;

		// Token: 0x040001D5 RID: 469
		public float m_Radius;

		// Token: 0x040001D6 RID: 470
		public int m_VertexStartIndex;

		// Token: 0x040001D7 RID: 471
		public int m_VertexCount;

		// Token: 0x040001D8 RID: 472
		public int m_UseAdjacentStart;

		// Token: 0x040001D9 RID: 473
		public int m_UseAdjacentEnd;

		// Token: 0x040001DA RID: 474
		public Vector2 m_AdjacentStart;

		// Token: 0x040001DB RID: 475
		public Vector2 m_AdjacentEnd;
	}
}
