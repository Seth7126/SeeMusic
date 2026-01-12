using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Tilemaps
{
	// Token: 0x0200005A RID: 90
	public sealed class TileChangeData : ValueType
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00004F10 File Offset: 0x00003110
		// Note: this type is marked as 'beforefieldinit'.
		static TileChangeData()
		{
			Il2CppClassPointerStore<TileChangeData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TilemapModule.dll", "UnityEngine.Tilemaps", "TileChangeData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TileChangeData>.NativeClassPtr);
			TileChangeData.NativeFieldInfoPtr_m_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileChangeData>.NativeClassPtr, "m_Position");
			TileChangeData.NativeFieldInfoPtr_m_TileAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileChangeData>.NativeClassPtr, "m_TileAsset");
			TileChangeData.NativeFieldInfoPtr_m_Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileChangeData>.NativeClassPtr, "m_Color");
			TileChangeData.NativeFieldInfoPtr_m_Transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileChangeData>.NativeClassPtr, "m_Transform");
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00004F90 File Offset: 0x00003190
		public TileChangeData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00004F99 File Offset: 0x00003199
		public TileChangeData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TileChangeData>.NativeClassPtr))
		{
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00004FAC File Offset: 0x000031AC
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00004FD4 File Offset: 0x000031D4
		public unsafe Vector3Int m_Position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileChangeData.NativeFieldInfoPtr_m_Position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileChangeData.NativeFieldInfoPtr_m_Position)) = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00004FF8 File Offset: 0x000031F8
		// (set) Token: 0x06000195 RID: 405 RVA: 0x0000502C File Offset: 0x0000322C
		public unsafe Object m_TileAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileChangeData.NativeFieldInfoPtr_m_TileAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileChangeData.NativeFieldInfoPtr_m_TileAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00005054 File Offset: 0x00003254
		// (set) Token: 0x06000197 RID: 407 RVA: 0x0000507C File Offset: 0x0000327C
		public unsafe Color m_Color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileChangeData.NativeFieldInfoPtr_m_Color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileChangeData.NativeFieldInfoPtr_m_Color)) = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000198 RID: 408 RVA: 0x000050A0 File Offset: 0x000032A0
		// (set) Token: 0x06000199 RID: 409 RVA: 0x000050C8 File Offset: 0x000032C8
		public unsafe Matrix4x4 m_Transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileChangeData.NativeFieldInfoPtr_m_Transform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TileChangeData.NativeFieldInfoPtr_m_Transform)) = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600019A RID: 410 RVA: 0x000050EC File Offset: 0x000032EC
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00005104 File Offset: 0x00003304
		public Vector3Int position
		{
			get
			{
				return this.m_Position;
			}
			set
			{
				this.m_Position = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00005110 File Offset: 0x00003310
		// (set) Token: 0x0600019D RID: 413 RVA: 0x0000512D File Offset: 0x0000332D
		public TileBase tile
		{
			get
			{
				return this.m_TileAsset.Cast<TileBase>();
			}
			set
			{
				this.m_TileAsset = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00005138 File Offset: 0x00003338
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00005150 File Offset: 0x00003350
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000515C File Offset: 0x0000335C
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00005174 File Offset: 0x00003374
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

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeFieldInfoPtr_m_Position;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeFieldInfoPtr_m_TileAsset;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeFieldInfoPtr_m_Color;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeFieldInfoPtr_m_Transform;
	}
}
