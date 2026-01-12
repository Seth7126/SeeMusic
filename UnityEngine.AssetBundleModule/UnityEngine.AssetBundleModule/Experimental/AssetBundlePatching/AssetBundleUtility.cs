using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.Experimental.AssetBundlePatching
{
	// Token: 0x02000031 RID: 49
	public static class AssetBundleUtility
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00003480 File Offset: 0x00001680
		public static void PatchAssetBundles(Il2CppReferenceArray<AssetBundle> bundles, Il2CppStringArray filenames)
		{
			AssetBundleUtility.PatchAssetBundlesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(bundles), IL2CPP.Il2CppObjectBaseToPtr(filenames));
		}

		// Token: 0x0400004A RID: 74
		private static readonly AssetBundleUtility.PatchAssetBundlesDelegate PatchAssetBundlesDelegateField = IL2CPP.ResolveICall<AssetBundleUtility.PatchAssetBundlesDelegate>("UnityEngine.Experimental.AssetBundlePatching.AssetBundleUtility::PatchAssetBundles");

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x060000B9 RID: 185
		private delegate void PatchAssetBundlesDelegate(IntPtr bundles, IntPtr filenames);
	}
}
