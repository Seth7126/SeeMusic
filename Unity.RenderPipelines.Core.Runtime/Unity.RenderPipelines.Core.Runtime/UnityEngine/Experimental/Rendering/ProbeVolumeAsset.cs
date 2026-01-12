using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x0200002C RID: 44
	public class ProbeVolumeAsset : ScriptableObject
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000C740 File Offset: 0x0000A940
		public unsafe int Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeAsset.NativeMethodInfoPtr_get_Version_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000C790 File Offset: 0x0000A990
		public unsafe int maxSubdivision
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeAsset.NativeMethodInfoPtr_get_maxSubdivision_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000C7E0 File Offset: 0x0000A9E0
		public unsafe float minBrickSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeAsset.NativeMethodInfoPtr_get_minBrickSize_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000C830 File Offset: 0x0000AA30
		[CallerCount(0)]
		public unsafe bool CompatibleWith(ProbeVolumeAsset otherAsset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(otherAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeAsset.NativeMethodInfoPtr_CompatibleWith_Internal_Boolean_ProbeVolumeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000C898 File Offset: 0x0000AA98
		[CallerCount(0)]
		public unsafe string GetSerializedFullPath()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeAsset.NativeMethodInfoPtr_GetSerializedFullPath_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923547, XrefRangeEnd = 923560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeVolumeAsset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeVolumeAsset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000C930 File Offset: 0x0000AB30
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeVolumeAsset()
		{
			Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeVolumeAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr);
			ProbeVolumeAsset.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "m_Version");
			ProbeVolumeAsset.NativeFieldInfoPtr_cells = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "cells");
			ProbeVolumeAsset.NativeFieldInfoPtr_maxCellPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "maxCellPosition");
			ProbeVolumeAsset.NativeFieldInfoPtr_minCellPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "minCellPosition");
			ProbeVolumeAsset.NativeFieldInfoPtr_globalBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "globalBounds");
			ProbeVolumeAsset.NativeFieldInfoPtr_bands = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "bands");
			ProbeVolumeAsset.NativeFieldInfoPtr_m_AssetFullPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "m_AssetFullPath");
			ProbeVolumeAsset.NativeFieldInfoPtr_cellSizeInBricks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "cellSizeInBricks");
			ProbeVolumeAsset.NativeFieldInfoPtr_minDistanceBetweenProbes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "minDistanceBetweenProbes");
			ProbeVolumeAsset.NativeFieldInfoPtr_simplificationLevels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, "simplificationLevels");
			ProbeVolumeAsset.NativeMethodInfoPtr_get_Version_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, 100663505);
			ProbeVolumeAsset.NativeMethodInfoPtr_get_maxSubdivision_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, 100663506);
			ProbeVolumeAsset.NativeMethodInfoPtr_get_minBrickSize_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, 100663507);
			ProbeVolumeAsset.NativeMethodInfoPtr_CompatibleWith_Internal_Boolean_ProbeVolumeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, 100663508);
			ProbeVolumeAsset.NativeMethodInfoPtr_GetSerializedFullPath_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, 100663509);
			ProbeVolumeAsset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeVolumeAsset>.NativeClassPtr, 100663510);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000C200 File Offset: 0x0000A400
		public ProbeVolumeAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000CAA0 File Offset: 0x0000ACA0
		// (set) Token: 0x06000279 RID: 633 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		public unsafe int m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000CAEC File Offset: 0x0000ACEC
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000CB20 File Offset: 0x0000AD20
		public unsafe List<ProbeReferenceVolume.Cell> cells
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_cells);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeReferenceVolume.Cell>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_cells), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000CB48 File Offset: 0x0000AD48
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000CB70 File Offset: 0x0000AD70
		public unsafe Vector3Int maxCellPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_maxCellPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_maxCellPosition)) = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000CB94 File Offset: 0x0000AD94
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000CBBC File Offset: 0x0000ADBC
		public unsafe Vector3Int minCellPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_minCellPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_minCellPosition)) = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000CBE0 File Offset: 0x0000ADE0
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000CC08 File Offset: 0x0000AE08
		public unsafe Bounds globalBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_globalBounds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_globalBounds)) = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000CC2C File Offset: 0x0000AE2C
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000CC54 File Offset: 0x0000AE54
		public unsafe ProbeVolumeSHBands bands
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_bands);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_bands)) = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000CC78 File Offset: 0x0000AE78
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000CCA1 File Offset: 0x0000AEA1
		public unsafe string m_AssetFullPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_m_AssetFullPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_m_AssetFullPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000CCC8 File Offset: 0x0000AEC8
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		public unsafe int cellSizeInBricks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_cellSizeInBricks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_cellSizeInBricks)) = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000CD14 File Offset: 0x0000AF14
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000CD3C File Offset: 0x0000AF3C
		public unsafe float minDistanceBetweenProbes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_minDistanceBetweenProbes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_minDistanceBetweenProbes)) = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000CD60 File Offset: 0x0000AF60
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0000CD88 File Offset: 0x0000AF88
		public unsafe int simplificationLevels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_simplificationLevels);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeVolumeAsset.NativeFieldInfoPtr_simplificationLevels)) = value;
			}
		}

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeFieldInfoPtr_cells;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeFieldInfoPtr_maxCellPosition;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeFieldInfoPtr_minCellPosition;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeFieldInfoPtr_globalBounds;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeFieldInfoPtr_bands;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeFieldInfoPtr_m_AssetFullPath;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeFieldInfoPtr_cellSizeInBricks;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeFieldInfoPtr_minDistanceBetweenProbes;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeFieldInfoPtr_simplificationLevels;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_get_Int32_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_get_maxSubdivision_Internal_get_Int32_0;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_get_minBrickSize_Internal_get_Single_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_CompatibleWith_Internal_Boolean_ProbeVolumeAsset_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializedFullPath_Public_String_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200002D RID: 45
		[Serializable]
		public enum AssetVersion
		{
			// Token: 0x040001E7 RID: 487
			First,
			// Token: 0x040001E8 RID: 488
			AddProbeVolumesAtlasEncodingModes,
			// Token: 0x040001E9 RID: 489
			PV2,
			// Token: 0x040001EA RID: 490
			ChunkBasedIndex,
			// Token: 0x040001EB RID: 491
			Max,
			// Token: 0x040001EC RID: 492
			Current = 3
		}
	}
}
