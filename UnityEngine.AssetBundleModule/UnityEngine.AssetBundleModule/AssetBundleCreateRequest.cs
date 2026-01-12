using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000015 RID: 21
	public class AssetBundleCreateRequest : AsyncOperation
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00002E70 File Offset: 0x00001070
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssetBundleCreateRequest()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssetBundleCreateRequest>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetBundleCreateRequest.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002EBC File Offset: 0x000010BC
		// Note: this type is marked as 'beforefieldinit'.
		static AssetBundleCreateRequest()
		{
			Il2CppClassPointerStore<AssetBundleCreateRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AssetBundleModule.dll", "UnityEngine", "AssetBundleCreateRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssetBundleCreateRequest>.NativeClassPtr);
			AssetBundleCreateRequest.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetBundleCreateRequest>.NativeClassPtr, 100663302);
			AssetBundleCreateRequest.get_assetBundleDelegateField = IL2CPP.ResolveICall<AssetBundleCreateRequest.get_assetBundleDelegate>("UnityEngine.AssetBundleCreateRequest::get_assetBundle");
			AssetBundleCreateRequest.SetEnableCompatibilityChecksDelegateField = IL2CPP.ResolveICall<AssetBundleCreateRequest.SetEnableCompatibilityChecksDelegate>("UnityEngine.AssetBundleCreateRequest::SetEnableCompatibilityChecks");
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002F1E File Offset: 0x0000111E
		public AssetBundleCreateRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002F28 File Offset: 0x00001128
		public AssetBundle assetBundle
		{
			get
			{
				IntPtr intPtr = AssetBundleCreateRequest.get_assetBundleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetBundle>(intPtr2) : null;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002F5D File Offset: 0x0000115D
		public void SetEnableCompatibilityChecks(bool set)
		{
			AssetBundleCreateRequest.SetEnableCompatibilityChecksDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), set);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002F73 File Offset: 0x00001173
		public void DisableCompatibilityChecks()
		{
			this.SetEnableCompatibilityChecks(false);
		}

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000019 RID: 25
		private static readonly AssetBundleCreateRequest.get_assetBundleDelegate get_assetBundleDelegateField;

		// Token: 0x0400001A RID: 26
		private static readonly AssetBundleCreateRequest.SetEnableCompatibilityChecksDelegate SetEnableCompatibilityChecksDelegateField;

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000070 RID: 112
		private delegate IntPtr get_assetBundleDelegate(IntPtr @this);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000072 RID: 114
		private delegate void SetEnableCompatibilityChecksDelegate(IntPtr @this, bool set);
	}
}
