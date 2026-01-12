using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000A85 RID: 2693
	public sealed class LineUtility
	{
		// Token: 0x060036AB RID: 13995 RVA: 0x000AF4E2 File Offset: 0x000AD6E2
		public static void GeneratePointsToKeep3D(Object pointsList, float tolerance, Object pointsToKeepList)
		{
			LineUtility.GeneratePointsToKeep3DDelegateField(IL2CPP.Il2CppObjectBaseToPtr(pointsList), tolerance, IL2CPP.Il2CppObjectBaseToPtr(pointsToKeepList));
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x000AF542 File Offset: 0x000AD742
		public static void GeneratePointsToKeep2D(Object pointsList, float tolerance, Object pointsToKeepList)
		{
			LineUtility.GeneratePointsToKeep2DDelegateField(IL2CPP.Il2CppObjectBaseToPtr(pointsList), tolerance, IL2CPP.Il2CppObjectBaseToPtr(pointsToKeepList));
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x000AF564 File Offset: 0x000AD764
		public static void GenerateSimplifiedPoints3D(Object pointsList, float tolerance, Object simplifiedPoints)
		{
			LineUtility.GenerateSimplifiedPoints3DDelegateField(IL2CPP.Il2CppObjectBaseToPtr(pointsList), tolerance, IL2CPP.Il2CppObjectBaseToPtr(simplifiedPoints));
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x000AF586 File Offset: 0x000AD786
		public static void GenerateSimplifiedPoints2D(Object pointsList, float tolerance, Object simplifiedPoints)
		{
			LineUtility.GenerateSimplifiedPoints2DDelegateField(IL2CPP.Il2CppObjectBaseToPtr(pointsList), tolerance, IL2CPP.Il2CppObjectBaseToPtr(simplifiedPoints));
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x000AF5A8 File Offset: 0x000AD7A8
		public static void Simplify(List<Vector3> points, float tolerance, List<int> pointsToKeep)
		{
			bool flag = points == null;
			if (flag)
			{
				throw new ArgumentNullException("points");
			}
			bool flag2 = pointsToKeep == null;
			if (flag2)
			{
				throw new ArgumentNullException("pointsToKeep");
			}
			LineUtility.GeneratePointsToKeep3D(points, tolerance, pointsToKeep);
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x000AF5E8 File Offset: 0x000AD7E8
		public static void Simplify(List<Vector3> points, float tolerance, List<Vector3> simplifiedPoints)
		{
			bool flag = points == null;
			if (flag)
			{
				throw new ArgumentNullException("points");
			}
			bool flag2 = simplifiedPoints == null;
			if (flag2)
			{
				throw new ArgumentNullException("simplifiedPoints");
			}
			LineUtility.GenerateSimplifiedPoints3D(points, tolerance, simplifiedPoints);
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x000AF628 File Offset: 0x000AD828
		public static void Simplify(List<Vector2> points, float tolerance, List<int> pointsToKeep)
		{
			bool flag = points == null;
			if (flag)
			{
				throw new ArgumentNullException("points");
			}
			bool flag2 = pointsToKeep == null;
			if (flag2)
			{
				throw new ArgumentNullException("pointsToKeep");
			}
			LineUtility.GeneratePointsToKeep2D(points, tolerance, pointsToKeep);
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x000AF668 File Offset: 0x000AD868
		public static void Simplify(List<Vector2> points, float tolerance, List<Vector2> simplifiedPoints)
		{
			bool flag = points == null;
			if (flag)
			{
				throw new ArgumentNullException("points");
			}
			bool flag2 = simplifiedPoints == null;
			if (flag2)
			{
				throw new ArgumentNullException("simplifiedPoints");
			}
			LineUtility.GenerateSimplifiedPoints2D(points, tolerance, simplifiedPoints);
		}

		// Token: 0x04002454 RID: 9300
		private static readonly LineUtility.GeneratePointsToKeep3DDelegate GeneratePointsToKeep3DDelegateField = IL2CPP.ResolveICall<LineUtility.GeneratePointsToKeep3DDelegate>("UnityEngine.LineUtility::GeneratePointsToKeep3D");

		// Token: 0x04002455 RID: 9301
		private static readonly LineUtility.GeneratePointsToKeep2DDelegate GeneratePointsToKeep2DDelegateField = IL2CPP.ResolveICall<LineUtility.GeneratePointsToKeep2DDelegate>("UnityEngine.LineUtility::GeneratePointsToKeep2D");

		// Token: 0x04002456 RID: 9302
		private static readonly LineUtility.GenerateSimplifiedPoints3DDelegate GenerateSimplifiedPoints3DDelegateField = IL2CPP.ResolveICall<LineUtility.GenerateSimplifiedPoints3DDelegate>("UnityEngine.LineUtility::GenerateSimplifiedPoints3D");

		// Token: 0x04002457 RID: 9303
		private static readonly LineUtility.GenerateSimplifiedPoints2DDelegate GenerateSimplifiedPoints2DDelegateField = IL2CPP.ResolveICall<LineUtility.GenerateSimplifiedPoints2DDelegate>("UnityEngine.LineUtility::GenerateSimplifiedPoints2D");

		// Token: 0x02000A86 RID: 2694
		// (Invoke) Token: 0x060036B5 RID: 14005
		private delegate void GeneratePointsToKeep3DDelegate(IntPtr pointsList, float tolerance, IntPtr pointsToKeepList);

		// Token: 0x02000A87 RID: 2695
		// (Invoke) Token: 0x060036B7 RID: 14007
		private delegate void GeneratePointsToKeep2DDelegate(IntPtr pointsList, float tolerance, IntPtr pointsToKeepList);

		// Token: 0x02000A88 RID: 2696
		// (Invoke) Token: 0x060036B9 RID: 14009
		private delegate void GenerateSimplifiedPoints3DDelegate(IntPtr pointsList, float tolerance, IntPtr simplifiedPoints);

		// Token: 0x02000A89 RID: 2697
		// (Invoke) Token: 0x060036BB RID: 14011
		private delegate void GenerateSimplifiedPoints2DDelegate(IntPtr pointsList, float tolerance, IntPtr simplifiedPoints);
	}
}
