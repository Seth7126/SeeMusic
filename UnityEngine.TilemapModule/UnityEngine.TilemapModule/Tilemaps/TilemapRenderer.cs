using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.U2D;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000044 RID: 68
	public sealed class TilemapRenderer : Renderer
	{
		// Token: 0x06000136 RID: 310 RVA: 0x000044D4 File Offset: 0x000026D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181829, XrefRangeEnd = 1181837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSpriteAtlasRegistered()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TilemapRenderer.NativeMethodInfoPtr_RegisterSpriteAtlasRegistered_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00004518 File Offset: 0x00002718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181837, XrefRangeEnd = 1181845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterSpriteAtlasRegistered()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TilemapRenderer.NativeMethodInfoPtr_UnregisterSpriteAtlasRegistered_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000455C File Offset: 0x0000275C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181845, XrefRangeEnd = 1181847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSpriteAtlasRegistered(SpriteAtlas atlas)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(atlas);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TilemapRenderer.NativeMethodInfoPtr_OnSpriteAtlasRegistered_Internal_Void_SpriteAtlas_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000045B8 File Offset: 0x000027B8
		// Note: this type is marked as 'beforefieldinit'.
		static TilemapRenderer()
		{
			Il2CppClassPointerStore<TilemapRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TilemapModule.dll", "UnityEngine.Tilemaps", "TilemapRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TilemapRenderer>.NativeClassPtr);
			TilemapRenderer.NativeMethodInfoPtr_RegisterSpriteAtlasRegistered_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TilemapRenderer>.NativeClassPtr, 100663328);
			TilemapRenderer.NativeMethodInfoPtr_UnregisterSpriteAtlasRegistered_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TilemapRenderer>.NativeClassPtr, 100663329);
			TilemapRenderer.NativeMethodInfoPtr_OnSpriteAtlasRegistered_Internal_Void_SpriteAtlas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TilemapRenderer>.NativeClassPtr, 100663330);
			TilemapRenderer.get_maxChunkCountDelegateField = IL2CPP.ResolveICall<TilemapRenderer.get_maxChunkCountDelegate>("UnityEngine.Tilemaps.TilemapRenderer::get_maxChunkCount");
			TilemapRenderer.set_maxChunkCountDelegateField = IL2CPP.ResolveICall<TilemapRenderer.set_maxChunkCountDelegate>("UnityEngine.Tilemaps.TilemapRenderer::set_maxChunkCount");
			TilemapRenderer.get_maxFrameAgeDelegateField = IL2CPP.ResolveICall<TilemapRenderer.get_maxFrameAgeDelegate>("UnityEngine.Tilemaps.TilemapRenderer::get_maxFrameAge");
			TilemapRenderer.set_maxFrameAgeDelegateField = IL2CPP.ResolveICall<TilemapRenderer.set_maxFrameAgeDelegate>("UnityEngine.Tilemaps.TilemapRenderer::set_maxFrameAge");
			TilemapRenderer.get_sortOrderDelegateField = IL2CPP.ResolveICall<TilemapRenderer.get_sortOrderDelegate>("UnityEngine.Tilemaps.TilemapRenderer::get_sortOrder");
			TilemapRenderer.set_sortOrderDelegateField = IL2CPP.ResolveICall<TilemapRenderer.set_sortOrderDelegate>("UnityEngine.Tilemaps.TilemapRenderer::set_sortOrder");
			TilemapRenderer.get_modeDelegateField = IL2CPP.ResolveICall<TilemapRenderer.get_modeDelegate>("UnityEngine.Tilemaps.TilemapRenderer::get_mode");
			TilemapRenderer.set_modeDelegateField = IL2CPP.ResolveICall<TilemapRenderer.set_modeDelegate>("UnityEngine.Tilemaps.TilemapRenderer::set_mode");
			TilemapRenderer.get_detectChunkCullingBoundsDelegateField = IL2CPP.ResolveICall<TilemapRenderer.get_detectChunkCullingBoundsDelegate>("UnityEngine.Tilemaps.TilemapRenderer::get_detectChunkCullingBounds");
			TilemapRenderer.set_detectChunkCullingBoundsDelegateField = IL2CPP.ResolveICall<TilemapRenderer.set_detectChunkCullingBoundsDelegate>("UnityEngine.Tilemaps.TilemapRenderer::set_detectChunkCullingBounds");
			TilemapRenderer.get_maskInteractionDelegateField = IL2CPP.ResolveICall<TilemapRenderer.get_maskInteractionDelegate>("UnityEngine.Tilemaps.TilemapRenderer::get_maskInteraction");
			TilemapRenderer.set_maskInteractionDelegateField = IL2CPP.ResolveICall<TilemapRenderer.set_maskInteractionDelegate>("UnityEngine.Tilemaps.TilemapRenderer::set_maskInteraction");
			TilemapRenderer.get_chunkSize_InjectedDelegateField = IL2CPP.ResolveICall<TilemapRenderer.get_chunkSize_InjectedDelegate>("UnityEngine.Tilemaps.TilemapRenderer::get_chunkSize_Injected");
			TilemapRenderer.set_chunkSize_InjectedDelegateField = IL2CPP.ResolveICall<TilemapRenderer.set_chunkSize_InjectedDelegate>("UnityEngine.Tilemaps.TilemapRenderer::set_chunkSize_Injected");
			TilemapRenderer.get_chunkCullingBounds_InjectedDelegateField = IL2CPP.ResolveICall<TilemapRenderer.get_chunkCullingBounds_InjectedDelegate>("UnityEngine.Tilemaps.TilemapRenderer::get_chunkCullingBounds_Injected");
			TilemapRenderer.set_chunkCullingBounds_InjectedDelegateField = IL2CPP.ResolveICall<TilemapRenderer.set_chunkCullingBounds_InjectedDelegate>("UnityEngine.Tilemaps.TilemapRenderer::set_chunkCullingBounds_Injected");
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00004714 File Offset: 0x00002914
		public TilemapRenderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00004720 File Offset: 0x00002920
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00004736 File Offset: 0x00002936
		public Vector3Int chunkSize
		{
			get
			{
				Vector3Int vector3Int;
				this.get_chunkSize_Injected(out vector3Int);
				return vector3Int;
			}
			set
			{
				this.set_chunkSize_Injected(ref value);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00004740 File Offset: 0x00002940
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00004756 File Offset: 0x00002956
		public Vector3 chunkCullingBounds
		{
			get
			{
				Vector3 vector;
				this.get_chunkCullingBounds_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_chunkCullingBounds_Injected(ref value);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00004760 File Offset: 0x00002960
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00004772 File Offset: 0x00002972
		public int maxChunkCount
		{
			get
			{
				return TilemapRenderer.get_maxChunkCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TilemapRenderer.set_maxChunkCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00004788 File Offset: 0x00002988
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000479A File Offset: 0x0000299A
		public int maxFrameAge
		{
			get
			{
				return TilemapRenderer.get_maxFrameAgeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TilemapRenderer.set_maxFrameAgeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000143 RID: 323 RVA: 0x000047B0 File Offset: 0x000029B0
		// (set) Token: 0x06000144 RID: 324 RVA: 0x000047C2 File Offset: 0x000029C2
		public TilemapRenderer.SortOrder sortOrder
		{
			get
			{
				return TilemapRenderer.get_sortOrderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TilemapRenderer.set_sortOrderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000145 RID: 325 RVA: 0x000047D8 File Offset: 0x000029D8
		// (set) Token: 0x06000146 RID: 326 RVA: 0x000047EA File Offset: 0x000029EA
		public TilemapRenderer.Mode mode
		{
			get
			{
				return TilemapRenderer.get_modeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TilemapRenderer.set_modeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00004800 File Offset: 0x00002A00
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00004812 File Offset: 0x00002A12
		public TilemapRenderer.DetectChunkCullingBounds detectChunkCullingBounds
		{
			get
			{
				return TilemapRenderer.get_detectChunkCullingBoundsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TilemapRenderer.set_detectChunkCullingBoundsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00004828 File Offset: 0x00002A28
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0000483A File Offset: 0x00002A3A
		public SpriteMaskInteraction maskInteraction
		{
			get
			{
				return TilemapRenderer.get_maskInteractionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TilemapRenderer.set_maskInteractionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00004850 File Offset: 0x00002A50
		public void get_chunkSize_Injected(out Vector3Int ret)
		{
			TilemapRenderer.get_chunkSize_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00004866 File Offset: 0x00002A66
		public void set_chunkSize_Injected(ref Vector3Int value)
		{
			TilemapRenderer.set_chunkSize_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000487C File Offset: 0x00002A7C
		public void get_chunkCullingBounds_Injected(out Vector3 ret)
		{
			TilemapRenderer.get_chunkCullingBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00004892 File Offset: 0x00002A92
		public void set_chunkCullingBounds_Injected(ref Vector3 value)
		{
			TilemapRenderer.set_chunkCullingBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSpriteAtlasRegistered_Internal_Void_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterSpriteAtlasRegistered_Internal_Void_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_OnSpriteAtlasRegistered_Internal_Void_SpriteAtlas_0;

		// Token: 0x0400007C RID: 124
		private static readonly TilemapRenderer.get_maxChunkCountDelegate get_maxChunkCountDelegateField;

		// Token: 0x0400007D RID: 125
		private static readonly TilemapRenderer.set_maxChunkCountDelegate set_maxChunkCountDelegateField;

		// Token: 0x0400007E RID: 126
		private static readonly TilemapRenderer.get_maxFrameAgeDelegate get_maxFrameAgeDelegateField;

		// Token: 0x0400007F RID: 127
		private static readonly TilemapRenderer.set_maxFrameAgeDelegate set_maxFrameAgeDelegateField;

		// Token: 0x04000080 RID: 128
		private static readonly TilemapRenderer.get_sortOrderDelegate get_sortOrderDelegateField;

		// Token: 0x04000081 RID: 129
		private static readonly TilemapRenderer.set_sortOrderDelegate set_sortOrderDelegateField;

		// Token: 0x04000082 RID: 130
		private static readonly TilemapRenderer.get_modeDelegate get_modeDelegateField;

		// Token: 0x04000083 RID: 131
		private static readonly TilemapRenderer.set_modeDelegate set_modeDelegateField;

		// Token: 0x04000084 RID: 132
		private static readonly TilemapRenderer.get_detectChunkCullingBoundsDelegate get_detectChunkCullingBoundsDelegateField;

		// Token: 0x04000085 RID: 133
		private static readonly TilemapRenderer.set_detectChunkCullingBoundsDelegate set_detectChunkCullingBoundsDelegateField;

		// Token: 0x04000086 RID: 134
		private static readonly TilemapRenderer.get_maskInteractionDelegate get_maskInteractionDelegateField;

		// Token: 0x04000087 RID: 135
		private static readonly TilemapRenderer.set_maskInteractionDelegate set_maskInteractionDelegateField;

		// Token: 0x04000088 RID: 136
		private static readonly TilemapRenderer.get_chunkSize_InjectedDelegate get_chunkSize_InjectedDelegateField;

		// Token: 0x04000089 RID: 137
		private static readonly TilemapRenderer.set_chunkSize_InjectedDelegate set_chunkSize_InjectedDelegateField;

		// Token: 0x0400008A RID: 138
		private static readonly TilemapRenderer.get_chunkCullingBounds_InjectedDelegate get_chunkCullingBounds_InjectedDelegateField;

		// Token: 0x0400008B RID: 139
		private static readonly TilemapRenderer.set_chunkCullingBounds_InjectedDelegate set_chunkCullingBounds_InjectedDelegateField;

		// Token: 0x02000045 RID: 69
		public enum SortOrder
		{
			// Token: 0x0400008D RID: 141
			BottomLeft,
			// Token: 0x0400008E RID: 142
			BottomRight,
			// Token: 0x0400008F RID: 143
			TopLeft,
			// Token: 0x04000090 RID: 144
			TopRight
		}

		// Token: 0x02000046 RID: 70
		public enum Mode
		{
			// Token: 0x04000092 RID: 146
			Chunk,
			// Token: 0x04000093 RID: 147
			Individual
		}

		// Token: 0x02000047 RID: 71
		public enum DetectChunkCullingBounds
		{
			// Token: 0x04000095 RID: 149
			Auto,
			// Token: 0x04000096 RID: 150
			Manual
		}

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x06000150 RID: 336
		private delegate int get_maxChunkCountDelegate(IntPtr @this);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x06000152 RID: 338
		private delegate void set_maxChunkCountDelegate(IntPtr @this, int value);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x06000154 RID: 340
		private delegate int get_maxFrameAgeDelegate(IntPtr @this);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x06000156 RID: 342
		private delegate void set_maxFrameAgeDelegate(IntPtr @this, int value);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000158 RID: 344
		private delegate TilemapRenderer.SortOrder get_sortOrderDelegate(IntPtr @this);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x0600015A RID: 346
		private delegate void set_sortOrderDelegate(IntPtr @this, TilemapRenderer.SortOrder value);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x0600015C RID: 348
		private delegate TilemapRenderer.Mode get_modeDelegate(IntPtr @this);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x0600015E RID: 350
		private delegate void set_modeDelegate(IntPtr @this, TilemapRenderer.Mode value);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x06000160 RID: 352
		private delegate TilemapRenderer.DetectChunkCullingBounds get_detectChunkCullingBoundsDelegate(IntPtr @this);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x06000162 RID: 354
		private delegate void set_detectChunkCullingBoundsDelegate(IntPtr @this, TilemapRenderer.DetectChunkCullingBounds value);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x06000164 RID: 356
		private delegate SpriteMaskInteraction get_maskInteractionDelegate(IntPtr @this);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x06000166 RID: 358
		private delegate void set_maskInteractionDelegate(IntPtr @this, SpriteMaskInteraction value);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x06000168 RID: 360
		private delegate void get_chunkSize_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x0600016A RID: 362
		private delegate void set_chunkSize_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x0600016C RID: 364
		private delegate void get_chunkCullingBounds_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x0600016E RID: 366
		private delegate void set_chunkCullingBounds_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
