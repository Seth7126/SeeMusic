using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x0200001E RID: 30
	public class AssetBundleRequest : ResourceRequest
	{
		// Token: 0x06000084 RID: 132 RVA: 0x000030A4 File Offset: 0x000012A4
		// Note: this type is marked as 'beforefieldinit'.
		static AssetBundleRequest()
		{
			Il2CppClassPointerStore<AssetBundleRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AssetBundleModule.dll", "UnityEngine", "AssetBundleRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssetBundleRequest>.NativeClassPtr);
			AssetBundleRequest.GetResultDelegateField = IL2CPP.ResolveICall<AssetBundleRequest.GetResultDelegate>("UnityEngine.AssetBundleRequest::GetResult");
			AssetBundleRequest.get_allAssetsDelegateField = IL2CPP.ResolveICall<AssetBundleRequest.get_allAssetsDelegate>("UnityEngine.AssetBundleRequest::get_allAssets");
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000030F2 File Offset: 0x000012F2
		public AssetBundleRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000030FC File Offset: 0x000012FC
		public override Object GetResult()
		{
			IntPtr intPtr = AssetBundleRequest.GetResultDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003134 File Offset: 0x00001334
		public new Object asset
		{
			get
			{
				return this.GetResult();
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000314C File Offset: 0x0000134C
		public Il2CppReferenceArray<Object> allAssets
		{
			get
			{
				IntPtr intPtr = AssetBundleRequest.get_allAssetsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
		}

		// Token: 0x04000020 RID: 32
		private static readonly AssetBundleRequest.GetResultDelegate GetResultDelegateField;

		// Token: 0x04000021 RID: 33
		private static readonly AssetBundleRequest.get_allAssetsDelegate get_allAssetsDelegateField;

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x0600008A RID: 138
		private delegate IntPtr GetResultDelegate(IntPtr @this);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x0600008C RID: 140
		private delegate IntPtr get_allAssetsDelegate(IntPtr @this);
	}
}
