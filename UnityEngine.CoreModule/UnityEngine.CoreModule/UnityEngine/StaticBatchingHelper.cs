using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000B41 RID: 2881
	public struct StaticBatchingHelper
	{
		// Token: 0x060038ED RID: 14573 RVA: 0x000B171C File Offset: 0x000AF91C
		public static Mesh InternalCombineVertices(Il2CppStructArray<MeshSubsetCombineUtility.MeshInstance> meshes, string meshName)
		{
			IntPtr intPtr = StaticBatchingHelper.InternalCombineVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(meshes), IL2CPP.ManagedStringToIl2Cpp(meshName));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x000B178C File Offset: 0x000AF98C
		public static void InternalCombineIndices(Il2CppStructArray<MeshSubsetCombineUtility.SubMeshInstance> submeshes, Mesh combinedMesh)
		{
			StaticBatchingHelper.InternalCombineIndicesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(submeshes), IL2CPP.Il2CppObjectBaseToPtr(combinedMesh));
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x000B17AA File Offset: 0x000AF9AA
		public static bool IsMeshBatchable(Mesh mesh)
		{
			return StaticBatchingHelper.IsMeshBatchableDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mesh));
		}

		// Token: 0x040024FF RID: 9471
		private static readonly StaticBatchingHelper.InternalCombineVerticesDelegate InternalCombineVerticesDelegateField = IL2CPP.ResolveICall<StaticBatchingHelper.InternalCombineVerticesDelegate>("UnityEngine.StaticBatchingHelper::InternalCombineVertices");

		// Token: 0x04002500 RID: 9472
		private static readonly StaticBatchingHelper.InternalCombineIndicesDelegate InternalCombineIndicesDelegateField = IL2CPP.ResolveICall<StaticBatchingHelper.InternalCombineIndicesDelegate>("UnityEngine.StaticBatchingHelper::InternalCombineIndices");

		// Token: 0x04002501 RID: 9473
		private static readonly StaticBatchingHelper.IsMeshBatchableDelegate IsMeshBatchableDelegateField = IL2CPP.ResolveICall<StaticBatchingHelper.IsMeshBatchableDelegate>("UnityEngine.StaticBatchingHelper::IsMeshBatchable");

		// Token: 0x02000B42 RID: 2882
		// (Invoke) Token: 0x060038F2 RID: 14578
		private delegate IntPtr InternalCombineVerticesDelegate(IntPtr meshes, IntPtr meshName);

		// Token: 0x02000B43 RID: 2883
		// (Invoke) Token: 0x060038F4 RID: 14580
		private delegate void InternalCombineIndicesDelegate(IntPtr submeshes, IntPtr combinedMesh);

		// Token: 0x02000B44 RID: 2884
		// (Invoke) Token: 0x060038F6 RID: 14582
		private delegate bool IsMeshBatchableDelegate(IntPtr mesh);
	}
}
