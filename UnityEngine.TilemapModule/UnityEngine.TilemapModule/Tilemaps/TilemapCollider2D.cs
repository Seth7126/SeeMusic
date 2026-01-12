using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000061 RID: 97
	public sealed class TilemapCollider2D : Collider2D
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000546E File Offset: 0x0000366E
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x000054E7 File Offset: 0x000036E7
		public uint maximumTileChangeCount
		{
			get
			{
				return TilemapCollider2D.get_maximumTileChangeCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TilemapCollider2D.set_maximumTileChangeCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x000054FD File Offset: 0x000036FD
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000550F File Offset: 0x0000370F
		public float extrusionFactor
		{
			get
			{
				return TilemapCollider2D.get_extrusionFactorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TilemapCollider2D.set_extrusionFactorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00005525 File Offset: 0x00003725
		public bool hasTilemapChanges
		{
			get
			{
				return TilemapCollider2D.get_hasTilemapChangesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00005537 File Offset: 0x00003737
		public void ProcessTilemapChanges()
		{
			TilemapCollider2D.ProcessTilemapChangesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x040000CC RID: 204
		private static readonly TilemapCollider2D.get_maximumTileChangeCountDelegate get_maximumTileChangeCountDelegateField = IL2CPP.ResolveICall<TilemapCollider2D.get_maximumTileChangeCountDelegate>("UnityEngine.Tilemaps.TilemapCollider2D::get_maximumTileChangeCount");

		// Token: 0x040000CD RID: 205
		private static readonly TilemapCollider2D.set_maximumTileChangeCountDelegate set_maximumTileChangeCountDelegateField = IL2CPP.ResolveICall<TilemapCollider2D.set_maximumTileChangeCountDelegate>("UnityEngine.Tilemaps.TilemapCollider2D::set_maximumTileChangeCount");

		// Token: 0x040000CE RID: 206
		private static readonly TilemapCollider2D.get_extrusionFactorDelegate get_extrusionFactorDelegateField = IL2CPP.ResolveICall<TilemapCollider2D.get_extrusionFactorDelegate>("UnityEngine.Tilemaps.TilemapCollider2D::get_extrusionFactor");

		// Token: 0x040000CF RID: 207
		private static readonly TilemapCollider2D.set_extrusionFactorDelegate set_extrusionFactorDelegateField = IL2CPP.ResolveICall<TilemapCollider2D.set_extrusionFactorDelegate>("UnityEngine.Tilemaps.TilemapCollider2D::set_extrusionFactor");

		// Token: 0x040000D0 RID: 208
		private static readonly TilemapCollider2D.get_hasTilemapChangesDelegate get_hasTilemapChangesDelegateField = IL2CPP.ResolveICall<TilemapCollider2D.get_hasTilemapChangesDelegate>("UnityEngine.Tilemaps.TilemapCollider2D::get_hasTilemapChanges");

		// Token: 0x040000D1 RID: 209
		private static readonly TilemapCollider2D.ProcessTilemapChangesDelegate ProcessTilemapChangesDelegateField = IL2CPP.ResolveICall<TilemapCollider2D.ProcessTilemapChangesDelegate>("UnityEngine.Tilemaps.TilemapCollider2D::ProcessTilemapChanges");

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x060001CB RID: 459
		private delegate uint get_maximumTileChangeCountDelegate(IntPtr @this);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x060001CD RID: 461
		private delegate void set_maximumTileChangeCountDelegate(IntPtr @this, uint value);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x060001CF RID: 463
		private delegate float get_extrusionFactorDelegate(IntPtr @this);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x060001D1 RID: 465
		private delegate void set_extrusionFactorDelegate(IntPtr @this, float value);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x060001D3 RID: 467
		private delegate bool get_hasTilemapChangesDelegate(IntPtr @this);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x060001D5 RID: 469
		private delegate void ProcessTilemapChangesDelegate(IntPtr @this);
	}
}
