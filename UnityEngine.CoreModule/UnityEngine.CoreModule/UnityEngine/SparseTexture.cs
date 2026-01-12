using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine
{
	// Token: 0x02000B0F RID: 2831
	public sealed class SparseTexture : Texture
	{
		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x0600386D RID: 14445 RVA: 0x000B0F94 File Offset: 0x000AF194
		public int tileWidth
		{
			get
			{
				return SparseTexture.get_tileWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x0600386F RID: 14447 RVA: 0x000B100F File Offset: 0x000AF20F
		public int tileHeight
		{
			get
			{
				return SparseTexture.get_tileHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06003870 RID: 14448 RVA: 0x000B1021 File Offset: 0x000AF221
		public bool isCreated
		{
			get
			{
				return SparseTexture.get_isCreatedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x000B1033 File Offset: 0x000AF233
		public static void Internal_Create(SparseTexture mono, int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, TextureColorSpace colorSpace, int mipCount)
		{
			SparseTexture.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mono), width, height, format, colorSpace, mipCount);
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000B105C File Offset: 0x000AF25C
		public void UpdateTile(int tileX, int tileY, int miplevel, Il2CppStructArray<Color32> data)
		{
			SparseTexture.UpdateTileDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), tileX, tileY, miplevel, IL2CPP.Il2CppObjectBaseToPtr(data));
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000B1083 File Offset: 0x000AF283
		public void UpdateTileRaw(int tileX, int tileY, int miplevel, Il2CppStructArray<byte> data)
		{
			SparseTexture.UpdateTileRawDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), tileX, tileY, miplevel, IL2CPP.Il2CppObjectBaseToPtr(data));
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000B10AA File Offset: 0x000AF2AA
		public void UnloadTile(int tileX, int tileY, int miplevel)
		{
			this.UpdateTileRaw(tileX, tileY, miplevel, null);
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x000B10B8 File Offset: 0x000AF2B8
		public bool ValidateFormat(TextureFormat format, int width, int height)
		{
			bool flag = base.ValidateFormat(format);
			bool flag2 = flag;
			if (flag2)
			{
				bool flag3 = TextureFormat.PVRTC_RGB2 <= format && format <= TextureFormat.PVRTC_RGBA4;
				bool flag4 = flag3 && (width != height || !Mathf.IsPowerOfTwo(width));
				if (flag4)
				{
					throw new UnityException(string.Format("'{0}' demands texture to be square and have power-of-two dimensions", format.ToString()));
				}
			}
			return flag;
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x000B1124 File Offset: 0x000AF324
		public bool ValidateFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, int width, int height)
		{
			bool flag = base.ValidateFormat(format, UnityEngine.Experimental.Rendering.FormatUsage.Sparse);
			bool flag2 = flag;
			if (flag2)
			{
				bool flag3 = UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsPVRTCFormat(format);
				bool flag4 = flag3 && (width != height || !Mathf.IsPowerOfTwo(width));
				if (flag4)
				{
					throw new UnityException(string.Format("'{0}' demands texture to be square and have power-of-two dimensions", format.ToString()));
				}
			}
			return flag;
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x000B1188 File Offset: 0x000AF388
		public bool ValidateSize(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format)
		{
			bool flag = (ulong)UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetBlockSize(format) * (ulong)((long)width / (long)((ulong)UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetBlockWidth(format))) * (ulong)((long)height / (long)((ulong)UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetBlockHeight(format))) < 65536UL;
			bool flag2;
			if (flag)
			{
				Debug.LogError("SparseTexture creation failed. The minimum size in bytes of a SparseTexture is 64KB.", this);
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x000B11D8 File Offset: 0x000AF3D8
		public static void ValidateIsNotCrunched(TextureFormat textureFormat)
		{
			bool flag = UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsCrunchFormat(textureFormat);
			if (flag)
			{
				throw new ArgumentException("Crunched SparseTexture is not supported.");
			}
		}

		// Token: 0x040024D1 RID: 9425
		private static readonly SparseTexture.get_tileWidthDelegate get_tileWidthDelegateField = IL2CPP.ResolveICall<SparseTexture.get_tileWidthDelegate>("UnityEngine.SparseTexture::get_tileWidth");

		// Token: 0x040024D2 RID: 9426
		private static readonly SparseTexture.get_tileHeightDelegate get_tileHeightDelegateField = IL2CPP.ResolveICall<SparseTexture.get_tileHeightDelegate>("UnityEngine.SparseTexture::get_tileHeight");

		// Token: 0x040024D3 RID: 9427
		private static readonly SparseTexture.get_isCreatedDelegate get_isCreatedDelegateField = IL2CPP.ResolveICall<SparseTexture.get_isCreatedDelegate>("UnityEngine.SparseTexture::get_isCreated");

		// Token: 0x040024D4 RID: 9428
		private static readonly SparseTexture.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<SparseTexture.Internal_CreateDelegate>("UnityEngine.SparseTexture::Internal_Create");

		// Token: 0x040024D5 RID: 9429
		private static readonly SparseTexture.UpdateTileDelegate UpdateTileDelegateField = IL2CPP.ResolveICall<SparseTexture.UpdateTileDelegate>("UnityEngine.SparseTexture::UpdateTile");

		// Token: 0x040024D6 RID: 9430
		private static readonly SparseTexture.UpdateTileRawDelegate UpdateTileRawDelegateField = IL2CPP.ResolveICall<SparseTexture.UpdateTileRawDelegate>("UnityEngine.SparseTexture::UpdateTileRaw");

		// Token: 0x02000B10 RID: 2832
		// (Invoke) Token: 0x0600387A RID: 14458
		private delegate int get_tileWidthDelegate(IntPtr @this);

		// Token: 0x02000B11 RID: 2833
		// (Invoke) Token: 0x0600387C RID: 14460
		private delegate int get_tileHeightDelegate(IntPtr @this);

		// Token: 0x02000B12 RID: 2834
		// (Invoke) Token: 0x0600387E RID: 14462
		private delegate bool get_isCreatedDelegate(IntPtr @this);

		// Token: 0x02000B13 RID: 2835
		// (Invoke) Token: 0x06003880 RID: 14464
		private delegate void Internal_CreateDelegate(IntPtr mono, int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, TextureColorSpace colorSpace, int mipCount);

		// Token: 0x02000B14 RID: 2836
		// (Invoke) Token: 0x06003882 RID: 14466
		private delegate void UpdateTileDelegate(IntPtr @this, int tileX, int tileY, int miplevel, IntPtr data);

		// Token: 0x02000B15 RID: 2837
		// (Invoke) Token: 0x06003884 RID: 14468
		private delegate void UpdateTileRawDelegate(IntPtr @this, int tileX, int tileY, int miplevel, IntPtr data);
	}
}
