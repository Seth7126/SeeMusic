using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000AAA RID: 2730
	public static class HotReloadDeserializer
	{
		// Token: 0x0600371B RID: 14107 RVA: 0x000AFE66 File Offset: 0x000AE066
		public static void PrepareHotReload()
		{
			HotReloadDeserializer.PrepareHotReloadDelegateField();
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x000AFEF9 File Offset: 0x000AE0F9
		public static void FinishHotReload(Il2CppReferenceArray<Type> typesToReset)
		{
			HotReloadDeserializer.FinishHotReloadDelegateField(IL2CPP.Il2CppObjectBaseToPtr(typesToReset));
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x000AFF10 File Offset: 0x000AE110
		public static Object CreateEmptyAsset(Type type)
		{
			IntPtr intPtr = HotReloadDeserializer.CreateEmptyAssetDelegateField(IL2CPP.Il2CppObjectBaseToPtr(type));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x0600371F RID: 14111 RVA: 0x000AFF48 File Offset: 0x000AE148
		public static void DeserializeAsset(Object asset, Il2CppStructArray<byte> data)
		{
			HotReloadDeserializer.DeserializeAssetDelegateField(IL2CPP.Il2CppObjectBaseToPtr(asset), IL2CPP.Il2CppObjectBaseToPtr(data));
		}

		// Token: 0x06003720 RID: 14112 RVA: 0x000AFF66 File Offset: 0x000AE166
		public static void RemapInstanceIds(Object editorAsset, Il2CppStructArray<int> editorToPlayerInstanceIdMapKeys, Il2CppStructArray<int> editorToPlayerInstanceIdMapValues)
		{
			HotReloadDeserializer.RemapInstanceIdsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(editorAsset), IL2CPP.Il2CppObjectBaseToPtr(editorToPlayerInstanceIdMapKeys), IL2CPP.Il2CppObjectBaseToPtr(editorToPlayerInstanceIdMapValues));
		}

		// Token: 0x06003721 RID: 14113 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void RemapInstanceIds(Object editorAsset, Dictionary<int, int> editorToPlayerInstanceIdMap)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x000AFF8D File Offset: 0x000AE18D
		public static void FinalizeAssetCreation(Object asset)
		{
			HotReloadDeserializer.FinalizeAssetCreationDelegateField(IL2CPP.Il2CppObjectBaseToPtr(asset));
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x000AFFA4 File Offset: 0x000AE1A4
		public static Il2CppReferenceArray<Object> GetDependencies(Object asset)
		{
			IntPtr intPtr = HotReloadDeserializer.GetDependenciesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(asset));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x000AFFDC File Offset: 0x000AE1DC
		public static Il2CppStructArray<int> GetNullDependencies(Object asset)
		{
			IntPtr intPtr = HotReloadDeserializer.GetNullDependenciesDelegateField(IL2CPP.Il2CppObjectBaseToPtr(asset));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}

		// Token: 0x04002470 RID: 9328
		private static readonly HotReloadDeserializer.PrepareHotReloadDelegate PrepareHotReloadDelegateField = IL2CPP.ResolveICall<HotReloadDeserializer.PrepareHotReloadDelegate>("UnityEngine.HotReloadDeserializer::PrepareHotReload");

		// Token: 0x04002471 RID: 9329
		private static readonly HotReloadDeserializer.FinishHotReloadDelegate FinishHotReloadDelegateField = IL2CPP.ResolveICall<HotReloadDeserializer.FinishHotReloadDelegate>("UnityEngine.HotReloadDeserializer::FinishHotReload");

		// Token: 0x04002472 RID: 9330
		private static readonly HotReloadDeserializer.CreateEmptyAssetDelegate CreateEmptyAssetDelegateField = IL2CPP.ResolveICall<HotReloadDeserializer.CreateEmptyAssetDelegate>("UnityEngine.HotReloadDeserializer::CreateEmptyAsset");

		// Token: 0x04002473 RID: 9331
		private static readonly HotReloadDeserializer.DeserializeAssetDelegate DeserializeAssetDelegateField = IL2CPP.ResolveICall<HotReloadDeserializer.DeserializeAssetDelegate>("UnityEngine.HotReloadDeserializer::DeserializeAsset");

		// Token: 0x04002474 RID: 9332
		private static readonly HotReloadDeserializer.RemapInstanceIdsDelegate RemapInstanceIdsDelegateField = IL2CPP.ResolveICall<HotReloadDeserializer.RemapInstanceIdsDelegate>("UnityEngine.HotReloadDeserializer::RemapInstanceIds");

		// Token: 0x04002475 RID: 9333
		private static readonly HotReloadDeserializer.FinalizeAssetCreationDelegate FinalizeAssetCreationDelegateField = IL2CPP.ResolveICall<HotReloadDeserializer.FinalizeAssetCreationDelegate>("UnityEngine.HotReloadDeserializer::FinalizeAssetCreation");

		// Token: 0x04002476 RID: 9334
		private static readonly HotReloadDeserializer.GetDependenciesDelegate GetDependenciesDelegateField = IL2CPP.ResolveICall<HotReloadDeserializer.GetDependenciesDelegate>("UnityEngine.HotReloadDeserializer::GetDependencies");

		// Token: 0x04002477 RID: 9335
		private static readonly HotReloadDeserializer.GetNullDependenciesDelegate GetNullDependenciesDelegateField = IL2CPP.ResolveICall<HotReloadDeserializer.GetNullDependenciesDelegate>("UnityEngine.HotReloadDeserializer::GetNullDependencies");

		// Token: 0x02000AAB RID: 2731
		// (Invoke) Token: 0x06003726 RID: 14118
		private delegate void PrepareHotReloadDelegate();

		// Token: 0x02000AAC RID: 2732
		// (Invoke) Token: 0x06003728 RID: 14120
		private delegate void FinishHotReloadDelegate(IntPtr typesToReset);

		// Token: 0x02000AAD RID: 2733
		// (Invoke) Token: 0x0600372A RID: 14122
		private delegate IntPtr CreateEmptyAssetDelegate(IntPtr type);

		// Token: 0x02000AAE RID: 2734
		// (Invoke) Token: 0x0600372C RID: 14124
		private delegate void DeserializeAssetDelegate(IntPtr asset, IntPtr data);

		// Token: 0x02000AAF RID: 2735
		// (Invoke) Token: 0x0600372E RID: 14126
		private delegate void RemapInstanceIdsDelegate(IntPtr editorAsset, IntPtr editorToPlayerInstanceIdMapKeys, IntPtr editorToPlayerInstanceIdMapValues);

		// Token: 0x02000AB0 RID: 2736
		// (Invoke) Token: 0x06003730 RID: 14128
		private delegate void FinalizeAssetCreationDelegate(IntPtr asset);

		// Token: 0x02000AB1 RID: 2737
		// (Invoke) Token: 0x06003732 RID: 14130
		private delegate IntPtr GetDependenciesDelegate(IntPtr asset);

		// Token: 0x02000AB2 RID: 2738
		// (Invoke) Token: 0x06003734 RID: 14132
		private delegate IntPtr GetNullDependenciesDelegate(IntPtr asset);
	}
}
