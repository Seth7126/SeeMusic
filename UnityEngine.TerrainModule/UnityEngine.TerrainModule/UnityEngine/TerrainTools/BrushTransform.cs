using System;

namespace UnityEngine.TerrainTools
{
	// Token: 0x020000EA RID: 234
	public struct BrushTransform
	{
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00007C75 File Offset: 0x00005E75
		public Vector2 brushOrigin
		{
			get
			{
				return this.<brushOrigin>k__BackingField;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00007C7D File Offset: 0x00005E7D
		public Vector2 brushU
		{
			get
			{
				return this.<brushU>k__BackingField;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00007C85 File Offset: 0x00005E85
		public Vector2 brushV
		{
			get
			{
				return this.<brushV>k__BackingField;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00007C8D File Offset: 0x00005E8D
		public Vector2 targetOrigin
		{
			get
			{
				return this.<targetOrigin>k__BackingField;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00007C95 File Offset: 0x00005E95
		public Vector2 targetX
		{
			get
			{
				return this.<targetX>k__BackingField;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00007C9D File Offset: 0x00005E9D
		public Vector2 targetY
		{
			get
			{
				return this.<targetY>k__BackingField;
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00007CA8 File Offset: 0x00005EA8
		public Rect GetBrushXYBounds()
		{
			Vector2 vector = this.brushOrigin + this.brushU;
			Vector2 vector2 = this.brushOrigin + this.brushV;
			Vector2 vector3 = this.brushOrigin + this.brushU + this.brushV;
			float num = Mathf.Min(Mathf.Min(this.brushOrigin.x, vector.x), Mathf.Min(vector2.x, vector3.x));
			float num2 = Mathf.Max(Mathf.Max(this.brushOrigin.x, vector.x), Mathf.Max(vector2.x, vector3.x));
			float num3 = Mathf.Min(Mathf.Min(this.brushOrigin.y, vector.y), Mathf.Min(vector2.y, vector3.y));
			float num4 = Mathf.Max(Mathf.Max(this.brushOrigin.y, vector.y), Mathf.Max(vector2.y, vector3.y));
			return Rect.MinMaxRect(num, num3, num2, num4);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00007DC0 File Offset: 0x00005FC0
		public static BrushTransform FromRect(Rect brushRect)
		{
			Vector2 min = brushRect.min;
			Vector2 vector = new Vector2(brushRect.width, 0f);
			Vector2 vector2 = new Vector2(0f, brushRect.height);
			return new BrushTransform(min, vector, vector2);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00007E08 File Offset: 0x00006008
		public Vector2 ToBrushUV(Vector2 targetXY)
		{
			return targetXY.x * this.targetX + targetXY.y * this.targetY + this.targetOrigin;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00007E4C File Offset: 0x0000604C
		public Vector2 FromBrushUV(Vector2 brushUV)
		{
			return brushUV.x * this.brushU + brushUV.y * this.brushV + this.brushOrigin;
		}

		// Token: 0x04000149 RID: 329
		public readonly Vector2 <brushOrigin>k__BackingField;

		// Token: 0x0400014A RID: 330
		public readonly Vector2 <brushU>k__BackingField;

		// Token: 0x0400014B RID: 331
		public readonly Vector2 <brushV>k__BackingField;

		// Token: 0x0400014C RID: 332
		public readonly Vector2 <targetOrigin>k__BackingField;

		// Token: 0x0400014D RID: 333
		public readonly Vector2 <targetX>k__BackingField;

		// Token: 0x0400014E RID: 334
		public readonly Vector2 <targetY>k__BackingField;
	}
}
