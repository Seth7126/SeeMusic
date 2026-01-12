using System;

namespace UnityEngine.U2D
{
	// Token: 0x02000010 RID: 16
	public struct SpriteShapeSegment
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002274 File Offset: 0x00000474
		// (set) Token: 0x0600002C RID: 44 RVA: 0x0000228C File Offset: 0x0000048C
		public int geomIndex
		{
			get
			{
				return this.m_GeomIndex;
			}
			set
			{
				this.m_GeomIndex = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002298 File Offset: 0x00000498
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000022B0 File Offset: 0x000004B0
		public int indexCount
		{
			get
			{
				return this.m_IndexCount;
			}
			set
			{
				this.m_IndexCount = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000022BC File Offset: 0x000004BC
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000022D4 File Offset: 0x000004D4
		public int vertexCount
		{
			get
			{
				return this.m_VertexCount;
			}
			set
			{
				this.m_VertexCount = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000022E0 File Offset: 0x000004E0
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000022F8 File Offset: 0x000004F8
		public int spriteIndex
		{
			get
			{
				return this.m_SpriteIndex;
			}
			set
			{
				this.m_SpriteIndex = value;
			}
		}

		// Token: 0x04000014 RID: 20
		public int m_GeomIndex;

		// Token: 0x04000015 RID: 21
		public int m_IndexCount;

		// Token: 0x04000016 RID: 22
		public int m_VertexCount;

		// Token: 0x04000017 RID: 23
		public int m_SpriteIndex;
	}
}
