using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000A8E RID: 2702
	public class InternalStaticBatchingUtility
	{
		// Token: 0x060036BE RID: 14014 RVA: 0x000AF6A5 File Offset: 0x000AD8A5
		public static void CombineRoot(GameObject staticBatchRoot, InternalStaticBatchingUtility.StaticBatcherGOSorter sorter)
		{
			InternalStaticBatchingUtility.Combine(staticBatchRoot, false, false, sorter);
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void Combine(GameObject staticBatchRoot, bool combineOnlyStatic, bool isEditorPostprocessScene, InternalStaticBatchingUtility.StaticBatcherGOSorter sorter)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x000AF6B4 File Offset: 0x000AD8B4
		public static uint GetMeshFormatHash(Mesh mesh)
		{
			bool flag = mesh == null;
			uint num;
			if (flag)
			{
				num = 0U;
			}
			else
			{
				uint num2 = 1U;
				int vertexAttributeCount = mesh.vertexAttributeCount;
				for (int i = 0; i < vertexAttributeCount; i++)
				{
					UnityEngine.Rendering.VertexAttributeDescriptor vertexAttribute = mesh.GetVertexAttribute(i);
					uint num3 = (uint)(vertexAttribute.attribute | (UnityEngine.Rendering.VertexAttribute)((int)vertexAttribute.format << 4) | (UnityEngine.Rendering.VertexAttribute)((uint)vertexAttribute.dimension << 8));
					num2 = num2 * 2654435761U + num3;
				}
				num = num2;
			}
			return num;
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x0000386C File Offset: 0x00001A6C
		public static Il2CppReferenceArray<GameObject> SortGameObjectsForStaticBatching(Il2CppReferenceArray<GameObject> gos, InternalStaticBatchingUtility.StaticBatcherGOSorter sorter)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void CombineGameObjects(Il2CppReferenceArray<GameObject> gos, GameObject staticBatchRoot, bool isEditorPostprocessScene, InternalStaticBatchingUtility.StaticBatcherGOSorter sorter)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x02000A8F RID: 2703
		public class StaticBatcherGOSorter
		{
		}

		// Token: 0x02000A90 RID: 2704
		public sealed class <>c__DisplayClass5_0
		{
		}

		// Token: 0x02000A91 RID: 2705
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
