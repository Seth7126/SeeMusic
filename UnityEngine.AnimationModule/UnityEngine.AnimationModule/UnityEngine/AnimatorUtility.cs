using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine
{
	// Token: 0x0200018D RID: 397
	public class AnimatorUtility
	{
		// Token: 0x06000719 RID: 1817 RVA: 0x0000E19F File Offset: 0x0000C39F
		public static void OptimizeTransformHierarchy(GameObject go, Il2CppStringArray exposedTransforms)
		{
			AnimatorUtility.OptimizeTransformHierarchyDelegateField(IL2CPP.Il2CppObjectBaseToPtr(go), IL2CPP.Il2CppObjectBaseToPtr(exposedTransforms));
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0000E1DD File Offset: 0x0000C3DD
		public static void DeoptimizeTransformHierarchy(GameObject go)
		{
			AnimatorUtility.DeoptimizeTransformHierarchyDelegateField(IL2CPP.Il2CppObjectBaseToPtr(go));
		}

		// Token: 0x0400031B RID: 795
		private static readonly AnimatorUtility.OptimizeTransformHierarchyDelegate OptimizeTransformHierarchyDelegateField = IL2CPP.ResolveICall<AnimatorUtility.OptimizeTransformHierarchyDelegate>("UnityEngine.AnimatorUtility::OptimizeTransformHierarchy");

		// Token: 0x0400031C RID: 796
		private static readonly AnimatorUtility.DeoptimizeTransformHierarchyDelegate DeoptimizeTransformHierarchyDelegateField = IL2CPP.ResolveICall<AnimatorUtility.DeoptimizeTransformHierarchyDelegate>("UnityEngine.AnimatorUtility::DeoptimizeTransformHierarchy");

		// Token: 0x0200018E RID: 398
		// (Invoke) Token: 0x0600071D RID: 1821
		private delegate void OptimizeTransformHierarchyDelegate(IntPtr go, IntPtr exposedTransforms);

		// Token: 0x0200018F RID: 399
		// (Invoke) Token: 0x0600071F RID: 1823
		private delegate void DeoptimizeTransformHierarchyDelegate(IntPtr go);
	}
}
