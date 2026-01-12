using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x0200014A RID: 330
	public sealed class CompositeCollider2D : Collider2D
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0000C66A File Offset: 0x0000A86A
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0000C779 File Offset: 0x0000A979
		public CompositeCollider2D.GeometryType geometryType
		{
			get
			{
				return CompositeCollider2D.get_geometryTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CompositeCollider2D.set_geometryTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0000C78F File Offset: 0x0000A98F
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0000C7A1 File Offset: 0x0000A9A1
		public CompositeCollider2D.GenerationType generationType
		{
			get
			{
				return CompositeCollider2D.get_generationTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CompositeCollider2D.set_generationTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0000C7B7 File Offset: 0x0000A9B7
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x0000C7C9 File Offset: 0x0000A9C9
		public float vertexDistance
		{
			get
			{
				return CompositeCollider2D.get_vertexDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CompositeCollider2D.set_vertexDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0000C7DF File Offset: 0x0000A9DF
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x0000C7F1 File Offset: 0x0000A9F1
		public float edgeRadius
		{
			get
			{
				return CompositeCollider2D.get_edgeRadiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CompositeCollider2D.set_edgeRadiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0000C807 File Offset: 0x0000AA07
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x0000C819 File Offset: 0x0000AA19
		public float offsetDistance
		{
			get
			{
				return CompositeCollider2D.get_offsetDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CompositeCollider2D.set_offsetDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0000C82F File Offset: 0x0000AA2F
		public void GenerateGeometry()
		{
			CompositeCollider2D.GenerateGeometryDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0000C844 File Offset: 0x0000AA44
		public int GetPathPointCount(int index)
		{
			int num = this.pathCount - 1;
			bool flag = index < 0 || index > num;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Path index {0} must be in the range of 0 to {1}.", index, num));
			}
			return this.GetPathPointCount_Internal(index);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0000C896 File Offset: 0x0000AA96
		public int GetPathPointCount_Internal(int index)
		{
			return CompositeCollider2D.GetPathPointCount_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0000C8AC File Offset: 0x0000AAAC
		public int pathCount
		{
			get
			{
				return CompositeCollider2D.get_pathCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0000C8BE File Offset: 0x0000AABE
		public int pointCount
		{
			get
			{
				return CompositeCollider2D.get_pointCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
		public int GetPath(int index, Il2CppStructArray<Vector2> points)
		{
			bool flag = index < 0 || index >= this.pathCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Path index {0} must be in the range of 0 to {1}.", index, this.pathCount - 1));
			}
			bool flag2 = points == null;
			if (flag2)
			{
				throw new ArgumentNullException("points");
			}
			return this.GetPathArray_Internal(index, points);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0000C93C File Offset: 0x0000AB3C
		public int GetPathArray_Internal(int index, Il2CppStructArray<Vector2> points)
		{
			return CompositeCollider2D.GetPathArray_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, IL2CPP.Il2CppObjectBaseToPtr(points));
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0000C95C File Offset: 0x0000AB5C
		public int GetPath(int index, List<Vector2> points)
		{
			bool flag = index < 0 || index >= this.pathCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Path index {0} must be in the range of 0 to {1}.", index, this.pathCount - 1));
			}
			bool flag2 = points == null;
			if (flag2)
			{
				throw new ArgumentNullException("points");
			}
			return this.GetPathList_Internal(index, points);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0000C9C8 File Offset: 0x0000ABC8
		public int GetPathList_Internal(int index, List<Vector2> points)
		{
			return CompositeCollider2D.GetPathList_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, IL2CPP.Il2CppObjectBaseToPtr(points));
		}

		// Token: 0x04000206 RID: 518
		private static readonly CompositeCollider2D.get_geometryTypeDelegate get_geometryTypeDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.get_geometryTypeDelegate>("UnityEngine.CompositeCollider2D::get_geometryType");

		// Token: 0x04000207 RID: 519
		private static readonly CompositeCollider2D.set_geometryTypeDelegate set_geometryTypeDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.set_geometryTypeDelegate>("UnityEngine.CompositeCollider2D::set_geometryType");

		// Token: 0x04000208 RID: 520
		private static readonly CompositeCollider2D.get_generationTypeDelegate get_generationTypeDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.get_generationTypeDelegate>("UnityEngine.CompositeCollider2D::get_generationType");

		// Token: 0x04000209 RID: 521
		private static readonly CompositeCollider2D.set_generationTypeDelegate set_generationTypeDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.set_generationTypeDelegate>("UnityEngine.CompositeCollider2D::set_generationType");

		// Token: 0x0400020A RID: 522
		private static readonly CompositeCollider2D.get_vertexDistanceDelegate get_vertexDistanceDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.get_vertexDistanceDelegate>("UnityEngine.CompositeCollider2D::get_vertexDistance");

		// Token: 0x0400020B RID: 523
		private static readonly CompositeCollider2D.set_vertexDistanceDelegate set_vertexDistanceDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.set_vertexDistanceDelegate>("UnityEngine.CompositeCollider2D::set_vertexDistance");

		// Token: 0x0400020C RID: 524
		private static readonly CompositeCollider2D.get_edgeRadiusDelegate get_edgeRadiusDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.get_edgeRadiusDelegate>("UnityEngine.CompositeCollider2D::get_edgeRadius");

		// Token: 0x0400020D RID: 525
		private static readonly CompositeCollider2D.set_edgeRadiusDelegate set_edgeRadiusDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.set_edgeRadiusDelegate>("UnityEngine.CompositeCollider2D::set_edgeRadius");

		// Token: 0x0400020E RID: 526
		private static readonly CompositeCollider2D.get_offsetDistanceDelegate get_offsetDistanceDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.get_offsetDistanceDelegate>("UnityEngine.CompositeCollider2D::get_offsetDistance");

		// Token: 0x0400020F RID: 527
		private static readonly CompositeCollider2D.set_offsetDistanceDelegate set_offsetDistanceDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.set_offsetDistanceDelegate>("UnityEngine.CompositeCollider2D::set_offsetDistance");

		// Token: 0x04000210 RID: 528
		private static readonly CompositeCollider2D.GenerateGeometryDelegate GenerateGeometryDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.GenerateGeometryDelegate>("UnityEngine.CompositeCollider2D::GenerateGeometry");

		// Token: 0x04000211 RID: 529
		private static readonly CompositeCollider2D.GetPathPointCount_InternalDelegate GetPathPointCount_InternalDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.GetPathPointCount_InternalDelegate>("UnityEngine.CompositeCollider2D::GetPathPointCount_Internal");

		// Token: 0x04000212 RID: 530
		private static readonly CompositeCollider2D.get_pathCountDelegate get_pathCountDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.get_pathCountDelegate>("UnityEngine.CompositeCollider2D::get_pathCount");

		// Token: 0x04000213 RID: 531
		private static readonly CompositeCollider2D.get_pointCountDelegate get_pointCountDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.get_pointCountDelegate>("UnityEngine.CompositeCollider2D::get_pointCount");

		// Token: 0x04000214 RID: 532
		private static readonly CompositeCollider2D.GetPathArray_InternalDelegate GetPathArray_InternalDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.GetPathArray_InternalDelegate>("UnityEngine.CompositeCollider2D::GetPathArray_Internal");

		// Token: 0x04000215 RID: 533
		private static readonly CompositeCollider2D.GetPathList_InternalDelegate GetPathList_InternalDelegateField = IL2CPP.ResolveICall<CompositeCollider2D.GetPathList_InternalDelegate>("UnityEngine.CompositeCollider2D::GetPathList_Internal");

		// Token: 0x0200014B RID: 331
		public enum GeometryType
		{
			// Token: 0x04000217 RID: 535
			Outlines,
			// Token: 0x04000218 RID: 536
			Polygons
		}

		// Token: 0x0200014C RID: 332
		public enum GenerationType
		{
			// Token: 0x0400021A RID: 538
			Synchronous,
			// Token: 0x0400021B RID: 539
			Manual
		}

		// Token: 0x0200014D RID: 333
		// (Invoke) Token: 0x0600063E RID: 1598
		private delegate CompositeCollider2D.GeometryType get_geometryTypeDelegate(IntPtr @this);

		// Token: 0x0200014E RID: 334
		// (Invoke) Token: 0x06000640 RID: 1600
		private delegate void set_geometryTypeDelegate(IntPtr @this, CompositeCollider2D.GeometryType value);

		// Token: 0x0200014F RID: 335
		// (Invoke) Token: 0x06000642 RID: 1602
		private delegate CompositeCollider2D.GenerationType get_generationTypeDelegate(IntPtr @this);

		// Token: 0x02000150 RID: 336
		// (Invoke) Token: 0x06000644 RID: 1604
		private delegate void set_generationTypeDelegate(IntPtr @this, CompositeCollider2D.GenerationType value);

		// Token: 0x02000151 RID: 337
		// (Invoke) Token: 0x06000646 RID: 1606
		private delegate float get_vertexDistanceDelegate(IntPtr @this);

		// Token: 0x02000152 RID: 338
		// (Invoke) Token: 0x06000648 RID: 1608
		private delegate void set_vertexDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000153 RID: 339
		// (Invoke) Token: 0x0600064A RID: 1610
		private delegate float get_edgeRadiusDelegate(IntPtr @this);

		// Token: 0x02000154 RID: 340
		// (Invoke) Token: 0x0600064C RID: 1612
		private delegate void set_edgeRadiusDelegate(IntPtr @this, float value);

		// Token: 0x02000155 RID: 341
		// (Invoke) Token: 0x0600064E RID: 1614
		private delegate float get_offsetDistanceDelegate(IntPtr @this);

		// Token: 0x02000156 RID: 342
		// (Invoke) Token: 0x06000650 RID: 1616
		private delegate void set_offsetDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000157 RID: 343
		// (Invoke) Token: 0x06000652 RID: 1618
		private delegate void GenerateGeometryDelegate(IntPtr @this);

		// Token: 0x02000158 RID: 344
		// (Invoke) Token: 0x06000654 RID: 1620
		private delegate int GetPathPointCount_InternalDelegate(IntPtr @this, int index);

		// Token: 0x02000159 RID: 345
		// (Invoke) Token: 0x06000656 RID: 1622
		private delegate int get_pathCountDelegate(IntPtr @this);

		// Token: 0x0200015A RID: 346
		// (Invoke) Token: 0x06000658 RID: 1624
		private delegate int get_pointCountDelegate(IntPtr @this);

		// Token: 0x0200015B RID: 347
		// (Invoke) Token: 0x0600065A RID: 1626
		private delegate int GetPathArray_InternalDelegate(IntPtr @this, int index, IntPtr points);

		// Token: 0x0200015C RID: 348
		// (Invoke) Token: 0x0600065C RID: 1628
		private delegate int GetPathList_InternalDelegate(IntPtr @this, int index, IntPtr points);
	}
}
