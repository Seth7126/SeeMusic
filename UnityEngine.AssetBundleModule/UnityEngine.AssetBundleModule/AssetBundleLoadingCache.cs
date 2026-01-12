using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public static class AssetBundleLoadingCache
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x0000336D File Offset: 0x0000156D
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x000033D4 File Offset: 0x000015D4
		public static uint maxBlocksPerFile
		{
			get
			{
				return AssetBundleLoadingCache.get_maxBlocksPerFileDelegateField();
			}
			set
			{
				AssetBundleLoadingCache.set_maxBlocksPerFileDelegateField(value);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000033E4 File Offset: 0x000015E4
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000033F0 File Offset: 0x000015F0
		public static uint blockCount
		{
			get
			{
				return AssetBundleLoadingCache.get_blockCountDelegateField();
			}
			set
			{
				AssetBundleLoadingCache.set_blockCountDelegateField(value);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003400 File Offset: 0x00001600
		public static uint blockSize
		{
			get
			{
				return AssetBundleLoadingCache.get_blockSizeDelegateField();
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000340C File Offset: 0x0000160C
		// (set) Token: 0x060000AB RID: 171 RVA: 0x0000342C File Offset: 0x0000162C
		public static uint memoryBudgetKB
		{
			get
			{
				return AssetBundleLoadingCache.blockCount * AssetBundleLoadingCache.blockSize;
			}
			set
			{
				uint num = Math.Max(value / AssetBundleLoadingCache.blockSize, 2U);
				uint num2 = Math.Max(AssetBundleLoadingCache.blockCount / 4U, 2U);
				bool flag = num != AssetBundleLoadingCache.blockCount || num2 != AssetBundleLoadingCache.maxBlocksPerFile;
				if (flag)
				{
					AssetBundleLoadingCache.blockCount = num;
					AssetBundleLoadingCache.maxBlocksPerFile = num2;
				}
			}
		}

		// Token: 0x04000045 RID: 69
		private static readonly AssetBundleLoadingCache.get_maxBlocksPerFileDelegate get_maxBlocksPerFileDelegateField = IL2CPP.ResolveICall<AssetBundleLoadingCache.get_maxBlocksPerFileDelegate>("UnityEngine.AssetBundleLoadingCache::get_maxBlocksPerFile");

		// Token: 0x04000046 RID: 70
		private static readonly AssetBundleLoadingCache.set_maxBlocksPerFileDelegate set_maxBlocksPerFileDelegateField = IL2CPP.ResolveICall<AssetBundleLoadingCache.set_maxBlocksPerFileDelegate>("UnityEngine.AssetBundleLoadingCache::set_maxBlocksPerFile");

		// Token: 0x04000047 RID: 71
		private static readonly AssetBundleLoadingCache.get_blockCountDelegate get_blockCountDelegateField = IL2CPP.ResolveICall<AssetBundleLoadingCache.get_blockCountDelegate>("UnityEngine.AssetBundleLoadingCache::get_blockCount");

		// Token: 0x04000048 RID: 72
		private static readonly AssetBundleLoadingCache.set_blockCountDelegate set_blockCountDelegateField = IL2CPP.ResolveICall<AssetBundleLoadingCache.set_blockCountDelegate>("UnityEngine.AssetBundleLoadingCache::set_blockCount");

		// Token: 0x04000049 RID: 73
		private static readonly AssetBundleLoadingCache.get_blockSizeDelegate get_blockSizeDelegateField = IL2CPP.ResolveICall<AssetBundleLoadingCache.get_blockSizeDelegate>("UnityEngine.AssetBundleLoadingCache::get_blockSize");

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060000AD RID: 173
		private delegate uint get_maxBlocksPerFileDelegate();

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060000AF RID: 175
		private delegate void set_maxBlocksPerFileDelegate(uint value);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060000B1 RID: 177
		private delegate uint get_blockCountDelegate();

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x060000B3 RID: 179
		private delegate void set_blockCountDelegate(uint value);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x060000B5 RID: 181
		private delegate uint get_blockSizeDelegate();
	}
}
