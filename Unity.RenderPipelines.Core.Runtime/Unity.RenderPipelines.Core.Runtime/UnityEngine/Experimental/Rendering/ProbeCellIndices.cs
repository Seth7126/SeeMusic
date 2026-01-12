using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000013 RID: 19
	public class ProbeCellIndices : Object
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00005B14 File Offset: 0x00003D14
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00005B64 File Offset: 0x00003D64
		public unsafe int estimatedVMemCost
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_get_estimatedVMemCost_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_set_estimatedVMemCost_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005BB8 File Offset: 0x00003DB8
		[CallerCount(0)]
		public unsafe Vector3Int GetCellIndexDimension()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_GetCellIndexDimension_Internal_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005C08 File Offset: 0x00003E08
		[CallerCount(0)]
		public unsafe Vector3Int GetCellMinPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_GetCellMinPosition_Internal_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005C58 File Offset: 0x00003E58
		[CallerCount(0)]
		public unsafe int GetFlatIndex(Vector3Int normalizedPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref normalizedPos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_GetFlatIndex_Private_Int32_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005CBC File Offset: 0x00003EBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922066, RefRangeEnd = 922067, XrefRangeStart = 922047, XrefRangeEnd = 922066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeCellIndices(Vector3Int cellMin, Vector3Int cellMax, int cellSizeInMinBricks)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cellMin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellMax;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellSizeInMinBricks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr__ctor_Internal_Void_Vector3Int_Vector3Int_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005D40 File Offset: 0x00003F40
		[CallerCount(0)]
		public unsafe int GetFlatIdxForCell(Vector3Int cellPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cellPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_GetFlatIdxForCell_Internal_Int32_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005DA4 File Offset: 0x00003FA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922075, RefRangeEnd = 922076, XrefRangeStart = 922067, XrefRangeEnd = 922075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCell(int cellFlatIdx, ProbeBrickIndex.CellIndexUpdateInfo cellUpdateInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cellFlatIdx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellUpdateInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_AddCell_Internal_Void_Int32_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005E0C File Offset: 0x0000400C
		[CallerCount(0)]
		public unsafe void MarkCellAsUnloaded(int cellFlatIdx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cellFlatIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_MarkCellAsUnloaded_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00005E60 File Offset: 0x00004060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922076, XrefRangeEnd = 922077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushComputeData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_PushComputeData_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005EA4 File Offset: 0x000040A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922077, XrefRangeEnd = 922080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetRuntimeResources(ref ProbeReferenceVolume.RuntimeResources rr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(rr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_GetRuntimeResources_Internal_Void_byref_RuntimeResources_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005F00 File Offset: 0x00004100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922080, XrefRangeEnd = 922085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005F44 File Offset: 0x00004144
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeCellIndices()
		{
			Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeCellIndices");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr);
			ProbeCellIndices.NativeFieldInfoPtr_kUintPerEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, "kUintPerEntry");
			ProbeCellIndices.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, "<estimatedVMemCost>k__BackingField");
			ProbeCellIndices.NativeFieldInfoPtr_m_IndexOfIndicesBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, "m_IndexOfIndicesBuffer");
			ProbeCellIndices.NativeFieldInfoPtr_m_IndexOfIndicesData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, "m_IndexOfIndicesData");
			ProbeCellIndices.NativeFieldInfoPtr_m_CellCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, "m_CellCount");
			ProbeCellIndices.NativeFieldInfoPtr_m_CellMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, "m_CellMin");
			ProbeCellIndices.NativeFieldInfoPtr_m_CellSizeInMinBricks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, "m_CellSizeInMinBricks");
			ProbeCellIndices.NativeFieldInfoPtr_m_NeedUpdateComputeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, "m_NeedUpdateComputeBuffer");
			ProbeCellIndices.NativeMethodInfoPtr_get_estimatedVMemCost_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663372);
			ProbeCellIndices.NativeMethodInfoPtr_set_estimatedVMemCost_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663373);
			ProbeCellIndices.NativeMethodInfoPtr_GetCellIndexDimension_Internal_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663374);
			ProbeCellIndices.NativeMethodInfoPtr_GetCellMinPosition_Internal_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663375);
			ProbeCellIndices.NativeMethodInfoPtr_GetFlatIndex_Private_Int32_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663376);
			ProbeCellIndices.NativeMethodInfoPtr__ctor_Internal_Void_Vector3Int_Vector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663377);
			ProbeCellIndices.NativeMethodInfoPtr_GetFlatIdxForCell_Internal_Int32_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663378);
			ProbeCellIndices.NativeMethodInfoPtr_AddCell_Internal_Void_Int32_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663379);
			ProbeCellIndices.NativeMethodInfoPtr_MarkCellAsUnloaded_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663380);
			ProbeCellIndices.NativeMethodInfoPtr_PushComputeData_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663381);
			ProbeCellIndices.NativeMethodInfoPtr_GetRuntimeResources_Internal_Void_byref_RuntimeResources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663382);
			ProbeCellIndices.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, 100663383);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ProbeCellIndices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00006104 File Offset: 0x00004304
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00006122 File Offset: 0x00004322
		public unsafe static int kUintPerEntry
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ProbeCellIndices.NativeFieldInfoPtr_kUintPerEntry, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeCellIndices.NativeFieldInfoPtr_kUintPerEntry, (void*)(&value));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00006134 File Offset: 0x00004334
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0000615C File Offset: 0x0000435C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006180 File Offset: 0x00004380
		// (set) Token: 0x060000EA RID: 234 RVA: 0x000061B4 File Offset: 0x000043B4
		public unsafe ComputeBuffer m_IndexOfIndicesBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_IndexOfIndicesBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_IndexOfIndicesBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000061DC File Offset: 0x000043DC
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00006210 File Offset: 0x00004410
		public unsafe Il2CppStructArray<uint> m_IndexOfIndicesData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_IndexOfIndicesData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_IndexOfIndicesData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006238 File Offset: 0x00004438
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00006260 File Offset: 0x00004460
		public unsafe Vector3Int m_CellCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_CellCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_CellCount)) = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00006284 File Offset: 0x00004484
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000062AC File Offset: 0x000044AC
		public unsafe Vector3Int m_CellMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_CellMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_CellMin)) = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000062D0 File Offset: 0x000044D0
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x000062F8 File Offset: 0x000044F8
		public unsafe int m_CellSizeInMinBricks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_CellSizeInMinBricks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_CellSizeInMinBricks)) = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000631C File Offset: 0x0000451C
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00006344 File Offset: 0x00004544
		public unsafe bool m_NeedUpdateComputeBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_NeedUpdateComputeBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeCellIndices.NativeFieldInfoPtr_m_NeedUpdateComputeBuffer)) = value;
			}
		}

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeFieldInfoPtr_kUintPerEntry;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeFieldInfoPtr_m_IndexOfIndicesBuffer;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeFieldInfoPtr_m_IndexOfIndicesData;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeFieldInfoPtr_m_CellCount;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_m_CellMin;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr_m_CellSizeInMinBricks;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeFieldInfoPtr_m_NeedUpdateComputeBuffer;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_get_estimatedVMemCost_Internal_get_Int32_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_set_estimatedVMemCost_Private_set_Void_Int32_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_GetCellIndexDimension_Internal_Vector3Int_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_GetCellMinPosition_Internal_Vector3Int_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_GetFlatIndex_Private_Int32_Vector3Int_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Vector3Int_Vector3Int_Int32_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_GetFlatIdxForCell_Internal_Int32_Vector3Int_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_AddCell_Internal_Void_Int32_CellIndexUpdateInfo_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_MarkCellAsUnloaded_Internal_Void_Int32_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_PushComputeData_Internal_Void_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeResources_Internal_Void_byref_RuntimeResources_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;

		// Token: 0x02000014 RID: 20
		[StructLayout(2)]
		public struct IndexMetaData
		{
			// Token: 0x060000F5 RID: 245 RVA: 0x00006368 File Offset: 0x00004568
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922043, XrefRangeEnd = 922047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Pack(out Il2CppStructArray<uint> vals)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ProbeCellIndices.IndexMetaData.NativeMethodInfoPtr_Pack_Internal_Void_byref_Il2CppStructArray_1_UInt32_0, ref this, (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					vals = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
				}
			}

			// Token: 0x060000F6 RID: 246 RVA: 0x000063CC File Offset: 0x000045CC
			// Note: this type is marked as 'beforefieldinit'.
			static IndexMetaData()
			{
				Il2CppClassPointerStore<ProbeCellIndices.IndexMetaData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeCellIndices>.NativeClassPtr, "IndexMetaData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeCellIndices.IndexMetaData>.NativeClassPtr);
				ProbeCellIndices.IndexMetaData.NativeFieldInfoPtr_minLocalIdx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices.IndexMetaData>.NativeClassPtr, "minLocalIdx");
				ProbeCellIndices.IndexMetaData.NativeFieldInfoPtr_maxLocalIdx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices.IndexMetaData>.NativeClassPtr, "maxLocalIdx");
				ProbeCellIndices.IndexMetaData.NativeFieldInfoPtr_firstChunkIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices.IndexMetaData>.NativeClassPtr, "firstChunkIndex");
				ProbeCellIndices.IndexMetaData.NativeFieldInfoPtr_minSubdiv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeCellIndices.IndexMetaData>.NativeClassPtr, "minSubdiv");
				ProbeCellIndices.IndexMetaData.NativeMethodInfoPtr_Pack_Internal_Void_byref_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeCellIndices.IndexMetaData>.NativeClassPtr, 100663384);
			}

			// Token: 0x060000F7 RID: 247 RVA: 0x0000645B File Offset: 0x0000465B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeCellIndices.IndexMetaData>.NativeClassPtr, ref this));
			}

			// Token: 0x040000B7 RID: 183
			private static readonly IntPtr NativeFieldInfoPtr_minLocalIdx;

			// Token: 0x040000B8 RID: 184
			private static readonly IntPtr NativeFieldInfoPtr_maxLocalIdx;

			// Token: 0x040000B9 RID: 185
			private static readonly IntPtr NativeFieldInfoPtr_firstChunkIndex;

			// Token: 0x040000BA RID: 186
			private static readonly IntPtr NativeFieldInfoPtr_minSubdiv;

			// Token: 0x040000BB RID: 187
			private static readonly IntPtr NativeMethodInfoPtr_Pack_Internal_Void_byref_Il2CppStructArray_1_UInt32_0;

			// Token: 0x040000BC RID: 188
			[FieldOffset(0)]
			public Vector3Int minLocalIdx;

			// Token: 0x040000BD RID: 189
			[FieldOffset(12)]
			public Vector3Int maxLocalIdx;

			// Token: 0x040000BE RID: 190
			[FieldOffset(24)]
			public int firstChunkIndex;

			// Token: 0x040000BF RID: 191
			[FieldOffset(28)]
			public int minSubdiv;
		}
	}
}
