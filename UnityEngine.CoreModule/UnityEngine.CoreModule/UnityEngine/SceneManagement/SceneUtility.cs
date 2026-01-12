using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.SceneManagement
{
	// Token: 0x02000C76 RID: 3190
	public static class SceneUtility
	{
		// Token: 0x06003C98 RID: 15512 RVA: 0x000B5250 File Offset: 0x000B3450
		public static string GetScenePathByBuildIndex(int buildIndex)
		{
			IntPtr intPtr = SceneUtility.GetScenePathByBuildIndexDelegateField(buildIndex);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003C9A RID: 15514 RVA: 0x000B5298 File Offset: 0x000B3498
		public static int GetBuildIndexByScenePath(string scenePath)
		{
			return SceneUtility.GetBuildIndexByScenePathDelegateField(IL2CPP.ManagedStringToIl2Cpp(scenePath));
		}

		// Token: 0x0400275C RID: 10076
		private static readonly SceneUtility.GetScenePathByBuildIndexDelegate GetScenePathByBuildIndexDelegateField = IL2CPP.ResolveICall<SceneUtility.GetScenePathByBuildIndexDelegate>("UnityEngine.SceneManagement.SceneUtility::GetScenePathByBuildIndex");

		// Token: 0x0400275D RID: 10077
		private static readonly SceneUtility.GetBuildIndexByScenePathDelegate GetBuildIndexByScenePathDelegateField = IL2CPP.ResolveICall<SceneUtility.GetBuildIndexByScenePathDelegate>("UnityEngine.SceneManagement.SceneUtility::GetBuildIndexByScenePath");

		// Token: 0x02000C77 RID: 3191
		// (Invoke) Token: 0x06003C9C RID: 15516
		private delegate IntPtr GetScenePathByBuildIndexDelegate(int buildIndex);

		// Token: 0x02000C78 RID: 3192
		// (Invoke) Token: 0x06003C9E RID: 15518
		private delegate int GetBuildIndexByScenePathDelegate(IntPtr scenePath);
	}
}
