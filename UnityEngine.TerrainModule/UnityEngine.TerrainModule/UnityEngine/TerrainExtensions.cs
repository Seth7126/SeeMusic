using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000D5 RID: 213
	public static class TerrainExtensions
	{
		// Token: 0x0600032C RID: 812 RVA: 0x00006D10 File Offset: 0x00004F10
		public static void UpdateGIMaterials(Terrain terrain)
		{
			bool flag = terrain.terrainData == null;
			if (flag)
			{
				throw new ArgumentException("Invalid terrainData.");
			}
			TerrainExtensions.UpdateGIMaterialsForTerrain(terrain.GetInstanceID(), new Rect(0f, 0f, 1f, 1f));
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00006D60 File Offset: 0x00004F60
		public static void UpdateGIMaterials(Terrain terrain, int x, int y, int width, int height)
		{
			bool flag = terrain.terrainData == null;
			if (flag)
			{
				throw new ArgumentException("Invalid terrainData.");
			}
			float num = (float)terrain.terrainData.alphamapWidth;
			float num2 = (float)terrain.terrainData.alphamapHeight;
			TerrainExtensions.UpdateGIMaterialsForTerrain(terrain.GetInstanceID(), new Rect((float)x / num, (float)y / num2, (float)width / num, (float)height / num2));
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00006DC5 File Offset: 0x00004FC5
		public static void UpdateGIMaterialsForTerrain(int terrainInstanceID, Rect uvBounds)
		{
			TerrainExtensions.UpdateGIMaterialsForTerrain_Injected(terrainInstanceID, ref uvBounds);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00006DCF File Offset: 0x00004FCF
		public static void UpdateGIMaterialsForTerrain_Injected(int terrainInstanceID, ref Rect uvBounds)
		{
			TerrainExtensions.UpdateGIMaterialsForTerrain_InjectedDelegateField(terrainInstanceID, ref uvBounds);
		}

		// Token: 0x04000138 RID: 312
		private static readonly TerrainExtensions.UpdateGIMaterialsForTerrain_InjectedDelegate UpdateGIMaterialsForTerrain_InjectedDelegateField = IL2CPP.ResolveICall<TerrainExtensions.UpdateGIMaterialsForTerrain_InjectedDelegate>("UnityEngine.TerrainExtensions::UpdateGIMaterialsForTerrain_Injected");

		// Token: 0x020000D6 RID: 214
		// (Invoke) Token: 0x06000332 RID: 818
		private delegate void UpdateGIMaterialsForTerrain_InjectedDelegate(int terrainInstanceID, IntPtr uvBounds);
	}
}
