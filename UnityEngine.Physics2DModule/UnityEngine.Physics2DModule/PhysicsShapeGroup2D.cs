using System;
using System.Runtime.InteropServices;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;

namespace UnityEngine
{
	// Token: 0x02000136 RID: 310
	public class PhysicsShapeGroup2D
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x000078A2 File Offset: 0x00005AA2
		public List<Vector2> groupVertices
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000078A2 File Offset: 0x00005AA2
		public List<PhysicsShape2D> groupShapes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int shapeCount
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int vertexCount
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x000078A2 File Offset: 0x00005AA2
		// (set) Token: 0x060005AB RID: 1451 RVA: 0x000078A2 File Offset: 0x00005AA2
		public Matrix4x4 localToWorldMatrix
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void Clear()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void Add(PhysicsShapeGroup2D physicsShapeGroup)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void GetShapeData(List<PhysicsShape2D> shapes, List<Vector2> vertices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void GetShapeData(NativeArray<PhysicsShape2D> shapes, NativeArray<Vector2> vertices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void GetShapeVertices(int shapeIndex, List<Vector2> vertices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x000078A2 File Offset: 0x00005AA2
		public Vector2 GetShapeVertex(int shapeIndex, int vertexIndex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void SetShapeVertex(int shapeIndex, int vertexIndex, Vector2 vertex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void SetShapeRadius(int shapeIndex, float radius)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void SetShapeAdjacentVertices(int shapeIndex, bool useAdjacentStart, bool useAdjacentEnd, Vector2 adjacentStart, Vector2 adjacentEnd)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x000078A2 File Offset: 0x00005AA2
		public void DeleteShape(int shapeIndex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x000078A2 File Offset: 0x00005AA2
		public PhysicsShape2D GetShape(int shapeIndex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int AddCircle(Vector2 center, float radius)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int AddCapsule(Vector2 vertex0, Vector2 vertex1, float radius)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int AddBox(Vector2 center, Vector2 size, [Optional] float angle, [Optional] float edgeRadius)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int AddPolygon(List<Vector2> vertices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0000BF1C File Offset: 0x0000A11C
		public int AddEdges(List<Vector2> vertices, [Optional] float edgeRadius)
		{
			return this.AddEdges(vertices, false, false, Vector2.zero, Vector2.zero, edgeRadius);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000078A2 File Offset: 0x00005AA2
		public int AddEdges(List<Vector2> vertices, bool useAdjacentStart, bool useAdjacentEnd, Vector2 adjacentStart, Vector2 adjacentEnd, [Optional] float edgeRadius)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0000BF44 File Offset: 0x0000A144
		public static Vector2 <AddBox>g__Rotate|28_0(float cos, float sin, Vector2 value)
		{
			return new Vector2(cos * value.x - sin * value.y, sin * value.x + cos * value.y);
		}
	}
}
