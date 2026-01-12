using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine
{
	// Token: 0x0200013D RID: 317
	public sealed class CustomCollider2D : Collider2D
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0000C3F6 File Offset: 0x0000A5F6
		public int customShapeCount
		{
			get
			{
				return CustomCollider2D.get_customShapeCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0000C47E File Offset: 0x0000A67E
		public int customVertexCount
		{
			get
			{
				return CustomCollider2D.get_customVertexCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int GetCustomShapes(PhysicsShapeGroup2D physicsShapeGroup)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int GetCustomShapes(PhysicsShapeGroup2D physicsShapeGroup, int shapeIndex, [Optional] int shapeCount)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int GetCustomShapes(NativeArray<PhysicsShape2D> shapes, NativeArray<Vector2> vertices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0000C490 File Offset: 0x0000A690
		public int GetCustomShapesNative_Internal(IntPtr shapesPtr, int shapeCount, IntPtr verticesPtr, int vertexCount)
		{
			return CustomCollider2D.GetCustomShapesNative_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), shapesPtr, shapeCount, verticesPtr, vertexCount);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void SetCustomShapes(PhysicsShapeGroup2D physicsShapeGroup)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void SetCustomShapes(NativeArray<PhysicsShape2D> shapes, NativeArray<Vector2> vertices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0000C4B2 File Offset: 0x0000A6B2
		public void SetCustomShapesNative_Internal(IntPtr shapesPtr, int shapeCount, IntPtr verticesPtr, int vertexCount)
		{
			CustomCollider2D.SetCustomShapesNative_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), shapesPtr, shapeCount, verticesPtr, vertexCount);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void SetCustomShape(PhysicsShapeGroup2D physicsShapeGroup, int srcShapeIndex, int dstShapeIndex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void SetCustomShape(NativeArray<PhysicsShape2D> shapes, NativeArray<Vector2> vertices, int srcShapeIndex, int dstShapeIndex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0000C4D4 File Offset: 0x0000A6D4
		public void SetCustomShapeNative_Internal(IntPtr shapesPtr, int shapeCount, IntPtr verticesPtr, int vertexCount, int srcShapeIndex, int dstShapeIndex)
		{
			CustomCollider2D.SetCustomShapeNative_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), shapesPtr, shapeCount, verticesPtr, vertexCount, srcShapeIndex, dstShapeIndex);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0000C500 File Offset: 0x0000A700
		public void ClearCustomShapes(int shapeIndex, int shapeCount)
		{
			int customShapeCount = this.customShapeCount;
			bool flag = shapeIndex < 0 || shapeIndex >= customShapeCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Format("Cannot clear custom shape(s) at index {0} as the CustomCollider2D only has {1} shape(s).", shapeIndex, customShapeCount));
			}
			bool flag2 = shapeIndex + shapeCount < 0 || shapeIndex + shapeCount > this.customShapeCount;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException(string.Format("Cannot clear custom shape(s) in the range (index {0}, count {1}) as this range is outside range of the existing {2} shape(s).", shapeIndex, shapeCount, this.customShapeCount));
			}
			this.ClearCustomShapes_Internal(shapeIndex, shapeCount);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0000C58B File Offset: 0x0000A78B
		public void ClearCustomShapes_Internal(int shapeIndex, int shapeCount)
		{
			CustomCollider2D.ClearCustomShapes_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), shapeIndex, shapeCount);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0000C5A5 File Offset: 0x0000A7A5
		public void ClearCustomShapes()
		{
			CustomCollider2D.ClearCustomShapesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x040001FB RID: 507
		private static readonly CustomCollider2D.get_customShapeCountDelegate get_customShapeCountDelegateField = IL2CPP.ResolveICall<CustomCollider2D.get_customShapeCountDelegate>("UnityEngine.CustomCollider2D::get_customShapeCount");

		// Token: 0x040001FC RID: 508
		private static readonly CustomCollider2D.get_customVertexCountDelegate get_customVertexCountDelegateField = IL2CPP.ResolveICall<CustomCollider2D.get_customVertexCountDelegate>("UnityEngine.CustomCollider2D::get_customVertexCount");

		// Token: 0x040001FD RID: 509
		private static readonly CustomCollider2D.GetCustomShapesNative_InternalDelegate GetCustomShapesNative_InternalDelegateField = IL2CPP.ResolveICall<CustomCollider2D.GetCustomShapesNative_InternalDelegate>("UnityEngine.CustomCollider2D::GetCustomShapesNative_Internal");

		// Token: 0x040001FE RID: 510
		private static readonly CustomCollider2D.SetCustomShapesNative_InternalDelegate SetCustomShapesNative_InternalDelegateField = IL2CPP.ResolveICall<CustomCollider2D.SetCustomShapesNative_InternalDelegate>("UnityEngine.CustomCollider2D::SetCustomShapesNative_Internal");

		// Token: 0x040001FF RID: 511
		private static readonly CustomCollider2D.SetCustomShapeNative_InternalDelegate SetCustomShapeNative_InternalDelegateField = IL2CPP.ResolveICall<CustomCollider2D.SetCustomShapeNative_InternalDelegate>("UnityEngine.CustomCollider2D::SetCustomShapeNative_Internal");

		// Token: 0x04000200 RID: 512
		private static readonly CustomCollider2D.ClearCustomShapes_InternalDelegate ClearCustomShapes_InternalDelegateField = IL2CPP.ResolveICall<CustomCollider2D.ClearCustomShapes_InternalDelegate>("UnityEngine.CustomCollider2D::ClearCustomShapes_Internal");

		// Token: 0x04000201 RID: 513
		private static readonly CustomCollider2D.ClearCustomShapesDelegate ClearCustomShapesDelegateField = IL2CPP.ResolveICall<CustomCollider2D.ClearCustomShapesDelegate>("UnityEngine.CustomCollider2D::ClearCustomShapes");

		// Token: 0x0200013E RID: 318
		// (Invoke) Token: 0x0600060D RID: 1549
		private delegate int get_customShapeCountDelegate(IntPtr @this);

		// Token: 0x0200013F RID: 319
		// (Invoke) Token: 0x0600060F RID: 1551
		private delegate int get_customVertexCountDelegate(IntPtr @this);

		// Token: 0x02000140 RID: 320
		// (Invoke) Token: 0x06000611 RID: 1553
		private delegate int GetCustomShapesNative_InternalDelegate(IntPtr @this, IntPtr shapesPtr, int shapeCount, IntPtr verticesPtr, int vertexCount);

		// Token: 0x02000141 RID: 321
		// (Invoke) Token: 0x06000613 RID: 1555
		private delegate void SetCustomShapesNative_InternalDelegate(IntPtr @this, IntPtr shapesPtr, int shapeCount, IntPtr verticesPtr, int vertexCount);

		// Token: 0x02000142 RID: 322
		// (Invoke) Token: 0x06000615 RID: 1557
		private delegate void SetCustomShapeNative_InternalDelegate(IntPtr @this, IntPtr shapesPtr, int shapeCount, IntPtr verticesPtr, int vertexCount, int srcShapeIndex, int dstShapeIndex);

		// Token: 0x02000143 RID: 323
		// (Invoke) Token: 0x06000617 RID: 1559
		private delegate void ClearCustomShapes_InternalDelegate(IntPtr @this, int shapeIndex, int shapeCount);

		// Token: 0x02000144 RID: 324
		// (Invoke) Token: 0x06000619 RID: 1561
		private delegate void ClearCustomShapesDelegate(IntPtr @this);
	}
}
