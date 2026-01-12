using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000006 RID: 6
	public sealed class Tilemap : GridLayout
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00003450 File Offset: 0x00001650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181823, XrefRangeEnd = 1181825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshTile(Vector3Int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tilemap.NativeMethodInfoPtr_RefreshTile_Public_Void_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000034A4 File Offset: 0x000016A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181825, XrefRangeEnd = 1181827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshTilesNative(void* positions, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(positions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tilemap.NativeMethodInfoPtr_RefreshTilesNative_Internal_Void_ptr_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003510 File Offset: 0x00001710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181827, XrefRangeEnd = 1181829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshTile_Injected(ref Vector3Int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tilemap.NativeMethodInfoPtr_RefreshTile_Injected_Private_Void_byref_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003568 File Offset: 0x00001768
		// Note: this type is marked as 'beforefieldinit'.
		static Tilemap()
		{
			Il2CppClassPointerStore<Tilemap>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TilemapModule.dll", "UnityEngine.Tilemaps", "Tilemap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tilemap>.NativeClassPtr);
			Tilemap.NativeMethodInfoPtr_RefreshTile_Public_Void_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tilemap>.NativeClassPtr, 100663325);
			Tilemap.NativeMethodInfoPtr_RefreshTilesNative_Internal_Void_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tilemap>.NativeClassPtr, 100663326);
			Tilemap.NativeMethodInfoPtr_RefreshTile_Injected_Private_Void_byref_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tilemap>.NativeClassPtr, 100663327);
			Tilemap.get_layoutGridDelegateField = IL2CPP.ResolveICall<Tilemap.get_layoutGridDelegate>("UnityEngine.Tilemaps.Tilemap::get_layoutGrid");
			Tilemap.get_animationFrameRateDelegateField = IL2CPP.ResolveICall<Tilemap.get_animationFrameRateDelegate>("UnityEngine.Tilemaps.Tilemap::get_animationFrameRate");
			Tilemap.set_animationFrameRateDelegateField = IL2CPP.ResolveICall<Tilemap.set_animationFrameRateDelegate>("UnityEngine.Tilemaps.Tilemap::set_animationFrameRate");
			Tilemap.get_orientationDelegateField = IL2CPP.ResolveICall<Tilemap.get_orientationDelegate>("UnityEngine.Tilemaps.Tilemap::get_orientation");
			Tilemap.set_orientationDelegateField = IL2CPP.ResolveICall<Tilemap.set_orientationDelegate>("UnityEngine.Tilemaps.Tilemap::set_orientation");
			Tilemap.SetTileAssetsDelegateField = IL2CPP.ResolveICall<Tilemap.SetTileAssetsDelegate>("UnityEngine.Tilemaps.Tilemap::SetTileAssets");
			Tilemap.SetTilesDelegateField = IL2CPP.ResolveICall<Tilemap.SetTilesDelegate>("UnityEngine.Tilemaps.Tilemap::SetTiles");
			Tilemap.RefreshAllTilesDelegateField = IL2CPP.ResolveICall<Tilemap.RefreshAllTilesDelegate>("UnityEngine.Tilemaps.Tilemap::RefreshAllTiles");
			Tilemap.SwapTileAssetDelegateField = IL2CPP.ResolveICall<Tilemap.SwapTileAssetDelegate>("UnityEngine.Tilemaps.Tilemap::SwapTileAsset");
			Tilemap.ContainsTileAssetDelegateField = IL2CPP.ResolveICall<Tilemap.ContainsTileAssetDelegate>("UnityEngine.Tilemaps.Tilemap::ContainsTileAsset");
			Tilemap.GetUsedTilesCountDelegateField = IL2CPP.ResolveICall<Tilemap.GetUsedTilesCountDelegate>("UnityEngine.Tilemaps.Tilemap::GetUsedTilesCount");
			Tilemap.GetUsedSpritesCountDelegateField = IL2CPP.ResolveICall<Tilemap.GetUsedSpritesCountDelegate>("UnityEngine.Tilemaps.Tilemap::GetUsedSpritesCount");
			Tilemap.Internal_GetUsedTilesNonAllocDelegateField = IL2CPP.ResolveICall<Tilemap.Internal_GetUsedTilesNonAllocDelegate>("UnityEngine.Tilemaps.Tilemap::Internal_GetUsedTilesNonAlloc");
			Tilemap.Internal_GetUsedSpritesNonAllocDelegateField = IL2CPP.ResolveICall<Tilemap.Internal_GetUsedSpritesNonAllocDelegate>("UnityEngine.Tilemaps.Tilemap::Internal_GetUsedSpritesNonAlloc");
			Tilemap.ClearAllTilesDelegateField = IL2CPP.ResolveICall<Tilemap.ClearAllTilesDelegate>("UnityEngine.Tilemaps.Tilemap::ClearAllTiles");
			Tilemap.ResizeBoundsDelegateField = IL2CPP.ResolveICall<Tilemap.ResizeBoundsDelegate>("UnityEngine.Tilemaps.Tilemap::ResizeBounds");
			Tilemap.CompressBoundsDelegateField = IL2CPP.ResolveICall<Tilemap.CompressBoundsDelegate>("UnityEngine.Tilemaps.Tilemap::CompressBounds");
			Tilemap.get_localBounds_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.get_localBounds_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::get_localBounds_Injected");
			Tilemap.get_localFrameBounds_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.get_localFrameBounds_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::get_localFrameBounds_Injected");
			Tilemap.get_color_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.get_color_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::get_color_Injected");
			Tilemap.set_color_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.set_color_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::set_color_Injected");
			Tilemap.get_origin_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.get_origin_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::get_origin_Injected");
			Tilemap.set_origin_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.set_origin_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::set_origin_Injected");
			Tilemap.get_size_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.get_size_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::get_size_Injected");
			Tilemap.set_size_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.set_size_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::set_size_Injected");
			Tilemap.get_tileAnchor_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.get_tileAnchor_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::get_tileAnchor_Injected");
			Tilemap.set_tileAnchor_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.set_tileAnchor_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::set_tileAnchor_Injected");
			Tilemap.get_orientationMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.get_orientationMatrix_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::get_orientationMatrix_Injected");
			Tilemap.set_orientationMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.set_orientationMatrix_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::set_orientationMatrix_Injected");
			Tilemap.GetTileAsset_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetTileAsset_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetTileAsset_Injected");
			Tilemap.GetTileAssetsBlock_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetTileAssetsBlock_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetTileAssetsBlock_Injected");
			Tilemap.GetTileAssetsBlockNonAlloc_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetTileAssetsBlockNonAlloc_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetTileAssetsBlockNonAlloc_Injected");
			Tilemap.GetTilesRangeCount_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetTilesRangeCount_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetTilesRangeCount_Injected");
			Tilemap.GetTileAssetsRangeNonAlloc_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetTileAssetsRangeNonAlloc_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetTileAssetsRangeNonAlloc_Injected");
			Tilemap.SetTileAsset_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.SetTileAsset_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::SetTileAsset_Injected");
			Tilemap.INTERNAL_CALL_SetTileAssetsBlock_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.INTERNAL_CALL_SetTileAssetsBlock_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::INTERNAL_CALL_SetTileAssetsBlock_Injected");
			Tilemap.SetTile_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.SetTile_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::SetTile_Injected");
			Tilemap.GetSprite_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetSprite_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetSprite_Injected");
			Tilemap.GetTransformMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetTransformMatrix_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetTransformMatrix_Injected");
			Tilemap.SetTransformMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.SetTransformMatrix_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::SetTransformMatrix_Injected");
			Tilemap.GetColor_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetColor_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetColor_Injected");
			Tilemap.SetColor_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.SetColor_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::SetColor_Injected");
			Tilemap.GetTileFlags_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetTileFlags_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetTileFlags_Injected");
			Tilemap.SetTileFlags_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.SetTileFlags_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::SetTileFlags_Injected");
			Tilemap.AddTileFlags_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.AddTileFlags_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::AddTileFlags_Injected");
			Tilemap.RemoveTileFlags_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.RemoveTileFlags_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::RemoveTileFlags_Injected");
			Tilemap.GetInstantiatedObject_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetInstantiatedObject_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetInstantiatedObject_Injected");
			Tilemap.GetObjectToInstantiate_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetObjectToInstantiate_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetObjectToInstantiate_Injected");
			Tilemap.SetColliderType_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.SetColliderType_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::SetColliderType_Injected");
			Tilemap.GetColliderType_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetColliderType_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetColliderType_Injected");
			Tilemap.GetAnimationFrameCount_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetAnimationFrameCount_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetAnimationFrameCount_Injected");
			Tilemap.GetAnimationFrame_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetAnimationFrame_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetAnimationFrame_Injected");
			Tilemap.SetAnimationFrame_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.SetAnimationFrame_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::SetAnimationFrame_Injected");
			Tilemap.GetAnimationTime_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.GetAnimationTime_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::GetAnimationTime_Injected");
			Tilemap.SetAnimationTime_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.SetAnimationTime_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::SetAnimationTime_Injected");
			Tilemap.FloodFillTileAsset_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.FloodFillTileAsset_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::FloodFillTileAsset_Injected");
			Tilemap.BoxFillTileAsset_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.BoxFillTileAsset_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::BoxFillTileAsset_Injected");
			Tilemap.InsertCells_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.InsertCells_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::InsertCells_Injected");
			Tilemap.DeleteCells_InjectedDelegateField = IL2CPP.ResolveICall<Tilemap.DeleteCells_InjectedDelegate>("UnityEngine.Tilemaps.Tilemap::DeleteCells_Injected");
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003949 File Offset: 0x00001B49
		public Tilemap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00003954 File Offset: 0x00001B54
		public Grid layoutGrid
		{
			get
			{
				IntPtr intPtr = Tilemap.get_layoutGridDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Grid>(intPtr2) : null;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000398C File Offset: 0x00001B8C
		public Vector3 GetCellCenterLocal(Vector3Int position)
		{
			return base.CellToLocalInterpolated(position) + base.CellToLocalInterpolated(this.tileAnchor);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000039BC File Offset: 0x00001BBC
		public Vector3 GetCellCenterWorld(Vector3Int position)
		{
			return base.LocalToWorld(base.CellToLocalInterpolated(position) + base.CellToLocalInterpolated(this.tileAnchor));
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000039F4 File Offset: 0x00001BF4
		public BoundsInt cellBounds
		{
			get
			{
				return new BoundsInt(this.origin, this.size);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003A18 File Offset: 0x00001C18
		public Bounds localBounds
		{
			get
			{
				Bounds bounds;
				this.get_localBounds_Injected(out bounds);
				return bounds;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003A30 File Offset: 0x00001C30
		public Bounds localFrameBounds
		{
			get
			{
				Bounds bounds;
				this.get_localFrameBounds_Injected(out bounds);
				return bounds;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003A46 File Offset: 0x00001C46
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00003A58 File Offset: 0x00001C58
		public float animationFrameRate
		{
			get
			{
				return Tilemap.get_animationFrameRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Tilemap.set_animationFrameRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003A70 File Offset: 0x00001C70
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003A86 File Offset: 0x00001C86
		public Color color
		{
			get
			{
				Color color;
				this.get_color_Injected(out color);
				return color;
			}
			set
			{
				this.set_color_Injected(ref value);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003A90 File Offset: 0x00001C90
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00003AA6 File Offset: 0x00001CA6
		public Vector3Int origin
		{
			get
			{
				Vector3Int vector3Int;
				this.get_origin_Injected(out vector3Int);
				return vector3Int;
			}
			set
			{
				this.set_origin_Injected(ref value);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003AB0 File Offset: 0x00001CB0
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00003AC6 File Offset: 0x00001CC6
		public Vector3Int size
		{
			get
			{
				Vector3Int vector3Int;
				this.get_size_Injected(out vector3Int);
				return vector3Int;
			}
			set
			{
				this.set_size_Injected(ref value);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003AD0 File Offset: 0x00001CD0
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003AE6 File Offset: 0x00001CE6
		public Vector3 tileAnchor
		{
			get
			{
				Vector3 vector;
				this.get_tileAnchor_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_tileAnchor_Injected(ref value);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00003AF0 File Offset: 0x00001CF0
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00003B02 File Offset: 0x00001D02
		public Tilemap.Orientation orientation
		{
			get
			{
				return Tilemap.get_orientationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Tilemap.set_orientationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003B18 File Offset: 0x00001D18
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00003B2E File Offset: 0x00001D2E
		public Matrix4x4 orientationMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_orientationMatrix_Injected(out matrix4x);
				return matrix4x;
			}
			set
			{
				this.set_orientationMatrix_Injected(ref value);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003B38 File Offset: 0x00001D38
		public Object GetTileAsset(Vector3Int position)
		{
			return this.GetTileAsset_Injected(ref position);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003B44 File Offset: 0x00001D44
		public TileBase GetTile(Vector3Int position)
		{
			return this.GetTileAsset(position).TryCast<TileBase>();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003B62 File Offset: 0x00001D62
		public Il2CppReferenceArray<Object> GetTileAssetsBlock(Vector3Int position, Vector3Int blockDimensions)
		{
			return this.GetTileAssetsBlock_Injected(ref position, ref blockDimensions);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003B70 File Offset: 0x00001D70
		public Il2CppReferenceArray<TileBase> GetTilesBlock(BoundsInt bounds)
		{
			Il2CppReferenceArray<Object> tileAssetsBlock = this.GetTileAssetsBlock(bounds.min, bounds.size);
			Il2CppReferenceArray<TileBase> il2CppReferenceArray = new Il2CppReferenceArray<TileBase>((long)tileAssetsBlock.Length);
			for (int i = 0; i < tileAssetsBlock.Length; i++)
			{
				il2CppReferenceArray[i] = tileAssetsBlock[i].Cast<TileBase>();
			}
			return il2CppReferenceArray;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003BC3 File Offset: 0x00001DC3
		public int GetTileAssetsBlockNonAlloc(Vector3Int startPosition, Vector3Int endPosition, Il2CppReferenceArray<Object> tiles)
		{
			return this.GetTileAssetsBlockNonAlloc_Injected(ref startPosition, ref endPosition, tiles);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003BD0 File Offset: 0x00001DD0
		public int GetTilesBlockNonAlloc(BoundsInt bounds, Il2CppReferenceArray<TileBase> tiles)
		{
			return this.GetTileAssetsBlockNonAlloc(bounds.min, bounds.size, tiles);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003BF9 File Offset: 0x00001DF9
		public int GetTilesRangeCount(Vector3Int startPosition, Vector3Int endPosition)
		{
			return this.GetTilesRangeCount_Injected(ref startPosition, ref endPosition);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003C05 File Offset: 0x00001E05
		public int GetTileAssetsRangeNonAlloc(Vector3Int startPosition, Vector3Int endPosition, Il2CppStructArray<Vector3Int> positions, Il2CppReferenceArray<Object> tiles)
		{
			return this.GetTileAssetsRangeNonAlloc_Injected(ref startPosition, ref endPosition, positions, tiles);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003C14 File Offset: 0x00001E14
		public int GetTilesRangeNonAlloc(Vector3Int startPosition, Vector3Int endPosition, Il2CppStructArray<Vector3Int> positions, Il2CppReferenceArray<TileBase> tiles)
		{
			return this.GetTileAssetsRangeNonAlloc(startPosition, endPosition, positions, tiles);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003C33 File Offset: 0x00001E33
		public void SetTileAsset(Vector3Int position, Object tile)
		{
			this.SetTileAsset_Injected(ref position, tile);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003C3E File Offset: 0x00001E3E
		public void SetTile(Vector3Int position, TileBase tile)
		{
			this.SetTileAsset(position, tile);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003C4A File Offset: 0x00001E4A
		public void SetTileAssets(Il2CppStructArray<Vector3Int> positionArray, Il2CppReferenceArray<Object> tileArray)
		{
			Tilemap.SetTileAssetsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(positionArray), IL2CPP.Il2CppObjectBaseToPtr(tileArray));
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003C70 File Offset: 0x00001E70
		public void SetTiles(Il2CppStructArray<Vector3Int> positionArray, Il2CppReferenceArray<TileBase> tileArray)
		{
			this.SetTileAssets(positionArray, tileArray);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003C89 File Offset: 0x00001E89
		public void INTERNAL_CALL_SetTileAssetsBlock(Vector3Int position, Vector3Int blockDimensions, Il2CppReferenceArray<Object> tileArray)
		{
			this.INTERNAL_CALL_SetTileAssetsBlock_Injected(ref position, ref blockDimensions, tileArray);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003C98 File Offset: 0x00001E98
		public void SetTilesBlock(BoundsInt position, Il2CppReferenceArray<TileBase> tileArray)
		{
			this.INTERNAL_CALL_SetTileAssetsBlock(position.min, position.size, tileArray);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003CBE File Offset: 0x00001EBE
		public void SetTile(TileChangeData tileChangeData, bool ignoreLockFlags)
		{
			this.SetTile_Injected(ref tileChangeData, ignoreLockFlags);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003CC9 File Offset: 0x00001EC9
		public void SetTiles(Il2CppReferenceArray<TileChangeData> tileChangeDataArray, bool ignoreLockFlags)
		{
			Tilemap.SetTilesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(tileChangeDataArray), ignoreLockFlags);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003CE8 File Offset: 0x00001EE8
		public bool HasTile(Vector3Int position)
		{
			return this.GetTileAsset(position) != null;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003D07 File Offset: 0x00001F07
		public void RefreshAllTiles()
		{
			Tilemap.RefreshAllTilesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003D19 File Offset: 0x00001F19
		public void SwapTileAsset(Object changeTile, Object newTile)
		{
			Tilemap.SwapTileAssetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(changeTile), IL2CPP.Il2CppObjectBaseToPtr(newTile));
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003D3D File Offset: 0x00001F3D
		public void SwapTile(TileBase changeTile, TileBase newTile)
		{
			this.SwapTileAsset(changeTile, newTile);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003D49 File Offset: 0x00001F49
		public bool ContainsTileAsset(Object tileAsset)
		{
			return Tilemap.ContainsTileAssetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(tileAsset));
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003D64 File Offset: 0x00001F64
		public bool ContainsTile(TileBase tileAsset)
		{
			return this.ContainsTileAsset(tileAsset);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003D7D File Offset: 0x00001F7D
		public int GetUsedTilesCount()
		{
			return Tilemap.GetUsedTilesCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003D8F File Offset: 0x00001F8F
		public int GetUsedSpritesCount()
		{
			return Tilemap.GetUsedSpritesCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003DA4 File Offset: 0x00001FA4
		public int GetUsedTilesNonAlloc(Il2CppReferenceArray<TileBase> usedTiles)
		{
			return this.Internal_GetUsedTilesNonAlloc(usedTiles);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003DC0 File Offset: 0x00001FC0
		public int GetUsedSpritesNonAlloc(Il2CppReferenceArray<Sprite> usedSprites)
		{
			return this.Internal_GetUsedSpritesNonAlloc(usedSprites);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003DDB File Offset: 0x00001FDB
		public int Internal_GetUsedTilesNonAlloc(Il2CppReferenceArray<Object> usedTiles)
		{
			return Tilemap.Internal_GetUsedTilesNonAllocDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(usedTiles));
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003DF6 File Offset: 0x00001FF6
		public int Internal_GetUsedSpritesNonAlloc(Il2CppReferenceArray<Object> usedSprites)
		{
			return Tilemap.Internal_GetUsedSpritesNonAllocDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(usedSprites));
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003E11 File Offset: 0x00002011
		public Sprite GetSprite(Vector3Int position)
		{
			return this.GetSprite_Injected(ref position);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003E1C File Offset: 0x0000201C
		public Matrix4x4 GetTransformMatrix(Vector3Int position)
		{
			Matrix4x4 matrix4x;
			this.GetTransformMatrix_Injected(ref position, out matrix4x);
			return matrix4x;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003E34 File Offset: 0x00002034
		public void SetTransformMatrix(Vector3Int position, Matrix4x4 transform)
		{
			this.SetTransformMatrix_Injected(ref position, ref transform);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003E40 File Offset: 0x00002040
		public Color GetColor(Vector3Int position)
		{
			Color color;
			this.GetColor_Injected(ref position, out color);
			return color;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003E58 File Offset: 0x00002058
		public void SetColor(Vector3Int position, Color color)
		{
			this.SetColor_Injected(ref position, ref color);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003E64 File Offset: 0x00002064
		public TileFlags GetTileFlags(Vector3Int position)
		{
			return this.GetTileFlags_Injected(ref position);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003E6E File Offset: 0x0000206E
		public void SetTileFlags(Vector3Int position, TileFlags flags)
		{
			this.SetTileFlags_Injected(ref position, flags);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003E79 File Offset: 0x00002079
		public void AddTileFlags(Vector3Int position, TileFlags flags)
		{
			this.AddTileFlags_Injected(ref position, flags);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003E84 File Offset: 0x00002084
		public void RemoveTileFlags(Vector3Int position, TileFlags flags)
		{
			this.RemoveTileFlags_Injected(ref position, flags);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003E8F File Offset: 0x0000208F
		public GameObject GetInstantiatedObject(Vector3Int position)
		{
			return this.GetInstantiatedObject_Injected(ref position);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003E99 File Offset: 0x00002099
		public GameObject GetObjectToInstantiate(Vector3Int position)
		{
			return this.GetObjectToInstantiate_Injected(ref position);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003EA3 File Offset: 0x000020A3
		public void SetColliderType(Vector3Int position, Tile.ColliderType colliderType)
		{
			this.SetColliderType_Injected(ref position, colliderType);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003EAE File Offset: 0x000020AE
		public Tile.ColliderType GetColliderType(Vector3Int position)
		{
			return this.GetColliderType_Injected(ref position);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003EB8 File Offset: 0x000020B8
		public int GetAnimationFrameCount(Vector3Int position)
		{
			return this.GetAnimationFrameCount_Injected(ref position);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003EC2 File Offset: 0x000020C2
		public int GetAnimationFrame(Vector3Int position)
		{
			return this.GetAnimationFrame_Injected(ref position);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003ECC File Offset: 0x000020CC
		public void SetAnimationFrame(Vector3Int position, int frame)
		{
			this.SetAnimationFrame_Injected(ref position, frame);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003ED7 File Offset: 0x000020D7
		public float GetAnimationTime(Vector3Int position)
		{
			return this.GetAnimationTime_Injected(ref position);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003EE1 File Offset: 0x000020E1
		public void SetAnimationTime(Vector3Int position, float time)
		{
			this.SetAnimationTime_Injected(ref position, time);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003EEC File Offset: 0x000020EC
		public void FloodFill(Vector3Int position, TileBase tile)
		{
			this.FloodFillTileAsset(position, tile);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003EF8 File Offset: 0x000020F8
		public void FloodFillTileAsset(Vector3Int position, Object tile)
		{
			this.FloodFillTileAsset_Injected(ref position, tile);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003F03 File Offset: 0x00002103
		public void BoxFill(Vector3Int position, TileBase tile, int startX, int startY, int endX, int endY)
		{
			this.BoxFillTileAsset(position, tile, startX, startY, endX, endY);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003F16 File Offset: 0x00002116
		public void BoxFillTileAsset(Vector3Int position, Object tile, int startX, int startY, int endX, int endY)
		{
			this.BoxFillTileAsset_Injected(ref position, tile, startX, startY, endX, endY);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003F28 File Offset: 0x00002128
		public void InsertCells(Vector3Int position, Vector3Int insertCells)
		{
			this.InsertCells(position, insertCells.x, insertCells.y, insertCells.z);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003F48 File Offset: 0x00002148
		public void InsertCells(Vector3Int position, int numColumns, int numRows, int numLayers)
		{
			this.InsertCells_Injected(ref position, numColumns, numRows, numLayers);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003F56 File Offset: 0x00002156
		public void DeleteCells(Vector3Int position, Vector3Int deleteCells)
		{
			this.DeleteCells(position, deleteCells.x, deleteCells.y, deleteCells.z);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003F76 File Offset: 0x00002176
		public void DeleteCells(Vector3Int position, int numColumns, int numRows, int numLayers)
		{
			this.DeleteCells_Injected(ref position, numColumns, numRows, numLayers);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00003F84 File Offset: 0x00002184
		public void ClearAllTiles()
		{
			Tilemap.ClearAllTilesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00003F96 File Offset: 0x00002196
		public void ResizeBounds()
		{
			Tilemap.ResizeBoundsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003FA8 File Offset: 0x000021A8
		public void CompressBounds()
		{
			Tilemap.CompressBoundsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00003FBA File Offset: 0x000021BA
		public void get_localBounds_Injected(out Bounds ret)
		{
			Tilemap.get_localBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00003FD0 File Offset: 0x000021D0
		public void get_localFrameBounds_Injected(out Bounds ret)
		{
			Tilemap.get_localFrameBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003FE6 File Offset: 0x000021E6
		public void get_color_Injected(out Color ret)
		{
			Tilemap.get_color_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00003FFC File Offset: 0x000021FC
		public void set_color_Injected(ref Color value)
		{
			Tilemap.set_color_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004012 File Offset: 0x00002212
		public void get_origin_Injected(out Vector3Int ret)
		{
			Tilemap.get_origin_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004028 File Offset: 0x00002228
		public void set_origin_Injected(ref Vector3Int value)
		{
			Tilemap.set_origin_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000403E File Offset: 0x0000223E
		public void get_size_Injected(out Vector3Int ret)
		{
			Tilemap.get_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004054 File Offset: 0x00002254
		public void set_size_Injected(ref Vector3Int value)
		{
			Tilemap.set_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000406A File Offset: 0x0000226A
		public void get_tileAnchor_Injected(out Vector3 ret)
		{
			Tilemap.get_tileAnchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004080 File Offset: 0x00002280
		public void set_tileAnchor_Injected(ref Vector3 value)
		{
			Tilemap.set_tileAnchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004096 File Offset: 0x00002296
		public void get_orientationMatrix_Injected(out Matrix4x4 ret)
		{
			Tilemap.get_orientationMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000040AC File Offset: 0x000022AC
		public void set_orientationMatrix_Injected(ref Matrix4x4 value)
		{
			Tilemap.set_orientationMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000040C4 File Offset: 0x000022C4
		public Object GetTileAsset_Injected(ref Vector3Int position)
		{
			IntPtr intPtr = Tilemap.GetTileAsset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004100 File Offset: 0x00002300
		public Il2CppReferenceArray<Object> GetTileAssetsBlock_Injected(ref Vector3Int position, ref Vector3Int blockDimensions)
		{
			IntPtr intPtr = Tilemap.GetTileAssetsBlock_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, ref blockDimensions);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000413D File Offset: 0x0000233D
		public int GetTileAssetsBlockNonAlloc_Injected(ref Vector3Int startPosition, ref Vector3Int endPosition, Il2CppReferenceArray<Object> tiles)
		{
			return Tilemap.GetTileAssetsBlockNonAlloc_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref startPosition, ref endPosition, IL2CPP.Il2CppObjectBaseToPtr(tiles));
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004160 File Offset: 0x00002360
		public int GetTilesRangeCount_Injected(ref Vector3Int startPosition, ref Vector3Int endPosition)
		{
			return Tilemap.GetTilesRangeCount_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref startPosition, ref endPosition);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000417A File Offset: 0x0000237A
		public int GetTileAssetsRangeNonAlloc_Injected(ref Vector3Int startPosition, ref Vector3Int endPosition, Il2CppStructArray<Vector3Int> positions, Il2CppReferenceArray<Object> tiles)
		{
			return Tilemap.GetTileAssetsRangeNonAlloc_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref startPosition, ref endPosition, IL2CPP.Il2CppObjectBaseToPtr(positions), IL2CPP.Il2CppObjectBaseToPtr(tiles));
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000041A6 File Offset: 0x000023A6
		public void SetTileAsset_Injected(ref Vector3Int position, Object tile)
		{
			Tilemap.SetTileAsset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, IL2CPP.Il2CppObjectBaseToPtr(tile));
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000041C5 File Offset: 0x000023C5
		public void INTERNAL_CALL_SetTileAssetsBlock_Injected(ref Vector3Int position, ref Vector3Int blockDimensions, Il2CppReferenceArray<Object> tileArray)
		{
			Tilemap.INTERNAL_CALL_SetTileAssetsBlock_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, ref blockDimensions, IL2CPP.Il2CppObjectBaseToPtr(tileArray));
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000041E8 File Offset: 0x000023E8
		public unsafe void SetTile_Injected(ref TileChangeData tileChangeData, bool ignoreLockFlags)
		{
			Tilemap.SetTile_InjectedDelegate setTile_InjectedDelegateField = Tilemap.SetTile_InjectedDelegateField;
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(tileChangeData);
			setTile_InjectedDelegateField(intPtr, &intPtr2, ignoreLockFlags);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000421C File Offset: 0x0000241C
		public Sprite GetSprite_Injected(ref Vector3Int position)
		{
			IntPtr intPtr = Tilemap.GetSprite_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004255 File Offset: 0x00002455
		public void GetTransformMatrix_Injected(ref Vector3Int position, out Matrix4x4 ret)
		{
			Tilemap.GetTransformMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, out ret);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000426F File Offset: 0x0000246F
		public void SetTransformMatrix_Injected(ref Vector3Int position, ref Matrix4x4 transform)
		{
			Tilemap.SetTransformMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, ref transform);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00004289 File Offset: 0x00002489
		public void GetColor_Injected(ref Vector3Int position, out Color ret)
		{
			Tilemap.GetColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, out ret);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000042A3 File Offset: 0x000024A3
		public void SetColor_Injected(ref Vector3Int position, ref Color color)
		{
			Tilemap.SetColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, ref color);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000042BD File Offset: 0x000024BD
		public TileFlags GetTileFlags_Injected(ref Vector3Int position)
		{
			return Tilemap.GetTileFlags_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000042D3 File Offset: 0x000024D3
		public void SetTileFlags_Injected(ref Vector3Int position, TileFlags flags)
		{
			Tilemap.SetTileFlags_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, flags);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000042ED File Offset: 0x000024ED
		public void AddTileFlags_Injected(ref Vector3Int position, TileFlags flags)
		{
			Tilemap.AddTileFlags_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, flags);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004307 File Offset: 0x00002507
		public void RemoveTileFlags_Injected(ref Vector3Int position, TileFlags flags)
		{
			Tilemap.RemoveTileFlags_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, flags);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004324 File Offset: 0x00002524
		public GameObject GetInstantiatedObject_Injected(ref Vector3Int position)
		{
			IntPtr intPtr = Tilemap.GetInstantiatedObject_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004360 File Offset: 0x00002560
		public GameObject GetObjectToInstantiate_Injected(ref Vector3Int position)
		{
			IntPtr intPtr = Tilemap.GetObjectToInstantiate_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004399 File Offset: 0x00002599
		public void SetColliderType_Injected(ref Vector3Int position, Tile.ColliderType colliderType)
		{
			Tilemap.SetColliderType_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, colliderType);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000043B3 File Offset: 0x000025B3
		public Tile.ColliderType GetColliderType_Injected(ref Vector3Int position)
		{
			return Tilemap.GetColliderType_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000043C9 File Offset: 0x000025C9
		public int GetAnimationFrameCount_Injected(ref Vector3Int position)
		{
			return Tilemap.GetAnimationFrameCount_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000043DF File Offset: 0x000025DF
		public int GetAnimationFrame_Injected(ref Vector3Int position)
		{
			return Tilemap.GetAnimationFrame_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000043F5 File Offset: 0x000025F5
		public void SetAnimationFrame_Injected(ref Vector3Int position, int frame)
		{
			Tilemap.SetAnimationFrame_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, frame);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000440F File Offset: 0x0000260F
		public float GetAnimationTime_Injected(ref Vector3Int position)
		{
			return Tilemap.GetAnimationTime_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004425 File Offset: 0x00002625
		public void SetAnimationTime_Injected(ref Vector3Int position, float time)
		{
			Tilemap.SetAnimationTime_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, time);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000443F File Offset: 0x0000263F
		public void FloodFillTileAsset_Injected(ref Vector3Int position, Object tile)
		{
			Tilemap.FloodFillTileAsset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, IL2CPP.Il2CppObjectBaseToPtr(tile));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000445E File Offset: 0x0000265E
		public void BoxFillTileAsset_Injected(ref Vector3Int position, Object tile, int startX, int startY, int endX, int endY)
		{
			Tilemap.BoxFillTileAsset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, IL2CPP.Il2CppObjectBaseToPtr(tile), startX, startY, endX, endY);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000448D File Offset: 0x0000268D
		public void InsertCells_Injected(ref Vector3Int position, int numColumns, int numRows, int numLayers)
		{
			Tilemap.InsertCells_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, numColumns, numRows, numLayers);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000044AF File Offset: 0x000026AF
		public void DeleteCells_Injected(ref Vector3Int position, int numColumns, int numRows, int numLayers)
		{
			Tilemap.DeleteCells_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, numColumns, numRows, numLayers);
		}

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_RefreshTile_Public_Void_Vector3Int_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_RefreshTilesNative_Internal_Void_ptr_Void_Int32_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_RefreshTile_Injected_Private_Void_byref_Vector3Int_0;

		// Token: 0x0400002F RID: 47
		private static readonly Tilemap.get_layoutGridDelegate get_layoutGridDelegateField;

		// Token: 0x04000030 RID: 48
		private static readonly Tilemap.get_animationFrameRateDelegate get_animationFrameRateDelegateField;

		// Token: 0x04000031 RID: 49
		private static readonly Tilemap.set_animationFrameRateDelegate set_animationFrameRateDelegateField;

		// Token: 0x04000032 RID: 50
		private static readonly Tilemap.get_orientationDelegate get_orientationDelegateField;

		// Token: 0x04000033 RID: 51
		private static readonly Tilemap.set_orientationDelegate set_orientationDelegateField;

		// Token: 0x04000034 RID: 52
		private static readonly Tilemap.SetTileAssetsDelegate SetTileAssetsDelegateField;

		// Token: 0x04000035 RID: 53
		private static readonly Tilemap.SetTilesDelegate SetTilesDelegateField;

		// Token: 0x04000036 RID: 54
		private static readonly Tilemap.RefreshAllTilesDelegate RefreshAllTilesDelegateField;

		// Token: 0x04000037 RID: 55
		private static readonly Tilemap.SwapTileAssetDelegate SwapTileAssetDelegateField;

		// Token: 0x04000038 RID: 56
		private static readonly Tilemap.ContainsTileAssetDelegate ContainsTileAssetDelegateField;

		// Token: 0x04000039 RID: 57
		private static readonly Tilemap.GetUsedTilesCountDelegate GetUsedTilesCountDelegateField;

		// Token: 0x0400003A RID: 58
		private static readonly Tilemap.GetUsedSpritesCountDelegate GetUsedSpritesCountDelegateField;

		// Token: 0x0400003B RID: 59
		private static readonly Tilemap.Internal_GetUsedTilesNonAllocDelegate Internal_GetUsedTilesNonAllocDelegateField;

		// Token: 0x0400003C RID: 60
		private static readonly Tilemap.Internal_GetUsedSpritesNonAllocDelegate Internal_GetUsedSpritesNonAllocDelegateField;

		// Token: 0x0400003D RID: 61
		private static readonly Tilemap.ClearAllTilesDelegate ClearAllTilesDelegateField;

		// Token: 0x0400003E RID: 62
		private static readonly Tilemap.ResizeBoundsDelegate ResizeBoundsDelegateField;

		// Token: 0x0400003F RID: 63
		private static readonly Tilemap.CompressBoundsDelegate CompressBoundsDelegateField;

		// Token: 0x04000040 RID: 64
		private static readonly Tilemap.get_localBounds_InjectedDelegate get_localBounds_InjectedDelegateField;

		// Token: 0x04000041 RID: 65
		private static readonly Tilemap.get_localFrameBounds_InjectedDelegate get_localFrameBounds_InjectedDelegateField;

		// Token: 0x04000042 RID: 66
		private static readonly Tilemap.get_color_InjectedDelegate get_color_InjectedDelegateField;

		// Token: 0x04000043 RID: 67
		private static readonly Tilemap.set_color_InjectedDelegate set_color_InjectedDelegateField;

		// Token: 0x04000044 RID: 68
		private static readonly Tilemap.get_origin_InjectedDelegate get_origin_InjectedDelegateField;

		// Token: 0x04000045 RID: 69
		private static readonly Tilemap.set_origin_InjectedDelegate set_origin_InjectedDelegateField;

		// Token: 0x04000046 RID: 70
		private static readonly Tilemap.get_size_InjectedDelegate get_size_InjectedDelegateField;

		// Token: 0x04000047 RID: 71
		private static readonly Tilemap.set_size_InjectedDelegate set_size_InjectedDelegateField;

		// Token: 0x04000048 RID: 72
		private static readonly Tilemap.get_tileAnchor_InjectedDelegate get_tileAnchor_InjectedDelegateField;

		// Token: 0x04000049 RID: 73
		private static readonly Tilemap.set_tileAnchor_InjectedDelegate set_tileAnchor_InjectedDelegateField;

		// Token: 0x0400004A RID: 74
		private static readonly Tilemap.get_orientationMatrix_InjectedDelegate get_orientationMatrix_InjectedDelegateField;

		// Token: 0x0400004B RID: 75
		private static readonly Tilemap.set_orientationMatrix_InjectedDelegate set_orientationMatrix_InjectedDelegateField;

		// Token: 0x0400004C RID: 76
		private static readonly Tilemap.GetTileAsset_InjectedDelegate GetTileAsset_InjectedDelegateField;

		// Token: 0x0400004D RID: 77
		private static readonly Tilemap.GetTileAssetsBlock_InjectedDelegate GetTileAssetsBlock_InjectedDelegateField;

		// Token: 0x0400004E RID: 78
		private static readonly Tilemap.GetTileAssetsBlockNonAlloc_InjectedDelegate GetTileAssetsBlockNonAlloc_InjectedDelegateField;

		// Token: 0x0400004F RID: 79
		private static readonly Tilemap.GetTilesRangeCount_InjectedDelegate GetTilesRangeCount_InjectedDelegateField;

		// Token: 0x04000050 RID: 80
		private static readonly Tilemap.GetTileAssetsRangeNonAlloc_InjectedDelegate GetTileAssetsRangeNonAlloc_InjectedDelegateField;

		// Token: 0x04000051 RID: 81
		private static readonly Tilemap.SetTileAsset_InjectedDelegate SetTileAsset_InjectedDelegateField;

		// Token: 0x04000052 RID: 82
		private static readonly Tilemap.INTERNAL_CALL_SetTileAssetsBlock_InjectedDelegate INTERNAL_CALL_SetTileAssetsBlock_InjectedDelegateField;

		// Token: 0x04000053 RID: 83
		private static readonly Tilemap.SetTile_InjectedDelegate SetTile_InjectedDelegateField;

		// Token: 0x04000054 RID: 84
		private static readonly Tilemap.GetSprite_InjectedDelegate GetSprite_InjectedDelegateField;

		// Token: 0x04000055 RID: 85
		private static readonly Tilemap.GetTransformMatrix_InjectedDelegate GetTransformMatrix_InjectedDelegateField;

		// Token: 0x04000056 RID: 86
		private static readonly Tilemap.SetTransformMatrix_InjectedDelegate SetTransformMatrix_InjectedDelegateField;

		// Token: 0x04000057 RID: 87
		private static readonly Tilemap.GetColor_InjectedDelegate GetColor_InjectedDelegateField;

		// Token: 0x04000058 RID: 88
		private static readonly Tilemap.SetColor_InjectedDelegate SetColor_InjectedDelegateField;

		// Token: 0x04000059 RID: 89
		private static readonly Tilemap.GetTileFlags_InjectedDelegate GetTileFlags_InjectedDelegateField;

		// Token: 0x0400005A RID: 90
		private static readonly Tilemap.SetTileFlags_InjectedDelegate SetTileFlags_InjectedDelegateField;

		// Token: 0x0400005B RID: 91
		private static readonly Tilemap.AddTileFlags_InjectedDelegate AddTileFlags_InjectedDelegateField;

		// Token: 0x0400005C RID: 92
		private static readonly Tilemap.RemoveTileFlags_InjectedDelegate RemoveTileFlags_InjectedDelegateField;

		// Token: 0x0400005D RID: 93
		private static readonly Tilemap.GetInstantiatedObject_InjectedDelegate GetInstantiatedObject_InjectedDelegateField;

		// Token: 0x0400005E RID: 94
		private static readonly Tilemap.GetObjectToInstantiate_InjectedDelegate GetObjectToInstantiate_InjectedDelegateField;

		// Token: 0x0400005F RID: 95
		private static readonly Tilemap.SetColliderType_InjectedDelegate SetColliderType_InjectedDelegateField;

		// Token: 0x04000060 RID: 96
		private static readonly Tilemap.GetColliderType_InjectedDelegate GetColliderType_InjectedDelegateField;

		// Token: 0x04000061 RID: 97
		private static readonly Tilemap.GetAnimationFrameCount_InjectedDelegate GetAnimationFrameCount_InjectedDelegateField;

		// Token: 0x04000062 RID: 98
		private static readonly Tilemap.GetAnimationFrame_InjectedDelegate GetAnimationFrame_InjectedDelegateField;

		// Token: 0x04000063 RID: 99
		private static readonly Tilemap.SetAnimationFrame_InjectedDelegate SetAnimationFrame_InjectedDelegateField;

		// Token: 0x04000064 RID: 100
		private static readonly Tilemap.GetAnimationTime_InjectedDelegate GetAnimationTime_InjectedDelegateField;

		// Token: 0x04000065 RID: 101
		private static readonly Tilemap.SetAnimationTime_InjectedDelegate SetAnimationTime_InjectedDelegateField;

		// Token: 0x04000066 RID: 102
		private static readonly Tilemap.FloodFillTileAsset_InjectedDelegate FloodFillTileAsset_InjectedDelegateField;

		// Token: 0x04000067 RID: 103
		private static readonly Tilemap.BoxFillTileAsset_InjectedDelegate BoxFillTileAsset_InjectedDelegateField;

		// Token: 0x04000068 RID: 104
		private static readonly Tilemap.InsertCells_InjectedDelegate InsertCells_InjectedDelegateField;

		// Token: 0x04000069 RID: 105
		private static readonly Tilemap.DeleteCells_InjectedDelegate DeleteCells_InjectedDelegateField;

		// Token: 0x02000007 RID: 7
		public enum Orientation
		{
			// Token: 0x0400006B RID: 107
			XY,
			// Token: 0x0400006C RID: 108
			XZ,
			// Token: 0x0400006D RID: 109
			YX,
			// Token: 0x0400006E RID: 110
			YZ,
			// Token: 0x0400006F RID: 111
			ZX,
			// Token: 0x04000070 RID: 112
			ZY,
			// Token: 0x04000071 RID: 113
			Custom
		}

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x060000C1 RID: 193
		private delegate IntPtr get_layoutGridDelegate(IntPtr @this);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x060000C3 RID: 195
		private delegate float get_animationFrameRateDelegate(IntPtr @this);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x060000C5 RID: 197
		private delegate void set_animationFrameRateDelegate(IntPtr @this, float value);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x060000C7 RID: 199
		private delegate Tilemap.Orientation get_orientationDelegate(IntPtr @this);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x060000C9 RID: 201
		private delegate void set_orientationDelegate(IntPtr @this, Tilemap.Orientation value);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x060000CB RID: 203
		private delegate void SetTileAssetsDelegate(IntPtr @this, IntPtr positionArray, IntPtr tileArray);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x060000CD RID: 205
		private delegate void SetTilesDelegate(IntPtr @this, IntPtr tileChangeDataArray, bool ignoreLockFlags);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x060000CF RID: 207
		private delegate void RefreshAllTilesDelegate(IntPtr @this);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x060000D1 RID: 209
		private delegate void SwapTileAssetDelegate(IntPtr @this, IntPtr changeTile, IntPtr newTile);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x060000D3 RID: 211
		private delegate bool ContainsTileAssetDelegate(IntPtr @this, IntPtr tileAsset);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x060000D5 RID: 213
		private delegate int GetUsedTilesCountDelegate(IntPtr @this);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x060000D7 RID: 215
		private delegate int GetUsedSpritesCountDelegate(IntPtr @this);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x060000D9 RID: 217
		private delegate int Internal_GetUsedTilesNonAllocDelegate(IntPtr @this, IntPtr usedTiles);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x060000DB RID: 219
		private delegate int Internal_GetUsedSpritesNonAllocDelegate(IntPtr @this, IntPtr usedSprites);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x060000DD RID: 221
		private delegate void ClearAllTilesDelegate(IntPtr @this);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x060000DF RID: 223
		private delegate void ResizeBoundsDelegate(IntPtr @this);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x060000E1 RID: 225
		private delegate void CompressBoundsDelegate(IntPtr @this);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x060000E3 RID: 227
		private delegate void get_localBounds_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x060000E5 RID: 229
		private delegate void get_localFrameBounds_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x060000E7 RID: 231
		private delegate void get_color_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x060000E9 RID: 233
		private delegate void set_color_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x060000EB RID: 235
		private delegate void get_origin_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x060000ED RID: 237
		private delegate void set_origin_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000EF RID: 239
		private delegate void get_size_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000F1 RID: 241
		private delegate void set_size_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000F3 RID: 243
		private delegate void get_tileAnchor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000F5 RID: 245
		private delegate void set_tileAnchor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060000F7 RID: 247
		private delegate void get_orientationMatrix_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x060000F9 RID: 249
		private delegate void set_orientationMatrix_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060000FB RID: 251
		private delegate IntPtr GetTileAsset_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x060000FD RID: 253
		private delegate IntPtr GetTileAssetsBlock_InjectedDelegate(IntPtr @this, IntPtr position, IntPtr blockDimensions);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000FF RID: 255
		private delegate int GetTileAssetsBlockNonAlloc_InjectedDelegate(IntPtr @this, IntPtr startPosition, IntPtr endPosition, IntPtr tiles);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x06000101 RID: 257
		private delegate int GetTilesRangeCount_InjectedDelegate(IntPtr @this, IntPtr startPosition, IntPtr endPosition);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x06000103 RID: 259
		private delegate int GetTileAssetsRangeNonAlloc_InjectedDelegate(IntPtr @this, IntPtr startPosition, IntPtr endPosition, IntPtr positions, IntPtr tiles);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x06000105 RID: 261
		private delegate void SetTileAsset_InjectedDelegate(IntPtr @this, IntPtr position, IntPtr tile);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x06000107 RID: 263
		private delegate void INTERNAL_CALL_SetTileAssetsBlock_InjectedDelegate(IntPtr @this, IntPtr position, IntPtr blockDimensions, IntPtr tileArray);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x06000109 RID: 265
		private delegate void SetTile_InjectedDelegate(IntPtr @this, IntPtr tileChangeData, bool ignoreLockFlags);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x0600010B RID: 267
		private delegate IntPtr GetSprite_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x0600010D RID: 269
		private delegate void GetTransformMatrix_InjectedDelegate(IntPtr @this, IntPtr position, [Out] IntPtr ret);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x0600010F RID: 271
		private delegate void SetTransformMatrix_InjectedDelegate(IntPtr @this, IntPtr position, IntPtr transform);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x06000111 RID: 273
		private delegate void GetColor_InjectedDelegate(IntPtr @this, IntPtr position, [Out] IntPtr ret);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x06000113 RID: 275
		private delegate void SetColor_InjectedDelegate(IntPtr @this, IntPtr position, IntPtr color);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x06000115 RID: 277
		private delegate TileFlags GetTileFlags_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x06000117 RID: 279
		private delegate void SetTileFlags_InjectedDelegate(IntPtr @this, IntPtr position, TileFlags flags);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000119 RID: 281
		private delegate void AddTileFlags_InjectedDelegate(IntPtr @this, IntPtr position, TileFlags flags);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x0600011B RID: 283
		private delegate void RemoveTileFlags_InjectedDelegate(IntPtr @this, IntPtr position, TileFlags flags);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x0600011D RID: 285
		private delegate IntPtr GetInstantiatedObject_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x0600011F RID: 287
		private delegate IntPtr GetObjectToInstantiate_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x06000121 RID: 289
		private delegate void SetColliderType_InjectedDelegate(IntPtr @this, IntPtr position, Tile.ColliderType colliderType);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x06000123 RID: 291
		private delegate Tile.ColliderType GetColliderType_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x06000125 RID: 293
		private delegate int GetAnimationFrameCount_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x06000127 RID: 295
		private delegate int GetAnimationFrame_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x06000129 RID: 297
		private delegate void SetAnimationFrame_InjectedDelegate(IntPtr @this, IntPtr position, int frame);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x0600012B RID: 299
		private delegate float GetAnimationTime_InjectedDelegate(IntPtr @this, IntPtr position);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x0600012D RID: 301
		private delegate void SetAnimationTime_InjectedDelegate(IntPtr @this, IntPtr position, float time);

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x0600012F RID: 303
		private delegate void FloodFillTileAsset_InjectedDelegate(IntPtr @this, IntPtr position, IntPtr tile);

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x06000131 RID: 305
		private delegate void BoxFillTileAsset_InjectedDelegate(IntPtr @this, IntPtr position, IntPtr tile, int startX, int startY, int endX, int endY);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x06000133 RID: 307
		private delegate void InsertCells_InjectedDelegate(IntPtr @this, IntPtr position, int numColumns, int numRows, int numLayers);

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x06000135 RID: 309
		private delegate void DeleteCells_InjectedDelegate(IntPtr @this, IntPtr position, int numColumns, int numRows, int numLayers);
	}
}
