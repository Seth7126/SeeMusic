using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000058 RID: 88
	[StructLayout(2)]
	public struct TileData
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00004C30 File Offset: 0x00002E30
		// (set) Token: 0x0600016F RID: 367 RVA: 0x000048A8 File Offset: 0x00002AA8
		public unsafe Sprite sprite
		{
			get
			{
				return Object.ForceLoadFromInstanceID(this.m_Sprite).TryCast<Sprite>();
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181847, XrefRangeEnd = 1181852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileData.NativeMethodInfoPtr_set_sprite_Public_set_Void_Sprite_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00004C54 File Offset: 0x00002E54
		// (set) Token: 0x06000170 RID: 368 RVA: 0x000048F4 File Offset: 0x00002AF4
		public unsafe Color color
		{
			get
			{
				return this.m_Color;
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileData.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00004C6C File Offset: 0x00002E6C
		// (set) Token: 0x06000171 RID: 369 RVA: 0x0000493C File Offset: 0x00002B3C
		public unsafe Matrix4x4 transform
		{
			get
			{
				return this.m_Transform;
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileData.NativeMethodInfoPtr_set_transform_Public_set_Void_Matrix4x4_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00004C84 File Offset: 0x00002E84
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00004984 File Offset: 0x00002B84
		public unsafe GameObject gameObject
		{
			get
			{
				return Object.ForceLoadFromInstanceID(this.m_GameObject).TryCast<GameObject>();
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181852, XrefRangeEnd = 1181857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileData.NativeMethodInfoPtr_set_gameObject_Public_set_Void_GameObject_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00004CA8 File Offset: 0x00002EA8
		// (set) Token: 0x06000173 RID: 371 RVA: 0x000049D0 File Offset: 0x00002BD0
		public unsafe TileFlags flags
		{
			get
			{
				return this.m_Flags;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 167219, RefRangeEnd = 167223, XrefRangeStart = 167219, XrefRangeEnd = 167223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileData.NativeMethodInfoPtr_set_flags_Public_set_Void_TileFlags_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00004CC0 File Offset: 0x00002EC0
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00004A18 File Offset: 0x00002C18
		public unsafe Tile.ColliderType colliderType
		{
			get
			{
				return this.m_ColliderType;
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 536480, RefRangeEnd = 536489, XrefRangeStart = 536480, XrefRangeEnd = 536489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileData.NativeMethodInfoPtr_set_colliderType_Public_set_Void_ColliderType_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00004A60 File Offset: 0x00002C60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181857, XrefRangeEnd = 1181862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TileData CreateDefault()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TileData.NativeMethodInfoPtr_CreateDefault_Private_Static_TileData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00004AA4 File Offset: 0x00002CA4
		// Note: this type is marked as 'beforefieldinit'.
		static TileData()
		{
			Il2CppClassPointerStore<TileData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TilemapModule.dll", "UnityEngine.Tilemaps", "TileData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TileData>.NativeClassPtr);
			TileData.NativeFieldInfoPtr_m_Sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "m_Sprite");
			TileData.NativeFieldInfoPtr_m_Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "m_Color");
			TileData.NativeFieldInfoPtr_m_Transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "m_Transform");
			TileData.NativeFieldInfoPtr_m_GameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "m_GameObject");
			TileData.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "m_Flags");
			TileData.NativeFieldInfoPtr_m_ColliderType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "m_ColliderType");
			TileData.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "Default");
			TileData.NativeMethodInfoPtr_set_sprite_Public_set_Void_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileData>.NativeClassPtr, 100663331);
			TileData.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileData>.NativeClassPtr, 100663332);
			TileData.NativeMethodInfoPtr_set_transform_Public_set_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileData>.NativeClassPtr, 100663333);
			TileData.NativeMethodInfoPtr_set_gameObject_Public_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileData>.NativeClassPtr, 100663334);
			TileData.NativeMethodInfoPtr_set_flags_Public_set_Void_TileFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileData>.NativeClassPtr, 100663335);
			TileData.NativeMethodInfoPtr_set_colliderType_Public_set_Void_ColliderType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileData>.NativeClassPtr, 100663336);
			TileData.NativeMethodInfoPtr_CreateDefault_Private_Static_TileData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TileData>.NativeClassPtr, 100663337);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00004BEC File Offset: 0x00002DEC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TileData>.NativeClassPtr, ref this));
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00004C00 File Offset: 0x00002E00
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00004C1E File Offset: 0x00002E1E
		public unsafe static TileData Default
		{
			get
			{
				TileData tileData;
				IL2CPP.il2cpp_field_static_get_value(TileData.NativeFieldInfoPtr_Default, (void*)(&tileData));
				return tileData;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TileData.NativeFieldInfoPtr_Default, (void*)(&value));
			}
		}

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeFieldInfoPtr_m_Sprite;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeFieldInfoPtr_m_Color;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeFieldInfoPtr_m_Transform;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeFieldInfoPtr_m_GameObject;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeFieldInfoPtr_m_ColliderType;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_set_sprite_Public_set_Void_Sprite_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_set_color_Public_set_Void_Color_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_set_transform_Public_set_Void_Matrix4x4_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_set_gameObject_Public_set_Void_GameObject_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_set_flags_Public_set_Void_TileFlags_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_set_colliderType_Public_set_Void_ColliderType_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefault_Private_Static_TileData_0;

		// Token: 0x040000A5 RID: 165
		[FieldOffset(0)]
		public int m_Sprite;

		// Token: 0x040000A6 RID: 166
		[FieldOffset(4)]
		public Color m_Color;

		// Token: 0x040000A7 RID: 167
		[FieldOffset(20)]
		public Matrix4x4 m_Transform;

		// Token: 0x040000A8 RID: 168
		[FieldOffset(84)]
		public int m_GameObject;

		// Token: 0x040000A9 RID: 169
		[FieldOffset(88)]
		public TileFlags m_Flags;

		// Token: 0x040000AA RID: 170
		[FieldOffset(92)]
		public Tile.ColliderType m_ColliderType;
	}
}
