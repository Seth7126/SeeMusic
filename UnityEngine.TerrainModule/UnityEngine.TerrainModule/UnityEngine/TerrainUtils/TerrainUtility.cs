using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.TerrainUtils
{
	// Token: 0x020000A8 RID: 168
	public static class TerrainUtility : Object
	{
		// Token: 0x06000271 RID: 625 RVA: 0x000060E0 File Offset: 0x000042E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1178206, RefRangeEnd = 1178208, XrefRangeStart = 1178204, XrefRangeEnd = 1178206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ValidTerrainsExist()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainUtility.NativeMethodInfoPtr_ValidTerrainsExist_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00006124 File Offset: 0x00004324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178208, XrefRangeEnd = 1178215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearConnectivity()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainUtility.NativeMethodInfoPtr_ClearConnectivity_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00006158 File Offset: 0x00004358
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1178258, RefRangeEnd = 1178259, XrefRangeStart = 1178215, XrefRangeEnd = 1178258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<int, TerrainMap> CollectTerrains(bool onlyAutoConnectedTerrains = true)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref onlyAutoConnectedTerrains;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainUtility.NativeMethodInfoPtr_CollectTerrains_Internal_Static_Dictionary_2_Int32_TerrainMap_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<int, TerrainMap>>(intPtr3) : null;
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x000061B4 File Offset: 0x000043B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178259, XrefRangeEnd = 1178304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AutoConnect()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainUtility.NativeMethodInfoPtr_AutoConnect_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x000061E8 File Offset: 0x000043E8
		// Note: this type is marked as 'beforefieldinit'.
		static TerrainUtility()
		{
			Il2CppClassPointerStore<TerrainUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TerrainModule.dll", "UnityEngine.TerrainUtils", "TerrainUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TerrainUtility>.NativeClassPtr);
			TerrainUtility.NativeMethodInfoPtr_ValidTerrainsExist_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainUtility>.NativeClassPtr, 100663336);
			TerrainUtility.NativeMethodInfoPtr_ClearConnectivity_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainUtility>.NativeClassPtr, 100663337);
			TerrainUtility.NativeMethodInfoPtr_CollectTerrains_Internal_Static_Dictionary_2_Int32_TerrainMap_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainUtility>.NativeClassPtr, 100663338);
			TerrainUtility.NativeMethodInfoPtr_AutoConnect_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainUtility>.NativeClassPtr, 100663339);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000033DC File Offset: 0x000015DC
		public TerrainUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_ValidTerrainsExist_Internal_Static_Boolean_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_ClearConnectivity_Internal_Static_Void_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_CollectTerrains_Internal_Static_Dictionary_2_Int32_TerrainMap_Boolean_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_AutoConnect_Public_Static_Void_0;

		// Token: 0x020000A9 RID: 169
		[ObfuscatedName("UnityEngine.TerrainUtils.TerrainUtility/<>c__DisplayClass2_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBoonUnique : Object
		{
			// Token: 0x06000277 RID: 631 RVA: 0x00006268 File Offset: 0x00004468
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBoonUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000278 RID: 632 RVA: 0x000062B4 File Offset: 0x000044B4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBoonUnique()
			{
				Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TerrainUtility>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique>.NativeClassPtr);
				TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique.NativeFieldInfoPtr_onlyAutoConnectedTerrains = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique>.NativeClassPtr, "onlyAutoConnectedTerrains");
				TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique>.NativeClassPtr, 100663340);
			}

			// Token: 0x06000279 RID: 633 RVA: 0x000033DC File Offset: 0x000015DC
			public ObjectCompilerGeneratedNPrivateSealedBoonUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600027A RID: 634 RVA: 0x00006308 File Offset: 0x00004508
			// (set) Token: 0x0600027B RID: 635 RVA: 0x00006330 File Offset: 0x00004530
			public unsafe bool onlyAutoConnectedTerrains
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique.NativeFieldInfoPtr_onlyAutoConnectedTerrains);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique.NativeFieldInfoPtr_onlyAutoConnectedTerrains)) = value;
				}
			}

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeFieldInfoPtr_onlyAutoConnectedTerrains;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000AA RID: 170
		[ObfuscatedName("UnityEngine.TerrainUtils.TerrainUtility/<>c__DisplayClass2_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTetObUnique : Object
		{
			// Token: 0x0600027C RID: 636 RVA: 0x00006354 File Offset: 0x00004554
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTetObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600027D RID: 637 RVA: 0x000063A0 File Offset: 0x000045A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178196, XrefRangeEnd = 1178204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CollectTerrains_b__0(Terrain x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeMethodInfoPtr__CollectTerrains_b__0_Internal_Boolean_Terrain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600027E RID: 638 RVA: 0x00006408 File Offset: 0x00004608
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTetObUnique()
			{
				Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TerrainUtility>.NativeClassPtr, "<>c__DisplayClass2_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique>.NativeClassPtr);
				TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique>.NativeClassPtr, "t");
				TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedBoonUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique>.NativeClassPtr, "CS$<>8__locals1");
				TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique>.NativeClassPtr, 100663341);
				TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeMethodInfoPtr__CollectTerrains_b__0_Internal_Boolean_Terrain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique>.NativeClassPtr, 100663342);
			}

			// Token: 0x0600027F RID: 639 RVA: 0x000033DC File Offset: 0x000015DC
			public ObjectCompilerGeneratedNPrivateSealedTetObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000280 RID: 640 RVA: 0x00006484 File Offset: 0x00004684
			// (set) Token: 0x06000281 RID: 641 RVA: 0x000064B8 File Offset: 0x000046B8
			public unsafe Terrain t
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeFieldInfoPtr_t);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Terrain>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x06000282 RID: 642 RVA: 0x000064E0 File Offset: 0x000046E0
			// (set) Token: 0x06000283 RID: 643 RVA: 0x00006514 File Offset: 0x00004714
			public unsafe TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique field_Public_ObjectCompilerGeneratedNPrivateSealedBoonUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedBoonUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TerrainUtility.ObjectCompilerGeneratedNPrivateSealedBoonUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TerrainUtility.ObjectCompilerGeneratedNPrivateSealedTetObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedBoonUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeFieldInfoPtr_t;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedBoonUnique_0;

			// Token: 0x040000EE RID: 238
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000EF RID: 239
			private static readonly IntPtr NativeMethodInfoPtr__CollectTerrains_b__0_Internal_Boolean_Terrain_0;
		}

		// Token: 0x020000AB RID: 171
		public sealed class <>c__DisplayClass2_0
		{
		}

		// Token: 0x020000AC RID: 172
		public sealed class <>c__DisplayClass2_1
		{
		}
	}
}
