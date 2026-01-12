using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.AI
{
	// Token: 0x020000B7 RID: 183
	public static class NavMeshBuilder
	{
		// Token: 0x06000268 RID: 616 RVA: 0x0000240C File Offset: 0x0000060C
		public static void CollectSources(Bounds includedWorldBounds, int includedLayerMask, NavMeshCollectGeometry geometry, int defaultArea, List<NavMeshBuildMarkup> markups, List<NavMeshBuildSource> results)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000240C File Offset: 0x0000060C
		public static void CollectSources(Transform root, int includedLayerMask, NavMeshCollectGeometry geometry, int defaultArea, List<NavMeshBuildMarkup> markups, List<NavMeshBuildSource> results)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00004362 File Offset: 0x00002562
		public static Il2CppStructArray<NavMeshBuildSource> CollectSourcesInternal(int includedLayerMask, Bounds includedWorldBounds, Transform root, bool useBounds, NavMeshCollectGeometry geometry, int defaultArea, Il2CppStructArray<NavMeshBuildMarkup> markups)
		{
			return NavMeshBuilder.CollectSourcesInternal_Injected(includedLayerMask, ref includedWorldBounds, root, useBounds, geometry, defaultArea, markups);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00004374 File Offset: 0x00002574
		public static NavMeshData BuildNavMeshData(NavMeshBuildSettings buildSettings, List<NavMeshBuildSource> sources, Bounds localBounds, Vector3 position, Quaternion rotation)
		{
			bool flag = sources == null;
			if (flag)
			{
				throw new ArgumentNullException("sources");
			}
			NavMeshData navMeshData = new NavMeshData(buildSettings.agentTypeID)
			{
				position = position,
				rotation = rotation
			};
			NavMeshBuilder.UpdateNavMeshDataListInternal(navMeshData, buildSettings, sources, localBounds);
			return navMeshData;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x000043C4 File Offset: 0x000025C4
		public static bool UpdateNavMeshData(NavMeshData data, NavMeshBuildSettings buildSettings, List<NavMeshBuildSource> sources, Bounds localBounds)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = sources == null;
			if (flag2)
			{
				throw new ArgumentNullException("sources");
			}
			return NavMeshBuilder.UpdateNavMeshDataListInternal(data, buildSettings, sources, localBounds);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00004408 File Offset: 0x00002608
		public static bool UpdateNavMeshDataListInternal(NavMeshData data, NavMeshBuildSettings buildSettings, Object sources, Bounds localBounds)
		{
			return NavMeshBuilder.UpdateNavMeshDataListInternal_Injected(data, ref buildSettings, sources, ref localBounds);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00004418 File Offset: 0x00002618
		public static AsyncOperation UpdateNavMeshDataAsync(NavMeshData data, NavMeshBuildSettings buildSettings, List<NavMeshBuildSource> sources, Bounds localBounds)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = sources == null;
			if (flag2)
			{
				throw new ArgumentNullException("sources");
			}
			return NavMeshBuilder.UpdateNavMeshDataAsyncListInternal(data, buildSettings, sources, localBounds);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000445C File Offset: 0x0000265C
		public static void Cancel(NavMeshData data)
		{
			NavMeshBuilder.CancelDelegateField(IL2CPP.Il2CppObjectBaseToPtr(data));
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000044AF File Offset: 0x000026AF
		public static AsyncOperation UpdateNavMeshDataAsyncListInternal(NavMeshData data, NavMeshBuildSettings buildSettings, Object sources, Bounds localBounds)
		{
			return NavMeshBuilder.UpdateNavMeshDataAsyncListInternal_Injected(data, ref buildSettings, sources, ref localBounds);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x000044BC File Offset: 0x000026BC
		public static Il2CppStructArray<NavMeshBuildSource> CollectSourcesInternal_Injected(int includedLayerMask, ref Bounds includedWorldBounds, Transform root, bool useBounds, NavMeshCollectGeometry geometry, int defaultArea, Il2CppStructArray<NavMeshBuildMarkup> markups)
		{
			IntPtr intPtr = NavMeshBuilder.CollectSourcesInternal_InjectedDelegateField(includedLayerMask, ref includedWorldBounds, IL2CPP.Il2CppObjectBaseToPtr(root), useBounds, geometry, defaultArea, IL2CPP.Il2CppObjectBaseToPtr(markups));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<NavMeshBuildSource>>(intPtr2) : null;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00004511 File Offset: 0x00002711
		public static bool UpdateNavMeshDataListInternal_Injected(NavMeshData data, ref NavMeshBuildSettings buildSettings, Object sources, ref Bounds localBounds)
		{
			return NavMeshBuilder.UpdateNavMeshDataListInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(data), ref buildSettings, IL2CPP.Il2CppObjectBaseToPtr(sources), ref localBounds);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00004538 File Offset: 0x00002738
		public static AsyncOperation UpdateNavMeshDataAsyncListInternal_Injected(NavMeshData data, ref NavMeshBuildSettings buildSettings, Object sources, ref Bounds localBounds)
		{
			IntPtr intPtr = NavMeshBuilder.UpdateNavMeshDataAsyncListInternal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(data), ref buildSettings, IL2CPP.Il2CppObjectBaseToPtr(sources), ref localBounds);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr2) : null;
		}

		// Token: 0x040000FA RID: 250
		private static readonly NavMeshBuilder.CancelDelegate CancelDelegateField = IL2CPP.ResolveICall<NavMeshBuilder.CancelDelegate>("UnityEngine.AI.NavMeshBuilder::Cancel");

		// Token: 0x040000FB RID: 251
		private static readonly NavMeshBuilder.CollectSourcesInternal_InjectedDelegate CollectSourcesInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshBuilder.CollectSourcesInternal_InjectedDelegate>("UnityEngine.AI.NavMeshBuilder::CollectSourcesInternal_Injected");

		// Token: 0x040000FC RID: 252
		private static readonly NavMeshBuilder.UpdateNavMeshDataListInternal_InjectedDelegate UpdateNavMeshDataListInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshBuilder.UpdateNavMeshDataListInternal_InjectedDelegate>("UnityEngine.AI.NavMeshBuilder::UpdateNavMeshDataListInternal_Injected");

		// Token: 0x040000FD RID: 253
		private static readonly NavMeshBuilder.UpdateNavMeshDataAsyncListInternal_InjectedDelegate UpdateNavMeshDataAsyncListInternal_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshBuilder.UpdateNavMeshDataAsyncListInternal_InjectedDelegate>("UnityEngine.AI.NavMeshBuilder::UpdateNavMeshDataAsyncListInternal_Injected");

		// Token: 0x020000B8 RID: 184
		// (Invoke) Token: 0x06000276 RID: 630
		private delegate void CancelDelegate(IntPtr data);

		// Token: 0x020000B9 RID: 185
		// (Invoke) Token: 0x06000278 RID: 632
		private delegate IntPtr CollectSourcesInternal_InjectedDelegate(int includedLayerMask, IntPtr includedWorldBounds, IntPtr root, bool useBounds, NavMeshCollectGeometry geometry, int defaultArea, IntPtr markups);

		// Token: 0x020000BA RID: 186
		// (Invoke) Token: 0x0600027A RID: 634
		private delegate bool UpdateNavMeshDataListInternal_InjectedDelegate(IntPtr data, IntPtr buildSettings, IntPtr sources, IntPtr localBounds);

		// Token: 0x020000BB RID: 187
		// (Invoke) Token: 0x0600027C RID: 636
		private delegate IntPtr UpdateNavMeshDataAsyncListInternal_InjectedDelegate(IntPtr data, IntPtr buildSettings, IntPtr sources, IntPtr localBounds);
	}
}
