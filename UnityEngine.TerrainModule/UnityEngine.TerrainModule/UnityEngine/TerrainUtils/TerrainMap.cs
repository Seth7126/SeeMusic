using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.TerrainUtils
{
	// Token: 0x020000A5 RID: 165
	public class TerrainMap : Object
	{
		// Token: 0x06000259 RID: 601 RVA: 0x00005958 File Offset: 0x00003B58
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1177975, RefRangeEnd = 1177986, XrefRangeStart = 1177972, XrefRangeEnd = 1177975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Terrain GetTerrain(int tileX, int tileZ)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tileX;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileZ;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.NativeMethodInfoPtr_GetTerrain_Public_Terrain_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Terrain>(intPtr3) : null;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x000059D4 File Offset: 0x00003BD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1178024, RefRangeEnd = 1178025, XrefRangeStart = 1177986, XrefRangeEnd = 1178024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TerrainMap CreateFromPlacement(Terrain originTerrain, Predicate<Terrain> filter = null, bool fullValidation = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(originTerrain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fullValidation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.NativeMethodInfoPtr_CreateFromPlacement_Public_Static_TerrainMap_Terrain_Predicate_1_Terrain_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TerrainMap>(intPtr3) : null;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00005A60 File Offset: 0x00003C60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1178059, RefRangeEnd = 1178060, XrefRangeStart = 1178025, XrefRangeEnd = 1178059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TerrainMap CreateFromPlacement(Vector2 gridOrigin, Vector2 gridSize, Predicate<Terrain> filter = null, bool fullValidation = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref gridOrigin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gridSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fullValidation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.NativeMethodInfoPtr_CreateFromPlacement_Public_Static_TerrainMap_Vector2_Vector2_Predicate_1_Terrain_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TerrainMap>(intPtr3) : null;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00005AF8 File Offset: 0x00003CF8
		public unsafe Dictionary<TerrainTileCoord, Terrain> terrainTiles
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.NativeMethodInfoPtr_get_terrainTiles_Public_get_Dictionary_2_TerrainTileCoord_Terrain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<TerrainTileCoord, Terrain>>(intPtr3) : null;
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00005B50 File Offset: 0x00003D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178060, XrefRangeEnd = 1178069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TerrainMap()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00005B9C File Offset: 0x00003D9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1178084, RefRangeEnd = 1178085, XrefRangeStart = 1178069, XrefRangeEnd = 1178084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddTerrainInternal(int x, int z, Terrain terrain)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(terrain);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.NativeMethodInfoPtr_AddTerrainInternal_Private_Void_Int32_Int32_Terrain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00005C1C File Offset: 0x00003E1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1178098, RefRangeEnd = 1178099, XrefRangeStart = 1178085, XrefRangeEnd = 1178098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryToAddTerrain(int tileX, int tileZ, Terrain terrain)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tileX;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileZ;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(terrain);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.NativeMethodInfoPtr_TryToAddTerrain_Private_Boolean_Int32_Int32_Terrain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00005CAC File Offset: 0x00003EAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1178176, RefRangeEnd = 1178177, XrefRangeStart = 1178099, XrefRangeEnd = 1178176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateTerrain(int tileX, int tileZ)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tileX;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileZ;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.NativeMethodInfoPtr_ValidateTerrain_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00005D14 File Offset: 0x00003F14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1178195, RefRangeEnd = 1178196, XrefRangeStart = 1178177, XrefRangeEnd = 1178195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TerrainMapStatusCode Validate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.NativeMethodInfoPtr_Validate_Private_TerrainMapStatusCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00005D64 File Offset: 0x00003F64
		// Note: this type is marked as 'beforefieldinit'.
		static TerrainMap()
		{
			Il2CppClassPointerStore<TerrainMap>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TerrainModule.dll", "UnityEngine.TerrainUtils", "TerrainMap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr);
			TerrainMap.NativeFieldInfoPtr_m_patchSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, "m_patchSize");
			TerrainMap.NativeFieldInfoPtr_m_errorCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, "m_errorCode");
			TerrainMap.NativeFieldInfoPtr_m_terrainTiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, "m_terrainTiles");
			TerrainMap.NativeMethodInfoPtr_GetTerrain_Public_Terrain_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, 100663325);
			TerrainMap.NativeMethodInfoPtr_CreateFromPlacement_Public_Static_TerrainMap_Terrain_Predicate_1_Terrain_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, 100663326);
			TerrainMap.NativeMethodInfoPtr_CreateFromPlacement_Public_Static_TerrainMap_Vector2_Vector2_Predicate_1_Terrain_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, 100663327);
			TerrainMap.NativeMethodInfoPtr_get_terrainTiles_Public_get_Dictionary_2_TerrainTileCoord_Terrain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, 100663328);
			TerrainMap.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, 100663329);
			TerrainMap.NativeMethodInfoPtr_AddTerrainInternal_Private_Void_Int32_Int32_Terrain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, 100663330);
			TerrainMap.NativeMethodInfoPtr_TryToAddTerrain_Private_Boolean_Int32_Int32_Terrain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, 100663331);
			TerrainMap.NativeMethodInfoPtr_ValidateTerrain_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, 100663332);
			TerrainMap.NativeMethodInfoPtr_Validate_Private_TerrainMapStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, 100663333);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x000033DC File Offset: 0x000015DC
		public TerrainMap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00005E84 File Offset: 0x00004084
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00005EAC File Offset: 0x000040AC
		public unsafe Vector3 m_patchSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainMap.NativeFieldInfoPtr_m_patchSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainMap.NativeFieldInfoPtr_m_patchSize)) = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00005ED0 File Offset: 0x000040D0
		// (set) Token: 0x06000267 RID: 615 RVA: 0x00005EF8 File Offset: 0x000040F8
		public unsafe TerrainMapStatusCode m_errorCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainMap.NativeFieldInfoPtr_m_errorCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainMap.NativeFieldInfoPtr_m_errorCode)) = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00005F1C File Offset: 0x0000411C
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00005F50 File Offset: 0x00004150
		public unsafe Dictionary<TerrainTileCoord, Terrain> m_terrainTiles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainMap.NativeFieldInfoPtr_m_terrainTiles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TerrainTileCoord, Terrain>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainMap.NativeFieldInfoPtr_m_terrainTiles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00003468 File Offset: 0x00001668
		public static TerrainMap CreateFromConnectedNeighbors(Terrain originTerrain, [Optional] Predicate<Terrain> filter, [Optional] bool fullValidation)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeFieldInfoPtr_m_patchSize;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeFieldInfoPtr_m_errorCode;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeFieldInfoPtr_m_terrainTiles;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_GetTerrain_Public_Terrain_Int32_Int32_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromPlacement_Public_Static_TerrainMap_Terrain_Predicate_1_Terrain_Boolean_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromPlacement_Public_Static_TerrainMap_Vector2_Vector2_Predicate_1_Terrain_Boolean_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_get_terrainTiles_Public_get_Dictionary_2_TerrainTileCoord_Terrain_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_AddTerrainInternal_Private_Void_Int32_Int32_Terrain_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_TryToAddTerrain_Private_Boolean_Int32_Int32_Terrain_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_ValidateTerrain_Private_Void_Int32_Int32_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Private_TerrainMapStatusCode_0;

		// Token: 0x020000A6 RID: 166
		[ObfuscatedName("UnityEngine.TerrainUtils.TerrainMap/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIngrUnique : Object
		{
			// Token: 0x0600026B RID: 619 RVA: 0x00005F78 File Offset: 0x00004178
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIngrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600026C RID: 620 RVA: 0x00005FC4 File Offset: 0x000041C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177970, XrefRangeEnd = 1177972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CreateFromPlacement_b__0(Terrain x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique.NativeMethodInfoPtr__CreateFromPlacement_b__0_Internal_Boolean_Terrain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600026D RID: 621 RVA: 0x0000602C File Offset: 0x0000422C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIngrUnique()
			{
				Il2CppClassPointerStore<TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TerrainMap>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique>.NativeClassPtr);
				TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique.NativeFieldInfoPtr_groupID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique>.NativeClassPtr, "groupID");
				TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique>.NativeClassPtr, 100663334);
				TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique.NativeMethodInfoPtr__CreateFromPlacement_b__0_Internal_Boolean_Terrain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique>.NativeClassPtr, 100663335);
			}

			// Token: 0x0600026E RID: 622 RVA: 0x000033DC File Offset: 0x000015DC
			public ObjectCompilerGeneratedNPrivateSealedIngrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x0600026F RID: 623 RVA: 0x00006094 File Offset: 0x00004294
			// (set) Token: 0x06000270 RID: 624 RVA: 0x000060BC File Offset: 0x000042BC
			public unsafe int groupID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique.NativeFieldInfoPtr_groupID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainMap.ObjectCompilerGeneratedNPrivateSealedIngrUnique.NativeFieldInfoPtr_groupID)) = value;
				}
			}

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeFieldInfoPtr_groupID;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeMethodInfoPtr__CreateFromPlacement_b__0_Internal_Boolean_Terrain_0;
		}

		// Token: 0x020000A7 RID: 167
		public sealed class <>c__DisplayClass3_0
		{
		}
	}
}
