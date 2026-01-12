using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random.Detail
{
	// Token: 0x0200023E RID: 574
	public static class DeBruijnLookup : Object
	{
		// Token: 0x0600102F RID: 4143 RVA: 0x00065A40 File Offset: 0x00063C40
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 987113, RefRangeEnd = 987117, XrefRangeStart = 987113, XrefRangeEnd = 987113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetBitMaskForRangeMax(byte rangeMax)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeBruijnLookup.NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt32_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00065A94 File Offset: 0x00063C94
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 987120, RefRangeEnd = 987124, XrefRangeStart = 987117, XrefRangeEnd = 987120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetBitMaskForRangeMax(int rangeMax)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeBruijnLookup.NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x00065AE8 File Offset: 0x00063CE8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 987131, RefRangeEnd = 987139, XrefRangeStart = 987124, XrefRangeEnd = 987131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetBitCountForRangeSize(int rangeSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rangeSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeBruijnLookup.NativeMethodInfoPtr_GetBitCountForRangeSize_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x00065B3C File Offset: 0x00063D3C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 987139, RefRangeEnd = 987143, XrefRangeStart = 987139, XrefRangeEnd = 987139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetBitMaskForRangeMax(uint rangeMax)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeBruijnLookup.NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x00065B90 File Offset: 0x00063D90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987143, XrefRangeEnd = 987147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetBitCountForRangeMax(uint rangeMax)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeBruijnLookup.NativeMethodInfoPtr_GetBitCountForRangeMax_Public_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x00065BE4 File Offset: 0x00063DE4
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 987151, RefRangeEnd = 987163, XrefRangeStart = 987147, XrefRangeEnd = 987151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetBitCountForBitMask(uint bitMask)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitMask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeBruijnLookup.NativeMethodInfoPtr_GetBitCountForBitMask_Public_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x00065C38 File Offset: 0x00063E38
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 987163, RefRangeEnd = 987167, XrefRangeStart = 987163, XrefRangeEnd = 987163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong GetBitMaskForRangeMax(ulong rangeMax)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rangeMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeBruijnLookup.NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x00065C8C File Offset: 0x00063E8C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 987172, RefRangeEnd = 987176, XrefRangeStart = 987167, XrefRangeEnd = 987172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetBitCountForBitMask(ulong bitMask)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitMask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeBruijnLookup.NativeMethodInfoPtr_GetBitCountForBitMask_Public_Static_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x00065CE0 File Offset: 0x00063EE0
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 987176, RefRangeEnd = 987192, XrefRangeStart = 987176, XrefRangeEnd = 987176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPowerOfTwo(byte rangeSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rangeSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeBruijnLookup.NativeMethodInfoPtr_IsPowerOfTwo_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x00065D34 File Offset: 0x00063F34
		// Note: this type is marked as 'beforefieldinit'.
		static DeBruijnLookup()
		{
			Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random.Detail", "DeBruijnLookup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr);
			DeBruijnLookup.NativeFieldInfoPtr_bitCountTable32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, "bitCountTable32");
			DeBruijnLookup.NativeFieldInfoPtr_bitCountTable64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, "bitCountTable64");
			DeBruijnLookup.NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, 100665637);
			DeBruijnLookup.NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, 100665638);
			DeBruijnLookup.NativeMethodInfoPtr_GetBitCountForRangeSize_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, 100665639);
			DeBruijnLookup.NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, 100665640);
			DeBruijnLookup.NativeMethodInfoPtr_GetBitCountForRangeMax_Public_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, 100665641);
			DeBruijnLookup.NativeMethodInfoPtr_GetBitCountForBitMask_Public_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, 100665642);
			DeBruijnLookup.NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, 100665643);
			DeBruijnLookup.NativeMethodInfoPtr_GetBitCountForBitMask_Public_Static_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, 100665644);
			DeBruijnLookup.NativeMethodInfoPtr_IsPowerOfTwo_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeBruijnLookup>.NativeClassPtr, 100665645);
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x00002F24 File Offset: 0x00001124
		public DeBruijnLookup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x00065E40 File Offset: 0x00064040
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x00065E6B File Offset: 0x0006406B
		public unsafe static Il2CppStructArray<byte> bitCountTable32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeBruijnLookup.NativeFieldInfoPtr_bitCountTable32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeBruijnLookup.NativeFieldInfoPtr_bitCountTable32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00065E80 File Offset: 0x00064080
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x00065EAB File Offset: 0x000640AB
		public unsafe static Il2CppStructArray<byte> bitCountTable64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeBruijnLookup.NativeFieldInfoPtr_bitCountTable64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeBruijnLookup.NativeFieldInfoPtr_bitCountTable64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C06 RID: 3078
		private static readonly IntPtr NativeFieldInfoPtr_bitCountTable32;

		// Token: 0x04000C07 RID: 3079
		private static readonly IntPtr NativeFieldInfoPtr_bitCountTable64;

		// Token: 0x04000C08 RID: 3080
		private static readonly IntPtr NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt32_Byte_0;

		// Token: 0x04000C09 RID: 3081
		private static readonly IntPtr NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt32_Int32_0;

		// Token: 0x04000C0A RID: 3082
		private static readonly IntPtr NativeMethodInfoPtr_GetBitCountForRangeSize_Public_Static_Int32_Int32_0;

		// Token: 0x04000C0B RID: 3083
		private static readonly IntPtr NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt32_UInt32_0;

		// Token: 0x04000C0C RID: 3084
		private static readonly IntPtr NativeMethodInfoPtr_GetBitCountForRangeMax_Public_Static_Int32_UInt32_0;

		// Token: 0x04000C0D RID: 3085
		private static readonly IntPtr NativeMethodInfoPtr_GetBitCountForBitMask_Public_Static_Int32_UInt32_0;

		// Token: 0x04000C0E RID: 3086
		private static readonly IntPtr NativeMethodInfoPtr_GetBitMaskForRangeMax_Public_Static_UInt64_UInt64_0;

		// Token: 0x04000C0F RID: 3087
		private static readonly IntPtr NativeMethodInfoPtr_GetBitCountForBitMask_Public_Static_Int32_UInt64_0;

		// Token: 0x04000C10 RID: 3088
		private static readonly IntPtr NativeMethodInfoPtr_IsPowerOfTwo_Public_Static_Boolean_Byte_0;
	}
}
