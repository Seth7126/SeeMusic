using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000025 RID: 37
	public class AssetBundleManifest : Object
	{
		// Token: 0x06000093 RID: 147 RVA: 0x000031F0 File Offset: 0x000013F0
		public Il2CppStringArray GetAllAssetBundles()
		{
			IntPtr intPtr = AssetBundleManifest.GetAllAssetBundlesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003280 File Offset: 0x00001480
		public Il2CppStringArray GetAllAssetBundlesWithVariant()
		{
			IntPtr intPtr = AssetBundleManifest.GetAllAssetBundlesWithVariantDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000032B8 File Offset: 0x000014B8
		public Hash128 GetAssetBundleHash(string assetBundleName)
		{
			Hash128 hash;
			this.GetAssetBundleHash_Injected(assetBundleName, out hash);
			return hash;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000032D0 File Offset: 0x000014D0
		public Il2CppStringArray GetDirectDependencies(string assetBundleName)
		{
			IntPtr intPtr = AssetBundleManifest.GetDirectDependenciesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(assetBundleName));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003310 File Offset: 0x00001510
		public Il2CppStringArray GetAllDependencies(string assetBundleName)
		{
			IntPtr intPtr = AssetBundleManifest.GetAllDependenciesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(assetBundleName));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000334E File Offset: 0x0000154E
		public void GetAssetBundleHash_Injected(string assetBundleName, out Hash128 ret)
		{
			AssetBundleManifest.GetAssetBundleHash_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(assetBundleName), out ret);
		}

		// Token: 0x04000040 RID: 64
		private static readonly AssetBundleManifest.GetAllAssetBundlesDelegate GetAllAssetBundlesDelegateField = IL2CPP.ResolveICall<AssetBundleManifest.GetAllAssetBundlesDelegate>("UnityEngine.AssetBundleManifest::GetAllAssetBundles");

		// Token: 0x04000041 RID: 65
		private static readonly AssetBundleManifest.GetAllAssetBundlesWithVariantDelegate GetAllAssetBundlesWithVariantDelegateField = IL2CPP.ResolveICall<AssetBundleManifest.GetAllAssetBundlesWithVariantDelegate>("UnityEngine.AssetBundleManifest::GetAllAssetBundlesWithVariant");

		// Token: 0x04000042 RID: 66
		private static readonly AssetBundleManifest.GetDirectDependenciesDelegate GetDirectDependenciesDelegateField = IL2CPP.ResolveICall<AssetBundleManifest.GetDirectDependenciesDelegate>("UnityEngine.AssetBundleManifest::GetDirectDependencies");

		// Token: 0x04000043 RID: 67
		private static readonly AssetBundleManifest.GetAllDependenciesDelegate GetAllDependenciesDelegateField = IL2CPP.ResolveICall<AssetBundleManifest.GetAllDependenciesDelegate>("UnityEngine.AssetBundleManifest::GetAllDependencies");

		// Token: 0x04000044 RID: 68
		private static readonly AssetBundleManifest.GetAssetBundleHash_InjectedDelegate GetAssetBundleHash_InjectedDelegateField = IL2CPP.ResolveICall<AssetBundleManifest.GetAssetBundleHash_InjectedDelegate>("UnityEngine.AssetBundleManifest::GetAssetBundleHash_Injected");

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x0600009B RID: 155
		private delegate IntPtr GetAllAssetBundlesDelegate(IntPtr @this);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x0600009D RID: 157
		private delegate IntPtr GetAllAssetBundlesWithVariantDelegate(IntPtr @this);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x0600009F RID: 159
		private delegate IntPtr GetDirectDependenciesDelegate(IntPtr @this, IntPtr assetBundleName);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000A1 RID: 161
		private delegate IntPtr GetAllDependenciesDelegate(IntPtr @this, IntPtr assetBundleName);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060000A3 RID: 163
		private delegate void GetAssetBundleHash_InjectedDelegate(IntPtr @this, IntPtr assetBundleName, [Out] IntPtr ret);
	}
}
