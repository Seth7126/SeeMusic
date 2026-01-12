using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random.Detail
{
	// Token: 0x0200023A RID: 570
	public class BufferedAnyRangeGeneratorBase : Object
	{
		// Token: 0x06000FF9 RID: 4089 RVA: 0x00064D74 File Offset: 0x00062F74
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 986952, RefRangeEnd = 986970, XrefRangeStart = 986942, XrefRangeEnd = 986952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BufferedAnyRangeGeneratorBase(IRandom random, ulong rangeMax, ulong bitMask)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeMax;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedAnyRangeGeneratorBase.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00064DFC File Offset: 0x00062FFC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 986975, RefRangeEnd = 986988, XrefRangeStart = 986970, XrefRangeEnd = 986975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedAnyRangeGeneratorBase.NativeMethodInfoPtr_Next32_Protected_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x00064E4C File Offset: 0x0006304C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 986993, RefRangeEnd = 986997, XrefRangeStart = 986988, XrefRangeEnd = 986993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedAnyRangeGeneratorBase.NativeMethodInfoPtr_Next64_Protected_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00064E9C File Offset: 0x0006309C
		// Note: this type is marked as 'beforefieldinit'.
		static BufferedAnyRangeGeneratorBase()
		{
			Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random.Detail", "BufferedAnyRangeGeneratorBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr);
			BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr, "_random");
			BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__rangeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr, "_rangeMax");
			BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__bitCountPerGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr, "_bitCountPerGroup");
			BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__excessBitsPer64Bits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr, "_excessBitsPer64Bits");
			BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__bitMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr, "_bitMask");
			BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__bits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr, "_bits");
			BufferedAnyRangeGeneratorBase.NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr, 100665625);
			BufferedAnyRangeGeneratorBase.NativeMethodInfoPtr_Next32_Protected_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr, 100665626);
			BufferedAnyRangeGeneratorBase.NativeMethodInfoPtr_Next64_Protected_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedAnyRangeGeneratorBase>.NativeClassPtr, 100665627);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00002F24 File Offset: 0x00001124
		public BufferedAnyRangeGeneratorBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x00064F80 File Offset: 0x00063180
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x00064FB4 File Offset: 0x000631B4
		public unsafe IRandom _random
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__random);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x00064FDC File Offset: 0x000631DC
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x00065004 File Offset: 0x00063204
		public unsafe ulong _rangeMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__rangeMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__rangeMax)) = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x00065028 File Offset: 0x00063228
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x00065050 File Offset: 0x00063250
		public unsafe int _bitCountPerGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__bitCountPerGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__bitCountPerGroup)) = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x00065074 File Offset: 0x00063274
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x0006509C File Offset: 0x0006329C
		public unsafe int _excessBitsPer64Bits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__excessBitsPer64Bits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__excessBitsPer64Bits)) = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x000650C0 File Offset: 0x000632C0
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x000650E8 File Offset: 0x000632E8
		public unsafe ulong _bitMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__bitMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__bitMask)) = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x0006510C File Offset: 0x0006330C
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x00065134 File Offset: 0x00063334
		public unsafe ulong _bits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__bits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedAnyRangeGeneratorBase.NativeFieldInfoPtr__bits)) = value;
			}
		}

		// Token: 0x04000BE9 RID: 3049
		private static readonly IntPtr NativeFieldInfoPtr__random;

		// Token: 0x04000BEA RID: 3050
		private static readonly IntPtr NativeFieldInfoPtr__rangeMax;

		// Token: 0x04000BEB RID: 3051
		private static readonly IntPtr NativeFieldInfoPtr__bitCountPerGroup;

		// Token: 0x04000BEC RID: 3052
		private static readonly IntPtr NativeFieldInfoPtr__excessBitsPer64Bits;

		// Token: 0x04000BED RID: 3053
		private static readonly IntPtr NativeFieldInfoPtr__bitMask;

		// Token: 0x04000BEE RID: 3054
		private static readonly IntPtr NativeFieldInfoPtr__bits;

		// Token: 0x04000BEF RID: 3055
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_UInt64_UInt64_0;

		// Token: 0x04000BF0 RID: 3056
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Protected_UInt64_0;

		// Token: 0x04000BF1 RID: 3057
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Protected_UInt64_0;
	}
}
