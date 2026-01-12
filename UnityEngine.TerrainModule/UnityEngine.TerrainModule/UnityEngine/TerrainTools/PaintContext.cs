using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.TerrainTools
{
	// Token: 0x020000DC RID: 220
	public class PaintContext
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600033D RID: 829 RVA: 0x00003468 File Offset: 0x00001668
		public Terrain originTerrain
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00003468 File Offset: 0x00001668
		public RectInt pixelRect
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600033F RID: 831 RVA: 0x00003468 File Offset: 0x00001668
		public int targetTextureWidth
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00003468 File Offset: 0x00001668
		public int targetTextureHeight
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00003468 File Offset: 0x00001668
		public Vector2 pixelSize
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00003468 File Offset: 0x00001668
		public RenderTexture sourceRenderTexture
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00003468 File Offset: 0x00001668
		public RenderTexture destinationRenderTexture
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00003468 File Offset: 0x00001668
		public RenderTexture oldRenderTexture
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00003468 File Offset: 0x00001668
		public int terrainCount
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00003468 File Offset: 0x00001668
		public Terrain GetTerrain(int terrainIndex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00003468 File Offset: 0x00001668
		public RectInt GetClippedPixelRectInTerrainPixels(int terrainIndex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00003468 File Offset: 0x00001668
		public RectInt GetClippedPixelRectInRenderTexturePixels(int terrainIndex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00003468 File Offset: 0x00001668
		public float heightWorldSpaceMin
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00003468 File Offset: 0x00001668
		public float heightWorldSpaceSize
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00006E85 File Offset: 0x00005085
		public static float kNormalizedHeightScale
		{
			get
			{
				return 0.4999771f;
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00006E8C File Offset: 0x0000508C
		public static int ClampContextResolution(int resolution)
		{
			return Mathf.Clamp(resolution, 1, 8192);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00006EAC File Offset: 0x000050AC
		public static PaintContext CreateFromBounds(Terrain terrain, Rect boundsInTerrainSpace, int inputTextureWidth, int inputTextureHeight, [Optional] int extraBorderPixels, [Optional] bool sharedBoundaryTexel, [Optional] bool fillOutsideTerrain)
		{
			return new PaintContext(terrain, TerrainPaintUtility.CalcPixelRectFromBounds(terrain, boundsInTerrainSpace, inputTextureWidth, inputTextureHeight, extraBorderPixels, sharedBoundaryTexel), inputTextureWidth, inputTextureHeight, sharedBoundaryTexel, fillOutsideTerrain);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00003468 File Offset: 0x00001668
		public void FindTerrainTilesUnlimited(bool sharedBoundaryTexel, bool fillOutsideTerrain)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00006ED8 File Offset: 0x000050D8
		public void CreateRenderTargets(RenderTextureFormat colorFormat)
		{
			int num = PaintContext.ClampContextResolution(this.pixelRect.width);
			int num2 = PaintContext.ClampContextResolution(this.pixelRect.height);
			bool flag = num != this.pixelRect.width || num2 != this.pixelRect.height;
			if (flag)
			{
				string text = "\nTERRAIN EDITOR INTERNAL ERROR: An attempt to create a PaintContext with dimensions of {0}x{1} was made,\nwhereas the maximum supported resolution is {2}. The size has been clamped to {3}.";
				Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(4L);
				il2CppReferenceArray[0] = this.pixelRect.width;
				il2CppReferenceArray[1] = this.pixelRect.height;
				il2CppReferenceArray[2] = 8192;
				il2CppReferenceArray[3] = 8192;
				Debug.LogWarning(string.Format(text, il2CppReferenceArray));
			}
			this.sourceRenderTexture = RenderTexture.GetTemporary(num, num2, 16, colorFormat, RenderTextureReadWrite.Linear);
			this.destinationRenderTexture = RenderTexture.GetTemporary(num, num2, 0, colorFormat, RenderTextureReadWrite.Linear);
			this.sourceRenderTexture.wrapMode = TextureWrapMode.Clamp;
			this.sourceRenderTexture.filterMode = FilterMode.Point;
			this.oldRenderTexture = RenderTexture.active;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00006FE4 File Offset: 0x000051E4
		public void Cleanup([Optional] bool restoreRenderTexture)
		{
			if (restoreRenderTexture)
			{
				RenderTexture.active = this.oldRenderTexture;
			}
			RenderTexture.ReleaseTemporary(this.sourceRenderTexture);
			RenderTexture.ReleaseTemporary(this.destinationRenderTexture);
			this.sourceRenderTexture = null;
			this.destinationRenderTexture = null;
			this.oldRenderTexture = null;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00003468 File Offset: 0x00001668
		public void GatherHeightmap()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00003468 File Offset: 0x00001668
		public void ScatterHeightmap(string editorUndoName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00003468 File Offset: 0x00001668
		public void GatherHoles()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00003468 File Offset: 0x00001668
		public void ScatterHoles(string editorUndoName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00003468 File Offset: 0x00001668
		public void GatherNormals()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00003468 File Offset: 0x00001668
		public PaintContext.SplatmapUserData GetTerrainLayerUserData(PaintContext.ITerrainInfo context, [Optional] TerrainLayer terrainLayer, [Optional] bool addLayerIfDoesntExist)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00003468 File Offset: 0x00001668
		public void GatherAlphamap(TerrainLayer inputLayer, [Optional] bool addLayerIfDoesntExist)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00003468 File Offset: 0x00001668
		public void ScatterAlphamap(string editorUndoName)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00003468 File Offset: 0x00001668
		public static void OnTerrainPainted(PaintContext.ITerrainInfo tile, PaintContext.ToolAction action)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00003468 File Offset: 0x00001668
		public static void ApplyDelayedActions()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x020000DD RID: 221
		public interface ITerrainInfo
		{
		}

		// Token: 0x020000DE RID: 222
		public class TerrainTile
		{
		}

		// Token: 0x020000DF RID: 223
		public class SplatmapUserData
		{
		}

		// Token: 0x020000E0 RID: 224
		public enum ToolAction
		{
			// Token: 0x0400013D RID: 317
			None,
			// Token: 0x0400013E RID: 318
			PaintHeightmap,
			// Token: 0x0400013F RID: 319
			PaintTexture,
			// Token: 0x04000140 RID: 320
			PaintHoles = 4,
			// Token: 0x04000141 RID: 321
			AddTerrainLayer = 8
		}

		// Token: 0x020000E1 RID: 225
		public sealed class <>c__DisplayClass53_0
		{
		}

		// Token: 0x020000E2 RID: 226
		public sealed class <>c__DisplayClass60_0
		{
		}

		// Token: 0x020000E3 RID: 227
		[Serializable]
		public sealed class <>c
		{
		}

		// Token: 0x020000E4 RID: 228
		public sealed class <>c__DisplayClass61_0
		{
		}

		// Token: 0x020000E5 RID: 229
		public sealed class <>c__DisplayClass63_0
		{
		}

		// Token: 0x020000E6 RID: 230
		public sealed class <>c__DisplayClass66_0
		{
		}

		// Token: 0x020000E7 RID: 231
		public sealed class <>c__DisplayClass67_0
		{
		}
	}
}
