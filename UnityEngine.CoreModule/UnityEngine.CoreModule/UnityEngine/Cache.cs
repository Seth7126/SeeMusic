using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000BC5 RID: 3013
	public struct Cache
	{
		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06003A4D RID: 14925 RVA: 0x000B2AD0 File Offset: 0x000B0CD0
		public int handle
		{
			get
			{
				return this.m_Handle;
			}
		}

		// Token: 0x06003A4E RID: 14926 RVA: 0x000B2AE8 File Offset: 0x000B0CE8
		public static bool operator ==(Cache lhs, Cache rhs)
		{
			return lhs.handle == rhs.handle;
		}

		// Token: 0x06003A4F RID: 14927 RVA: 0x000B2B0C File Offset: 0x000B0D0C
		public static bool operator !=(Cache lhs, Cache rhs)
		{
			return lhs.handle != rhs.handle;
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x000B2B34 File Offset: 0x000B0D34
		public override int GetHashCode()
		{
			return this.m_Handle;
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x000B2B4C File Offset: 0x000B0D4C
		public override bool Equals(Object other)
		{
			return other is Cache && this.Equals((Cache)other);
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x000B2B78 File Offset: 0x000B0D78
		public bool Equals(Cache other)
		{
			return this.handle == other.handle;
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06003A53 RID: 14931 RVA: 0x000B2B9C File Offset: 0x000B0D9C
		public bool valid
		{
			get
			{
				return Cache.Cache_IsValid(this.m_Handle);
			}
		}

		// Token: 0x06003A54 RID: 14932 RVA: 0x000B2BB9 File Offset: 0x000B0DB9
		public static bool Cache_IsValid(int handle)
		{
			return Cache.Cache_IsValidDelegateField(handle);
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06003A56 RID: 14934 RVA: 0x000B2C9C File Offset: 0x000B0E9C
		public bool ready
		{
			get
			{
				return Cache.Cache_IsReady(this.m_Handle);
			}
		}

		// Token: 0x06003A57 RID: 14935 RVA: 0x000B2CB9 File Offset: 0x000B0EB9
		public static bool Cache_IsReady(int handle)
		{
			return Cache.Cache_IsReadyDelegateField(handle);
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06003A58 RID: 14936 RVA: 0x000B2CCC File Offset: 0x000B0ECC
		public bool readOnly
		{
			get
			{
				return Cache.Cache_IsReadonly(this.m_Handle);
			}
		}

		// Token: 0x06003A59 RID: 14937 RVA: 0x000B2CE9 File Offset: 0x000B0EE9
		public static bool Cache_IsReadonly(int handle)
		{
			return Cache.Cache_IsReadonlyDelegateField(handle);
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06003A5A RID: 14938 RVA: 0x000B2CFC File Offset: 0x000B0EFC
		public string path
		{
			get
			{
				return Cache.Cache_GetPath(this.m_Handle);
			}
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x000B2D1C File Offset: 0x000B0F1C
		public static string Cache_GetPath(int handle)
		{
			IntPtr intPtr = Cache.Cache_GetPathDelegateField(handle);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06003A5C RID: 14940 RVA: 0x000B2D44 File Offset: 0x000B0F44
		public int index
		{
			get
			{
				return Cache.Cache_GetIndex(this.m_Handle);
			}
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x000B2D61 File Offset: 0x000B0F61
		public static int Cache_GetIndex(int handle)
		{
			return Cache.Cache_GetIndexDelegateField(handle);
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06003A5E RID: 14942 RVA: 0x000B2D74 File Offset: 0x000B0F74
		public long spaceFree
		{
			get
			{
				return Cache.Cache_GetSpaceFree(this.m_Handle);
			}
		}

		// Token: 0x06003A5F RID: 14943 RVA: 0x000B2D91 File Offset: 0x000B0F91
		public static long Cache_GetSpaceFree(int handle)
		{
			return Cache.Cache_GetSpaceFreeDelegateField(handle);
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06003A60 RID: 14944 RVA: 0x000B2DA4 File Offset: 0x000B0FA4
		// (set) Token: 0x06003A61 RID: 14945 RVA: 0x000B2DC1 File Offset: 0x000B0FC1
		public long maximumAvailableStorageSpace
		{
			get
			{
				return Cache.Cache_GetMaximumDiskSpaceAvailable(this.m_Handle);
			}
			set
			{
				Cache.Cache_SetMaximumDiskSpaceAvailable(this.m_Handle, value);
			}
		}

		// Token: 0x06003A62 RID: 14946 RVA: 0x000B2DD1 File Offset: 0x000B0FD1
		public static long Cache_GetMaximumDiskSpaceAvailable(int handle)
		{
			return Cache.Cache_GetMaximumDiskSpaceAvailableDelegateField(handle);
		}

		// Token: 0x06003A63 RID: 14947 RVA: 0x000B2DE1 File Offset: 0x000B0FE1
		public static void Cache_SetMaximumDiskSpaceAvailable(int handle, long value)
		{
			Cache.Cache_SetMaximumDiskSpaceAvailableDelegateField(handle, value);
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06003A64 RID: 14948 RVA: 0x000B2DF8 File Offset: 0x000B0FF8
		public long spaceOccupied
		{
			get
			{
				return Cache.Cache_GetCachingDiskSpaceUsed(this.m_Handle);
			}
		}

		// Token: 0x06003A65 RID: 14949 RVA: 0x000B2E15 File Offset: 0x000B1015
		public static long Cache_GetCachingDiskSpaceUsed(int handle)
		{
			return Cache.Cache_GetCachingDiskSpaceUsedDelegateField(handle);
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06003A66 RID: 14950 RVA: 0x000B2E28 File Offset: 0x000B1028
		// (set) Token: 0x06003A67 RID: 14951 RVA: 0x000B2E45 File Offset: 0x000B1045
		public int expirationDelay
		{
			get
			{
				return Cache.Cache_GetExpirationDelay(this.m_Handle);
			}
			set
			{
				Cache.Cache_SetExpirationDelay(this.m_Handle, value);
			}
		}

		// Token: 0x06003A68 RID: 14952 RVA: 0x000B2E55 File Offset: 0x000B1055
		public static int Cache_GetExpirationDelay(int handle)
		{
			return Cache.Cache_GetExpirationDelayDelegateField(handle);
		}

		// Token: 0x06003A69 RID: 14953 RVA: 0x000B2E65 File Offset: 0x000B1065
		public static void Cache_SetExpirationDelay(int handle, int value)
		{
			Cache.Cache_SetExpirationDelayDelegateField(handle, value);
		}

		// Token: 0x06003A6A RID: 14954 RVA: 0x000B2E7C File Offset: 0x000B107C
		public bool ClearCache()
		{
			return Cache.Cache_ClearCache(this.m_Handle);
		}

		// Token: 0x06003A6B RID: 14955 RVA: 0x000B2E99 File Offset: 0x000B1099
		public static bool Cache_ClearCache(int handle)
		{
			return Cache.Cache_ClearCacheDelegateField(handle);
		}

		// Token: 0x06003A6C RID: 14956 RVA: 0x000B2EAC File Offset: 0x000B10AC
		public bool ClearCache(int expiration)
		{
			return Cache.Cache_ClearCache_Expiration(this.m_Handle, expiration);
		}

		// Token: 0x06003A6D RID: 14957 RVA: 0x000B2ECA File Offset: 0x000B10CA
		public static bool Cache_ClearCache_Expiration(int handle, int expiration)
		{
			return Cache.Cache_ClearCache_ExpirationDelegateField(handle, expiration);
		}

		// Token: 0x040025E3 RID: 9699
		public int m_Handle;

		// Token: 0x040025E4 RID: 9700
		private static readonly Cache.Cache_IsValidDelegate Cache_IsValidDelegateField = IL2CPP.ResolveICall<Cache.Cache_IsValidDelegate>("UnityEngine.Cache::Cache_IsValid");

		// Token: 0x040025E5 RID: 9701
		private static readonly Cache.Cache_IsReadyDelegate Cache_IsReadyDelegateField = IL2CPP.ResolveICall<Cache.Cache_IsReadyDelegate>("UnityEngine.Cache::Cache_IsReady");

		// Token: 0x040025E6 RID: 9702
		private static readonly Cache.Cache_IsReadonlyDelegate Cache_IsReadonlyDelegateField = IL2CPP.ResolveICall<Cache.Cache_IsReadonlyDelegate>("UnityEngine.Cache::Cache_IsReadonly");

		// Token: 0x040025E7 RID: 9703
		private static readonly Cache.Cache_GetPathDelegate Cache_GetPathDelegateField = IL2CPP.ResolveICall<Cache.Cache_GetPathDelegate>("UnityEngine.Cache::Cache_GetPath");

		// Token: 0x040025E8 RID: 9704
		private static readonly Cache.Cache_GetIndexDelegate Cache_GetIndexDelegateField = IL2CPP.ResolveICall<Cache.Cache_GetIndexDelegate>("UnityEngine.Cache::Cache_GetIndex");

		// Token: 0x040025E9 RID: 9705
		private static readonly Cache.Cache_GetSpaceFreeDelegate Cache_GetSpaceFreeDelegateField = IL2CPP.ResolveICall<Cache.Cache_GetSpaceFreeDelegate>("UnityEngine.Cache::Cache_GetSpaceFree");

		// Token: 0x040025EA RID: 9706
		private static readonly Cache.Cache_GetMaximumDiskSpaceAvailableDelegate Cache_GetMaximumDiskSpaceAvailableDelegateField = IL2CPP.ResolveICall<Cache.Cache_GetMaximumDiskSpaceAvailableDelegate>("UnityEngine.Cache::Cache_GetMaximumDiskSpaceAvailable");

		// Token: 0x040025EB RID: 9707
		private static readonly Cache.Cache_SetMaximumDiskSpaceAvailableDelegate Cache_SetMaximumDiskSpaceAvailableDelegateField = IL2CPP.ResolveICall<Cache.Cache_SetMaximumDiskSpaceAvailableDelegate>("UnityEngine.Cache::Cache_SetMaximumDiskSpaceAvailable");

		// Token: 0x040025EC RID: 9708
		private static readonly Cache.Cache_GetCachingDiskSpaceUsedDelegate Cache_GetCachingDiskSpaceUsedDelegateField = IL2CPP.ResolveICall<Cache.Cache_GetCachingDiskSpaceUsedDelegate>("UnityEngine.Cache::Cache_GetCachingDiskSpaceUsed");

		// Token: 0x040025ED RID: 9709
		private static readonly Cache.Cache_GetExpirationDelayDelegate Cache_GetExpirationDelayDelegateField = IL2CPP.ResolveICall<Cache.Cache_GetExpirationDelayDelegate>("UnityEngine.Cache::Cache_GetExpirationDelay");

		// Token: 0x040025EE RID: 9710
		private static readonly Cache.Cache_SetExpirationDelayDelegate Cache_SetExpirationDelayDelegateField = IL2CPP.ResolveICall<Cache.Cache_SetExpirationDelayDelegate>("UnityEngine.Cache::Cache_SetExpirationDelay");

		// Token: 0x040025EF RID: 9711
		private static readonly Cache.Cache_ClearCacheDelegate Cache_ClearCacheDelegateField = IL2CPP.ResolveICall<Cache.Cache_ClearCacheDelegate>("UnityEngine.Cache::Cache_ClearCache");

		// Token: 0x040025F0 RID: 9712
		private static readonly Cache.Cache_ClearCache_ExpirationDelegate Cache_ClearCache_ExpirationDelegateField = IL2CPP.ResolveICall<Cache.Cache_ClearCache_ExpirationDelegate>("UnityEngine.Cache::Cache_ClearCache_Expiration");

		// Token: 0x02000BC6 RID: 3014
		// (Invoke) Token: 0x06003A6F RID: 14959
		private delegate bool Cache_IsValidDelegate(int handle);

		// Token: 0x02000BC7 RID: 3015
		// (Invoke) Token: 0x06003A71 RID: 14961
		private delegate bool Cache_IsReadyDelegate(int handle);

		// Token: 0x02000BC8 RID: 3016
		// (Invoke) Token: 0x06003A73 RID: 14963
		private delegate bool Cache_IsReadonlyDelegate(int handle);

		// Token: 0x02000BC9 RID: 3017
		// (Invoke) Token: 0x06003A75 RID: 14965
		private delegate IntPtr Cache_GetPathDelegate(int handle);

		// Token: 0x02000BCA RID: 3018
		// (Invoke) Token: 0x06003A77 RID: 14967
		private delegate int Cache_GetIndexDelegate(int handle);

		// Token: 0x02000BCB RID: 3019
		// (Invoke) Token: 0x06003A79 RID: 14969
		private delegate long Cache_GetSpaceFreeDelegate(int handle);

		// Token: 0x02000BCC RID: 3020
		// (Invoke) Token: 0x06003A7B RID: 14971
		private delegate long Cache_GetMaximumDiskSpaceAvailableDelegate(int handle);

		// Token: 0x02000BCD RID: 3021
		// (Invoke) Token: 0x06003A7D RID: 14973
		private delegate void Cache_SetMaximumDiskSpaceAvailableDelegate(int handle, long value);

		// Token: 0x02000BCE RID: 3022
		// (Invoke) Token: 0x06003A7F RID: 14975
		private delegate long Cache_GetCachingDiskSpaceUsedDelegate(int handle);

		// Token: 0x02000BCF RID: 3023
		// (Invoke) Token: 0x06003A81 RID: 14977
		private delegate int Cache_GetExpirationDelayDelegate(int handle);

		// Token: 0x02000BD0 RID: 3024
		// (Invoke) Token: 0x06003A83 RID: 14979
		private delegate void Cache_SetExpirationDelayDelegate(int handle, int value);

		// Token: 0x02000BD1 RID: 3025
		// (Invoke) Token: 0x06003A85 RID: 14981
		private delegate bool Cache_ClearCacheDelegate(int handle);

		// Token: 0x02000BD2 RID: 3026
		// (Invoke) Token: 0x06003A87 RID: 14983
		private delegate bool Cache_ClearCache_ExpirationDelegate(int handle, int expiration);
	}
}
