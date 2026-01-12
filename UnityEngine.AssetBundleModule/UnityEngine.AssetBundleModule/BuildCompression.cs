using System;

namespace UnityEngine
{
	// Token: 0x02000024 RID: 36
	[Serializable]
	public struct BuildCompression
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00003184 File Offset: 0x00001384
		// (set) Token: 0x0600008E RID: 142 RVA: 0x0000319C File Offset: 0x0000139C
		public CompressionType compression
		{
			get
			{
				return this._compression;
			}
			set
			{
				this._compression = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000031A8 File Offset: 0x000013A8
		// (set) Token: 0x06000090 RID: 144 RVA: 0x000031C0 File Offset: 0x000013C0
		public CompressionLevel level
		{
			get
			{
				return this._level;
			}
			set
			{
				this._level = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000031CC File Offset: 0x000013CC
		// (set) Token: 0x06000092 RID: 146 RVA: 0x000031E4 File Offset: 0x000013E4
		public uint blockSize
		{
			get
			{
				return this._blockSize;
			}
			set
			{
				this._blockSize = value;
			}
		}

		// Token: 0x0400003D RID: 61
		public CompressionType _compression;

		// Token: 0x0400003E RID: 62
		public CompressionLevel _level;

		// Token: 0x0400003F RID: 63
		public uint _blockSize;
	}
}
