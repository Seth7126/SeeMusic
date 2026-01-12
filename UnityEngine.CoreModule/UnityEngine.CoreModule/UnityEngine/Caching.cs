using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace UnityEngine
{
	// Token: 0x02000BAA RID: 2986
	public sealed class Caching
	{
		// Token: 0x060039E2 RID: 14818 RVA: 0x000B23FC File Offset: 0x000B05FC
		public static bool CleanCache()
		{
			return Caching.ClearCache();
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x060039E3 RID: 14819 RVA: 0x000B2413 File Offset: 0x000B0613
		// (set) Token: 0x060039E5 RID: 14821 RVA: 0x000B25B3 File Offset: 0x000B07B3
		public static bool compressionEnabled
		{
			get
			{
				return Caching.get_compressionEnabledDelegateField();
			}
			set
			{
				Caching.set_compressionEnabledDelegateField(value);
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x060039E6 RID: 14822 RVA: 0x000B25C3 File Offset: 0x000B07C3
		public static bool ready
		{
			get
			{
				return Caching.get_readyDelegateField();
			}
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x000B25CF File Offset: 0x000B07CF
		public static bool ClearCache()
		{
			return Caching.ClearCacheDelegateField();
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x000B25DC File Offset: 0x000B07DC
		public static bool ClearCache(int expiration)
		{
			return Caching.ClearCache_Int(expiration);
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x000B25F4 File Offset: 0x000B07F4
		public static bool ClearCache_Int(int expiration)
		{
			return Caching.ClearCache_IntDelegateField(expiration);
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x000B2604 File Offset: 0x000B0804
		public static bool ClearCachedVersion(string assetBundleName, Hash128 hash)
		{
			bool flag = string.IsNullOrEmpty(assetBundleName);
			if (flag)
			{
				throw new ArgumentException("Input AssetBundle name cannot be null or empty.");
			}
			return Caching.ClearCachedVersionInternal(assetBundleName, hash);
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x000B2632 File Offset: 0x000B0832
		public static bool ClearCachedVersionInternal(string assetBundleName, Hash128 hash)
		{
			return Caching.ClearCachedVersionInternal_Injected(assetBundleName, ref hash);
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x000B263C File Offset: 0x000B083C
		public static bool ClearOtherCachedVersions(string assetBundleName, Hash128 hash)
		{
			bool flag = string.IsNullOrEmpty(assetBundleName);
			if (flag)
			{
				throw new ArgumentException("Input AssetBundle name cannot be null or empty.");
			}
			return Caching.ClearCachedVersions(assetBundleName, hash, true);
		}

		// Token: 0x060039ED RID: 14829 RVA: 0x000B266C File Offset: 0x000B086C
		public static bool ClearAllCachedVersions(string assetBundleName)
		{
			bool flag = string.IsNullOrEmpty(assetBundleName);
			if (flag)
			{
				throw new ArgumentException("Input AssetBundle name cannot be null or empty.");
			}
			return Caching.ClearCachedVersions(assetBundleName, default(Hash128), false);
		}

		// Token: 0x060039EE RID: 14830 RVA: 0x000B26A3 File Offset: 0x000B08A3
		public static bool ClearCachedVersions(string assetBundleName, Hash128 hash, bool keepInputVersion)
		{
			return Caching.ClearCachedVersions_Injected(assetBundleName, ref hash, keepInputVersion);
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x000B26B0 File Offset: 0x000B08B0
		public static Il2CppStructArray<Hash128> GetCachedVersions(string assetBundleName)
		{
			IntPtr intPtr = Caching.GetCachedVersionsDelegateField(IL2CPP.ManagedStringToIl2Cpp(assetBundleName));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Hash128>>(intPtr2) : null;
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void GetCachedVersions(string assetBundleName, List<Hash128> outCachedVersions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x000B26E8 File Offset: 0x000B08E8
		public static bool IsVersionCached(string url, int version)
		{
			return Caching.IsVersionCached(url, new Hash128(0U, 0U, 0U, (uint)version));
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x000B270C File Offset: 0x000B090C
		public static bool IsVersionCached(string url, Hash128 hash)
		{
			bool flag = string.IsNullOrEmpty(url);
			if (flag)
			{
				throw new ArgumentException("Input AssetBundle url cannot be null or empty.");
			}
			return Caching.IsVersionCached(url, "", hash);
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x000B273F File Offset: 0x000B093F
		public static bool IsVersionCached(string url, string assetBundleName, Hash128 hash)
		{
			return Caching.IsVersionCached_Injected(url, assetBundleName, ref hash);
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x000B274C File Offset: 0x000B094C
		public static bool MarkAsUsed(string url, int version)
		{
			return Caching.MarkAsUsed(url, new Hash128(0U, 0U, 0U, (uint)version));
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x000B2770 File Offset: 0x000B0970
		public static bool MarkAsUsed(string url, Hash128 hash)
		{
			bool flag = string.IsNullOrEmpty(url);
			if (flag)
			{
				throw new ArgumentException("Input AssetBundle url cannot be null or empty.");
			}
			return Caching.MarkAsUsed(url, "", hash);
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x000B27A3 File Offset: 0x000B09A3
		public static bool MarkAsUsed(string url, string assetBundleName, Hash128 hash)
		{
			return Caching.MarkAsUsed_Injected(url, assetBundleName, ref hash);
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x000B27B0 File Offset: 0x000B09B0
		public static int GetVersionFromCache(string url)
		{
			return -1;
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x060039F8 RID: 14840 RVA: 0x000B27C4 File Offset: 0x000B09C4
		public static int spaceUsed
		{
			get
			{
				return (int)Caching.spaceOccupied;
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x060039F9 RID: 14841 RVA: 0x000B27DC File Offset: 0x000B09DC
		public static long spaceOccupied
		{
			get
			{
				return Caching.get_spaceOccupiedDelegateField();
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x060039FA RID: 14842 RVA: 0x000B27E8 File Offset: 0x000B09E8
		public static int spaceAvailable
		{
			get
			{
				return (int)Caching.spaceFree;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x060039FB RID: 14843 RVA: 0x000B2800 File Offset: 0x000B0A00
		public static long spaceFree
		{
			get
			{
				return Caching.get_spaceFreeDelegateField();
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x060039FC RID: 14844 RVA: 0x000B280C File Offset: 0x000B0A0C
		// (set) Token: 0x060039FD RID: 14845 RVA: 0x000B2818 File Offset: 0x000B0A18
		public static long maximumAvailableDiskSpace
		{
			get
			{
				return Caching.get_maximumAvailableDiskSpaceDelegateField();
			}
			set
			{
				Caching.set_maximumAvailableDiskSpaceDelegateField(value);
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x060039FE RID: 14846 RVA: 0x000B2828 File Offset: 0x000B0A28
		// (set) Token: 0x060039FF RID: 14847 RVA: 0x000B2834 File Offset: 0x000B0A34
		public static int expirationDelay
		{
			get
			{
				return Caching.get_expirationDelayDelegateField();
			}
			set
			{
				Caching.set_expirationDelayDelegateField(value);
			}
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x000B2844 File Offset: 0x000B0A44
		public static Cache AddCache(string cachePath)
		{
			bool flag = string.IsNullOrEmpty(cachePath);
			if (flag)
			{
				throw new ArgumentNullException("Cache path cannot be null or empty.");
			}
			bool flag2 = false;
			bool flag3 = cachePath.Replace('\\', '/').StartsWith(Application.streamingAssetsPath);
			if (flag3)
			{
				flag2 = true;
			}
			else
			{
				bool flag4 = !Directory.Exists(cachePath);
				if (flag4)
				{
					throw new ArgumentException("Cache path '" + cachePath + "' doesn't exist.");
				}
				bool flag5 = (File.GetAttributes(cachePath) & 1) == 1;
				if (flag5)
				{
					flag2 = true;
				}
			}
			bool valid = Caching.GetCacheByPath(cachePath).valid;
			if (valid)
			{
				throw new InvalidOperationException("Cache with path '" + cachePath + "' has already been added.");
			}
			return Caching.AddCache(cachePath, flag2);
		}

		// Token: 0x06003A01 RID: 14849 RVA: 0x000B28F8 File Offset: 0x000B0AF8
		public static Cache AddCache(string cachePath, bool isReadonly)
		{
			Cache cache;
			Caching.AddCache_Injected(cachePath, isReadonly, out cache);
			return cache;
		}

		// Token: 0x06003A02 RID: 14850 RVA: 0x000B2910 File Offset: 0x000B0B10
		public static Cache GetCacheAt(int cacheIndex)
		{
			Cache cache;
			Caching.GetCacheAt_Injected(cacheIndex, out cache);
			return cache;
		}

		// Token: 0x06003A03 RID: 14851 RVA: 0x000B2928 File Offset: 0x000B0B28
		public static Cache GetCacheByPath(string cachePath)
		{
			Cache cache;
			Caching.GetCacheByPath_Injected(cachePath, out cache);
			return cache;
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void GetAllCachePaths(List<string> cachePaths)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x000B293E File Offset: 0x000B0B3E
		public static bool RemoveCache(Cache cache)
		{
			return Caching.RemoveCache_Injected(ref cache);
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x000B2947 File Offset: 0x000B0B47
		public static void MoveCacheBefore(Cache src, Cache dst)
		{
			Caching.MoveCacheBefore_Injected(ref src, ref dst);
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x000B2952 File Offset: 0x000B0B52
		public static void MoveCacheAfter(Cache src, Cache dst)
		{
			Caching.MoveCacheAfter_Injected(ref src, ref dst);
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06003A08 RID: 14856 RVA: 0x000B295D File Offset: 0x000B0B5D
		public static int cacheCount
		{
			get
			{
				return Caching.get_cacheCountDelegateField();
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06003A09 RID: 14857 RVA: 0x000B296C File Offset: 0x000B0B6C
		public static Cache defaultCache
		{
			get
			{
				Cache cache;
				Caching.get_defaultCache_Injected(out cache);
				return cache;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06003A0A RID: 14858 RVA: 0x000B2984 File Offset: 0x000B0B84
		// (set) Token: 0x06003A0B RID: 14859 RVA: 0x000B2999 File Offset: 0x000B0B99
		public static Cache currentCacheForWriting
		{
			get
			{
				Cache cache;
				Caching.get_currentCacheForWriting_Injected(out cache);
				return cache;
			}
			set
			{
				Caching.set_currentCacheForWriting_Injected(ref value);
			}
		}

		// Token: 0x06003A0C RID: 14860 RVA: 0x000B29A2 File Offset: 0x000B0BA2
		public static bool ClearCachedVersionInternal_Injected(string assetBundleName, ref Hash128 hash)
		{
			return Caching.ClearCachedVersionInternal_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(assetBundleName), ref hash);
		}

		// Token: 0x06003A0D RID: 14861 RVA: 0x000B29BB File Offset: 0x000B0BBB
		public static bool ClearCachedVersions_Injected(string assetBundleName, ref Hash128 hash, bool keepInputVersion)
		{
			return Caching.ClearCachedVersions_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(assetBundleName), ref hash, keepInputVersion);
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x000B29D8 File Offset: 0x000B0BD8
		public static bool IsVersionCached_Injected(string url, string assetBundleName, ref Hash128 hash)
		{
			return Caching.IsVersionCached_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(url), IL2CPP.ManagedStringToIl2Cpp(assetBundleName), ref hash);
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x000B29FA File Offset: 0x000B0BFA
		public static bool MarkAsUsed_Injected(string url, string assetBundleName, ref Hash128 hash)
		{
			return Caching.MarkAsUsed_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(url), IL2CPP.ManagedStringToIl2Cpp(assetBundleName), ref hash);
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x000B2A1C File Offset: 0x000B0C1C
		public static void AddCache_Injected(string cachePath, bool isReadonly, out Cache ret)
		{
			Caching.AddCache_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(cachePath), isReadonly, out ret);
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x000B2A39 File Offset: 0x000B0C39
		public static void GetCacheAt_Injected(int cacheIndex, out Cache ret)
		{
			Caching.GetCacheAt_InjectedDelegateField(cacheIndex, out ret);
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x000B2A4D File Offset: 0x000B0C4D
		public static void GetCacheByPath_Injected(string cachePath, out Cache ret)
		{
			Caching.GetCacheByPath_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(cachePath), out ret);
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x000B2A66 File Offset: 0x000B0C66
		public static bool RemoveCache_Injected(ref Cache cache)
		{
			return Caching.RemoveCache_InjectedDelegateField(ref cache);
		}

		// Token: 0x06003A14 RID: 14868 RVA: 0x000B2A76 File Offset: 0x000B0C76
		public static void MoveCacheBefore_Injected(ref Cache src, ref Cache dst)
		{
			Caching.MoveCacheBefore_InjectedDelegateField(ref src, ref dst);
		}

		// Token: 0x06003A15 RID: 14869 RVA: 0x000B2A8A File Offset: 0x000B0C8A
		public static void MoveCacheAfter_Injected(ref Cache src, ref Cache dst)
		{
			Caching.MoveCacheAfter_InjectedDelegateField(ref src, ref dst);
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x000B2A9E File Offset: 0x000B0C9E
		public static void get_defaultCache_Injected(out Cache ret)
		{
			Caching.get_defaultCache_InjectedDelegateField(out ret);
		}

		// Token: 0x06003A17 RID: 14871 RVA: 0x000B2AAE File Offset: 0x000B0CAE
		public static void get_currentCacheForWriting_Injected(out Cache ret)
		{
			Caching.get_currentCacheForWriting_InjectedDelegateField(out ret);
		}

		// Token: 0x06003A18 RID: 14872 RVA: 0x000B2ABE File Offset: 0x000B0CBE
		public static void set_currentCacheForWriting_Injected(ref Cache value)
		{
			Caching.set_currentCacheForWriting_InjectedDelegateField(ref value);
		}

		// Token: 0x040025C9 RID: 9673
		private static readonly Caching.get_compressionEnabledDelegate get_compressionEnabledDelegateField = IL2CPP.ResolveICall<Caching.get_compressionEnabledDelegate>("UnityEngine.Caching::get_compressionEnabled");

		// Token: 0x040025CA RID: 9674
		private static readonly Caching.set_compressionEnabledDelegate set_compressionEnabledDelegateField = IL2CPP.ResolveICall<Caching.set_compressionEnabledDelegate>("UnityEngine.Caching::set_compressionEnabled");

		// Token: 0x040025CB RID: 9675
		private static readonly Caching.get_readyDelegate get_readyDelegateField = IL2CPP.ResolveICall<Caching.get_readyDelegate>("UnityEngine.Caching::get_ready");

		// Token: 0x040025CC RID: 9676
		private static readonly Caching.ClearCacheDelegate ClearCacheDelegateField = IL2CPP.ResolveICall<Caching.ClearCacheDelegate>("UnityEngine.Caching::ClearCache");

		// Token: 0x040025CD RID: 9677
		private static readonly Caching.ClearCache_IntDelegate ClearCache_IntDelegateField = IL2CPP.ResolveICall<Caching.ClearCache_IntDelegate>("UnityEngine.Caching::ClearCache_Int");

		// Token: 0x040025CE RID: 9678
		private static readonly Caching.GetCachedVersionsDelegate GetCachedVersionsDelegateField = IL2CPP.ResolveICall<Caching.GetCachedVersionsDelegate>("UnityEngine.Caching::GetCachedVersions");

		// Token: 0x040025CF RID: 9679
		private static readonly Caching.get_spaceOccupiedDelegate get_spaceOccupiedDelegateField = IL2CPP.ResolveICall<Caching.get_spaceOccupiedDelegate>("UnityEngine.Caching::get_spaceOccupied");

		// Token: 0x040025D0 RID: 9680
		private static readonly Caching.get_spaceFreeDelegate get_spaceFreeDelegateField = IL2CPP.ResolveICall<Caching.get_spaceFreeDelegate>("UnityEngine.Caching::get_spaceFree");

		// Token: 0x040025D1 RID: 9681
		private static readonly Caching.get_maximumAvailableDiskSpaceDelegate get_maximumAvailableDiskSpaceDelegateField = IL2CPP.ResolveICall<Caching.get_maximumAvailableDiskSpaceDelegate>("UnityEngine.Caching::get_maximumAvailableDiskSpace");

		// Token: 0x040025D2 RID: 9682
		private static readonly Caching.set_maximumAvailableDiskSpaceDelegate set_maximumAvailableDiskSpaceDelegateField = IL2CPP.ResolveICall<Caching.set_maximumAvailableDiskSpaceDelegate>("UnityEngine.Caching::set_maximumAvailableDiskSpace");

		// Token: 0x040025D3 RID: 9683
		private static readonly Caching.get_expirationDelayDelegate get_expirationDelayDelegateField = IL2CPP.ResolveICall<Caching.get_expirationDelayDelegate>("UnityEngine.Caching::get_expirationDelay");

		// Token: 0x040025D4 RID: 9684
		private static readonly Caching.set_expirationDelayDelegate set_expirationDelayDelegateField = IL2CPP.ResolveICall<Caching.set_expirationDelayDelegate>("UnityEngine.Caching::set_expirationDelay");

		// Token: 0x040025D5 RID: 9685
		private static readonly Caching.get_cacheCountDelegate get_cacheCountDelegateField = IL2CPP.ResolveICall<Caching.get_cacheCountDelegate>("UnityEngine.Caching::get_cacheCount");

		// Token: 0x040025D6 RID: 9686
		private static readonly Caching.ClearCachedVersionInternal_InjectedDelegate ClearCachedVersionInternal_InjectedDelegateField = IL2CPP.ResolveICall<Caching.ClearCachedVersionInternal_InjectedDelegate>("UnityEngine.Caching::ClearCachedVersionInternal_Injected");

		// Token: 0x040025D7 RID: 9687
		private static readonly Caching.ClearCachedVersions_InjectedDelegate ClearCachedVersions_InjectedDelegateField = IL2CPP.ResolveICall<Caching.ClearCachedVersions_InjectedDelegate>("UnityEngine.Caching::ClearCachedVersions_Injected");

		// Token: 0x040025D8 RID: 9688
		private static readonly Caching.IsVersionCached_InjectedDelegate IsVersionCached_InjectedDelegateField = IL2CPP.ResolveICall<Caching.IsVersionCached_InjectedDelegate>("UnityEngine.Caching::IsVersionCached_Injected");

		// Token: 0x040025D9 RID: 9689
		private static readonly Caching.MarkAsUsed_InjectedDelegate MarkAsUsed_InjectedDelegateField = IL2CPP.ResolveICall<Caching.MarkAsUsed_InjectedDelegate>("UnityEngine.Caching::MarkAsUsed_Injected");

		// Token: 0x040025DA RID: 9690
		private static readonly Caching.AddCache_InjectedDelegate AddCache_InjectedDelegateField = IL2CPP.ResolveICall<Caching.AddCache_InjectedDelegate>("UnityEngine.Caching::AddCache_Injected");

		// Token: 0x040025DB RID: 9691
		private static readonly Caching.GetCacheAt_InjectedDelegate GetCacheAt_InjectedDelegateField = IL2CPP.ResolveICall<Caching.GetCacheAt_InjectedDelegate>("UnityEngine.Caching::GetCacheAt_Injected");

		// Token: 0x040025DC RID: 9692
		private static readonly Caching.GetCacheByPath_InjectedDelegate GetCacheByPath_InjectedDelegateField = IL2CPP.ResolveICall<Caching.GetCacheByPath_InjectedDelegate>("UnityEngine.Caching::GetCacheByPath_Injected");

		// Token: 0x040025DD RID: 9693
		private static readonly Caching.RemoveCache_InjectedDelegate RemoveCache_InjectedDelegateField = IL2CPP.ResolveICall<Caching.RemoveCache_InjectedDelegate>("UnityEngine.Caching::RemoveCache_Injected");

		// Token: 0x040025DE RID: 9694
		private static readonly Caching.MoveCacheBefore_InjectedDelegate MoveCacheBefore_InjectedDelegateField = IL2CPP.ResolveICall<Caching.MoveCacheBefore_InjectedDelegate>("UnityEngine.Caching::MoveCacheBefore_Injected");

		// Token: 0x040025DF RID: 9695
		private static readonly Caching.MoveCacheAfter_InjectedDelegate MoveCacheAfter_InjectedDelegateField = IL2CPP.ResolveICall<Caching.MoveCacheAfter_InjectedDelegate>("UnityEngine.Caching::MoveCacheAfter_Injected");

		// Token: 0x040025E0 RID: 9696
		private static readonly Caching.get_defaultCache_InjectedDelegate get_defaultCache_InjectedDelegateField = IL2CPP.ResolveICall<Caching.get_defaultCache_InjectedDelegate>("UnityEngine.Caching::get_defaultCache_Injected");

		// Token: 0x040025E1 RID: 9697
		private static readonly Caching.get_currentCacheForWriting_InjectedDelegate get_currentCacheForWriting_InjectedDelegateField = IL2CPP.ResolveICall<Caching.get_currentCacheForWriting_InjectedDelegate>("UnityEngine.Caching::get_currentCacheForWriting_Injected");

		// Token: 0x040025E2 RID: 9698
		private static readonly Caching.set_currentCacheForWriting_InjectedDelegate set_currentCacheForWriting_InjectedDelegateField = IL2CPP.ResolveICall<Caching.set_currentCacheForWriting_InjectedDelegate>("UnityEngine.Caching::set_currentCacheForWriting_Injected");

		// Token: 0x02000BAB RID: 2987
		// (Invoke) Token: 0x06003A1A RID: 14874
		private delegate bool get_compressionEnabledDelegate();

		// Token: 0x02000BAC RID: 2988
		// (Invoke) Token: 0x06003A1C RID: 14876
		private delegate void set_compressionEnabledDelegate(bool value);

		// Token: 0x02000BAD RID: 2989
		// (Invoke) Token: 0x06003A1E RID: 14878
		private delegate bool get_readyDelegate();

		// Token: 0x02000BAE RID: 2990
		// (Invoke) Token: 0x06003A20 RID: 14880
		private delegate bool ClearCacheDelegate();

		// Token: 0x02000BAF RID: 2991
		// (Invoke) Token: 0x06003A22 RID: 14882
		private delegate bool ClearCache_IntDelegate(int expiration);

		// Token: 0x02000BB0 RID: 2992
		// (Invoke) Token: 0x06003A24 RID: 14884
		private delegate IntPtr GetCachedVersionsDelegate(IntPtr assetBundleName);

		// Token: 0x02000BB1 RID: 2993
		// (Invoke) Token: 0x06003A26 RID: 14886
		private delegate long get_spaceOccupiedDelegate();

		// Token: 0x02000BB2 RID: 2994
		// (Invoke) Token: 0x06003A28 RID: 14888
		private delegate long get_spaceFreeDelegate();

		// Token: 0x02000BB3 RID: 2995
		// (Invoke) Token: 0x06003A2A RID: 14890
		private delegate long get_maximumAvailableDiskSpaceDelegate();

		// Token: 0x02000BB4 RID: 2996
		// (Invoke) Token: 0x06003A2C RID: 14892
		private delegate void set_maximumAvailableDiskSpaceDelegate(long value);

		// Token: 0x02000BB5 RID: 2997
		// (Invoke) Token: 0x06003A2E RID: 14894
		private delegate int get_expirationDelayDelegate();

		// Token: 0x02000BB6 RID: 2998
		// (Invoke) Token: 0x06003A30 RID: 14896
		private delegate void set_expirationDelayDelegate(int value);

		// Token: 0x02000BB7 RID: 2999
		// (Invoke) Token: 0x06003A32 RID: 14898
		private delegate int get_cacheCountDelegate();

		// Token: 0x02000BB8 RID: 3000
		// (Invoke) Token: 0x06003A34 RID: 14900
		private delegate bool ClearCachedVersionInternal_InjectedDelegate(IntPtr assetBundleName, IntPtr hash);

		// Token: 0x02000BB9 RID: 3001
		// (Invoke) Token: 0x06003A36 RID: 14902
		private delegate bool ClearCachedVersions_InjectedDelegate(IntPtr assetBundleName, IntPtr hash, bool keepInputVersion);

		// Token: 0x02000BBA RID: 3002
		// (Invoke) Token: 0x06003A38 RID: 14904
		private delegate bool IsVersionCached_InjectedDelegate(IntPtr url, IntPtr assetBundleName, IntPtr hash);

		// Token: 0x02000BBB RID: 3003
		// (Invoke) Token: 0x06003A3A RID: 14906
		private delegate bool MarkAsUsed_InjectedDelegate(IntPtr url, IntPtr assetBundleName, IntPtr hash);

		// Token: 0x02000BBC RID: 3004
		// (Invoke) Token: 0x06003A3C RID: 14908
		private delegate void AddCache_InjectedDelegate(IntPtr cachePath, bool isReadonly, [Out] IntPtr ret);

		// Token: 0x02000BBD RID: 3005
		// (Invoke) Token: 0x06003A3E RID: 14910
		private delegate void GetCacheAt_InjectedDelegate(int cacheIndex, [Out] IntPtr ret);

		// Token: 0x02000BBE RID: 3006
		// (Invoke) Token: 0x06003A40 RID: 14912
		private delegate void GetCacheByPath_InjectedDelegate(IntPtr cachePath, [Out] IntPtr ret);

		// Token: 0x02000BBF RID: 3007
		// (Invoke) Token: 0x06003A42 RID: 14914
		private delegate bool RemoveCache_InjectedDelegate(IntPtr cache);

		// Token: 0x02000BC0 RID: 3008
		// (Invoke) Token: 0x06003A44 RID: 14916
		private delegate void MoveCacheBefore_InjectedDelegate(IntPtr src, IntPtr dst);

		// Token: 0x02000BC1 RID: 3009
		// (Invoke) Token: 0x06003A46 RID: 14918
		private delegate void MoveCacheAfter_InjectedDelegate(IntPtr src, IntPtr dst);

		// Token: 0x02000BC2 RID: 3010
		// (Invoke) Token: 0x06003A48 RID: 14920
		private delegate void get_defaultCache_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000BC3 RID: 3011
		// (Invoke) Token: 0x06003A4A RID: 14922
		private delegate void get_currentCacheForWriting_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000BC4 RID: 3012
		// (Invoke) Token: 0x06003A4C RID: 14924
		private delegate void set_currentCacheForWriting_InjectedDelegate(IntPtr value);
	}
}
