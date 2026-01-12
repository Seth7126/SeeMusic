using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000059 RID: 89
	[StructLayout(2)]
	public struct TileDataNative
	{
		// Token: 0x06000180 RID: 384 RVA: 0x00004CD8 File Offset: 0x00002ED8
		// Note: this type is marked as 'beforefieldinit'.
		static TileDataNative()
		{
			Il2CppClassPointerStore<TileDataNative>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TilemapModule.dll", "UnityEngine.Tilemaps", "TileDataNative");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TileDataNative>.NativeClassPtr);
			TileDataNative.NativeFieldInfoPtr_m_Sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileDataNative>.NativeClassPtr, "m_Sprite");
			TileDataNative.NativeFieldInfoPtr_m_Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileDataNative>.NativeClassPtr, "m_Color");
			TileDataNative.NativeFieldInfoPtr_m_Transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileDataNative>.NativeClassPtr, "m_Transform");
			TileDataNative.NativeFieldInfoPtr_m_GameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileDataNative>.NativeClassPtr, "m_GameObject");
			TileDataNative.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileDataNative>.NativeClassPtr, "m_Flags");
			TileDataNative.NativeFieldInfoPtr_m_ColliderType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileDataNative>.NativeClassPtr, "m_ColliderType");
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00004D80 File Offset: 0x00002F80
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TileDataNative>.NativeClassPtr, ref this));
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00004D94 File Offset: 0x00002F94
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00004DAC File Offset: 0x00002FAC
		public int sprite
		{
			get
			{
				return this.m_Sprite;
			}
			set
			{
				this.m_Sprite = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00004DB8 File Offset: 0x00002FB8
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00004DD0 File Offset: 0x00002FD0
		public Color color
		{
			get
			{
				return this.m_Color;
			}
			set
			{
				this.m_Color = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00004DDC File Offset: 0x00002FDC
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00004DF4 File Offset: 0x00002FF4
		public Matrix4x4 transform
		{
			get
			{
				return this.m_Transform;
			}
			set
			{
				this.m_Transform = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00004E00 File Offset: 0x00003000
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00004E18 File Offset: 0x00003018
		public int gameObject
		{
			get
			{
				return this.m_GameObject;
			}
			set
			{
				this.m_GameObject = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00004E24 File Offset: 0x00003024
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00004E3C File Offset: 0x0000303C
		public TileFlags flags
		{
			get
			{
				return this.m_Flags;
			}
			set
			{
				this.m_Flags = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00004E48 File Offset: 0x00003048
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00004E60 File Offset: 0x00003060
		public Tile.ColliderType colliderType
		{
			get
			{
				return this.m_ColliderType;
			}
			set
			{
				this.m_ColliderType = value;
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00004E6C File Offset: 0x0000306C
		public static implicit operator TileDataNative(TileData td)
		{
			return new TileDataNative
			{
				sprite = ((td.sprite != null) ? td.sprite.GetInstanceID() : 0),
				color = td.color,
				transform = td.transform,
				gameObject = ((td.gameObject != null) ? td.gameObject.GetInstanceID() : 0),
				flags = td.flags,
				colliderType = td.colliderType
			};
		}

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeFieldInfoPtr_m_Sprite;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeFieldInfoPtr_m_Color;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeFieldInfoPtr_m_Transform;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeFieldInfoPtr_m_GameObject;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr_m_ColliderType;

		// Token: 0x040000B1 RID: 177
		[FieldOffset(0)]
		public int m_Sprite;

		// Token: 0x040000B2 RID: 178
		[FieldOffset(4)]
		public Color m_Color;

		// Token: 0x040000B3 RID: 179
		[FieldOffset(20)]
		public Matrix4x4 m_Transform;

		// Token: 0x040000B4 RID: 180
		[FieldOffset(84)]
		public int m_GameObject;

		// Token: 0x040000B5 RID: 181
		[FieldOffset(88)]
		public TileFlags m_Flags;

		// Token: 0x040000B6 RID: 182
		[FieldOffset(92)]
		public Tile.ColliderType m_ColliderType;
	}
}
