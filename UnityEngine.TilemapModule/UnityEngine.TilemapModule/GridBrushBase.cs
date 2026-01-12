using System;

namespace UnityEngine
{
	// Token: 0x0200005C RID: 92
	public abstract class GridBrushBase : ScriptableObject
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void Paint(GridLayout gridLayout, GameObject brushTarget, Vector3Int position)
		{
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void Erase(GridLayout gridLayout, GameObject brushTarget, Vector3Int position)
		{
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00005364 File Offset: 0x00003564
		public virtual void BoxFill(GridLayout gridLayout, GameObject brushTarget, BoundsInt position)
		{
			for (int i = position.zMin; i < position.zMax; i++)
			{
				for (int j = position.yMin; j < position.yMax; j++)
				{
					for (int k = position.xMin; k < position.xMax; k++)
					{
						this.Paint(gridLayout, brushTarget, new Vector3Int(k, j, i));
					}
				}
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000053E4 File Offset: 0x000035E4
		public virtual void BoxErase(GridLayout gridLayout, GameObject brushTarget, BoundsInt position)
		{
			for (int i = position.zMin; i < position.zMax; i++)
			{
				for (int j = position.yMin; j < position.yMax; j++)
				{
					for (int k = position.xMin; k < position.xMax; k++)
					{
						this.Erase(gridLayout, brushTarget, new Vector3Int(k, j, i));
					}
				}
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void Select(GridLayout gridLayout, GameObject brushTarget, BoundsInt position)
		{
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void FloodFill(GridLayout gridLayout, GameObject brushTarget, Vector3Int position)
		{
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void Rotate(GridBrushBase.RotationDirection direction, GridLayout.CellLayout layout)
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void Flip(GridBrushBase.FlipAxis flip, GridLayout.CellLayout layout)
		{
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void Pick(GridLayout gridLayout, GameObject brushTarget, BoundsInt position, Vector3Int pivot)
		{
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void Move(GridLayout gridLayout, GameObject brushTarget, BoundsInt from, BoundsInt to)
		{
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void MoveStart(GridLayout gridLayout, GameObject brushTarget, BoundsInt position)
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void MoveEnd(GridLayout gridLayout, GameObject brushTarget, BoundsInt position)
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void ChangeZPosition(int change)
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000535E File Offset: 0x0000355E
		public virtual void ResetZPosition()
		{
		}

		// Token: 0x0200005D RID: 93
		public enum Tool
		{
			// Token: 0x040000BF RID: 191
			Select,
			// Token: 0x040000C0 RID: 192
			Move,
			// Token: 0x040000C1 RID: 193
			Paint,
			// Token: 0x040000C2 RID: 194
			Box,
			// Token: 0x040000C3 RID: 195
			Pick,
			// Token: 0x040000C4 RID: 196
			Erase,
			// Token: 0x040000C5 RID: 197
			FloodFill
		}

		// Token: 0x0200005E RID: 94
		public enum RotationDirection
		{
			// Token: 0x040000C7 RID: 199
			Clockwise,
			// Token: 0x040000C8 RID: 200
			CounterClockwise
		}

		// Token: 0x0200005F RID: 95
		public enum FlipAxis
		{
			// Token: 0x040000CA RID: 202
			X,
			// Token: 0x040000CB RID: 203
			Y
		}
	}
}
