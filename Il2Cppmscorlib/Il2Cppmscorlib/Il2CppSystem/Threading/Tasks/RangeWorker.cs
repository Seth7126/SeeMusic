using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002D9 RID: 729
	public sealed class RangeWorker : ValueType
	{
		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06002374 RID: 9076 RVA: 0x000CBB2C File Offset: 0x000C9D2C
		public unsafe bool IsInitialized
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 683308, RefRangeEnd = 683324, XrefRangeStart = 683308, XrefRangeEnd = 683324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RangeWorker.NativeMethodInfoPtr_get_IsInitialized_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x000CBB84 File Offset: 0x000C9D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297947, XrefRangeEnd = 1297948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RangeWorker(Il2CppReferenceArray<IndexRange> ranges, int nInitialRange, long nStep, bool use32BitCurrentIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ranges);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nInitialRange;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nStep;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref use32BitCurrentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RangeWorker.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_IndexRange_Int32_Int64_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x000CBC24 File Offset: 0x000C9E24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297964, RefRangeEnd = 1297965, XrefRangeStart = 1297948, XrefRangeEnd = 1297964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FindNewWork(out long nFromInclusiveLocal, out long nToExclusiveLocal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &nFromInclusiveLocal;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nToExclusiveLocal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RangeWorker.NativeMethodInfoPtr_FindNewWork_Internal_Boolean_byref_Int64_byref_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x000CBCA0 File Offset: 0x000C9EA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1297966, RefRangeEnd = 1297968, XrefRangeStart = 1297965, XrefRangeEnd = 1297966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FindNewWork32(out int nFromInclusiveLocal32, out int nToExclusiveLocal32)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &nFromInclusiveLocal32;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nToExclusiveLocal32;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RangeWorker.NativeMethodInfoPtr_FindNewWork32_Internal_Boolean_byref_Int32_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000CBD1C File Offset: 0x000C9F1C
		// Note: this type is marked as 'beforefieldinit'.
		static RangeWorker()
		{
			Il2CppClassPointerStore<RangeWorker>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "RangeWorker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr);
			RangeWorker.NativeFieldInfoPtr__indexRanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, "_indexRanges");
			RangeWorker.NativeFieldInfoPtr__nCurrentIndexRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, "_nCurrentIndexRange");
			RangeWorker.NativeFieldInfoPtr__nStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, "_nStep");
			RangeWorker.NativeFieldInfoPtr__nIncrementValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, "_nIncrementValue");
			RangeWorker.NativeFieldInfoPtr__nMaxIncrementValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, "_nMaxIncrementValue");
			RangeWorker.NativeFieldInfoPtr__use32BitCurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, "_use32BitCurrentIndex");
			RangeWorker.NativeMethodInfoPtr_get_IsInitialized_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, 100668490);
			RangeWorker.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_IndexRange_Int32_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, 100668491);
			RangeWorker.NativeMethodInfoPtr_FindNewWork_Internal_Boolean_byref_Int64_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, 100668492);
			RangeWorker.NativeMethodInfoPtr_FindNewWork32_Internal_Boolean_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr, 100668493);
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x00007B0B File Offset: 0x00005D0B
		public RangeWorker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x000CBE14 File Offset: 0x000CA014
		public RangeWorker()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RangeWorker>.NativeClassPtr))
		{
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x000CBE28 File Offset: 0x000CA028
		// (set) Token: 0x0600237C RID: 9084 RVA: 0x000CBE5C File Offset: 0x000CA05C
		public unsafe Il2CppReferenceArray<IndexRange> _indexRanges
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__indexRanges);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IndexRange>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__indexRanges), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x0600237D RID: 9085 RVA: 0x000CBE84 File Offset: 0x000CA084
		// (set) Token: 0x0600237E RID: 9086 RVA: 0x000CBEAC File Offset: 0x000CA0AC
		public unsafe int _nCurrentIndexRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__nCurrentIndexRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__nCurrentIndexRange)) = value;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x0600237F RID: 9087 RVA: 0x000CBED0 File Offset: 0x000CA0D0
		// (set) Token: 0x06002380 RID: 9088 RVA: 0x000CBEF8 File Offset: 0x000CA0F8
		public unsafe long _nStep
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__nStep);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__nStep)) = value;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002381 RID: 9089 RVA: 0x000CBF1C File Offset: 0x000CA11C
		// (set) Token: 0x06002382 RID: 9090 RVA: 0x000CBF44 File Offset: 0x000CA144
		public unsafe long _nIncrementValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__nIncrementValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__nIncrementValue)) = value;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002383 RID: 9091 RVA: 0x000CBF68 File Offset: 0x000CA168
		// (set) Token: 0x06002384 RID: 9092 RVA: 0x000CBF90 File Offset: 0x000CA190
		public unsafe long _nMaxIncrementValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__nMaxIncrementValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__nMaxIncrementValue)) = value;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002385 RID: 9093 RVA: 0x000CBFB4 File Offset: 0x000CA1B4
		// (set) Token: 0x06002386 RID: 9094 RVA: 0x000CBFDC File Offset: 0x000CA1DC
		public unsafe bool _use32BitCurrentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__use32BitCurrentIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangeWorker.NativeFieldInfoPtr__use32BitCurrentIndex)) = value;
			}
		}

		// Token: 0x040020CB RID: 8395
		private static readonly IntPtr NativeFieldInfoPtr__indexRanges;

		// Token: 0x040020CC RID: 8396
		private static readonly IntPtr NativeFieldInfoPtr__nCurrentIndexRange;

		// Token: 0x040020CD RID: 8397
		private static readonly IntPtr NativeFieldInfoPtr__nStep;

		// Token: 0x040020CE RID: 8398
		private static readonly IntPtr NativeFieldInfoPtr__nIncrementValue;

		// Token: 0x040020CF RID: 8399
		private static readonly IntPtr NativeFieldInfoPtr__nMaxIncrementValue;

		// Token: 0x040020D0 RID: 8400
		private static readonly IntPtr NativeFieldInfoPtr__use32BitCurrentIndex;

		// Token: 0x040020D1 RID: 8401
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInitialized_Internal_get_Boolean_0;

		// Token: 0x040020D2 RID: 8402
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_IndexRange_Int32_Int64_Boolean_0;

		// Token: 0x040020D3 RID: 8403
		private static readonly IntPtr NativeMethodInfoPtr_FindNewWork_Internal_Boolean_byref_Int64_byref_Int64_0;

		// Token: 0x040020D4 RID: 8404
		private static readonly IntPtr NativeMethodInfoPtr_FindNewWork32_Internal_Boolean_byref_Int32_byref_Int32_0;
	}
}
