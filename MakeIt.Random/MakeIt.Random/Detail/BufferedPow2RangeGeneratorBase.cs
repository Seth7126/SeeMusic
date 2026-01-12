using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random.Detail
{
	// Token: 0x0200023B RID: 571
	public class BufferedPow2RangeGeneratorBase : Object
	{
		// Token: 0x0600100A RID: 4106 RVA: 0x00065158 File Offset: 0x00063358
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 986999, RefRangeEnd = 987017, XrefRangeStart = 986997, XrefRangeEnd = 986999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BufferedPow2RangeGeneratorBase(IRandom random, int bitCount, ulong bitMask)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedPow2RangeGeneratorBase.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x000651E0 File Offset: 0x000633E0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 987020, RefRangeEnd = 987033, XrefRangeStart = 987017, XrefRangeEnd = 987020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedPow2RangeGeneratorBase.NativeMethodInfoPtr_Next32_Protected_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x00065230 File Offset: 0x00063430
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 987036, RefRangeEnd = 987041, XrefRangeStart = 987033, XrefRangeEnd = 987036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedPow2RangeGeneratorBase.NativeMethodInfoPtr_Next64_Protected_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x00065280 File Offset: 0x00063480
		// Note: this type is marked as 'beforefieldinit'.
		static BufferedPow2RangeGeneratorBase()
		{
			Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random.Detail", "BufferedPow2RangeGeneratorBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr);
			BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr, "_random");
			BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__bitCountPerGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr, "_bitCountPerGroup");
			BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__excessBitsPer64Bits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr, "_excessBitsPer64Bits");
			BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__bitMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr, "_bitMask");
			BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__bits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr, "_bits");
			BufferedPow2RangeGeneratorBase.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr, 100665628);
			BufferedPow2RangeGeneratorBase.NativeMethodInfoPtr_Next32_Protected_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr, 100665629);
			BufferedPow2RangeGeneratorBase.NativeMethodInfoPtr_Next64_Protected_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedPow2RangeGeneratorBase>.NativeClassPtr, 100665630);
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00002F24 File Offset: 0x00001124
		public BufferedPow2RangeGeneratorBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x00065350 File Offset: 0x00063550
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x00065384 File Offset: 0x00063584
		public unsafe IRandom _random
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__random);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x000653AC File Offset: 0x000635AC
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x000653D4 File Offset: 0x000635D4
		public unsafe int _bitCountPerGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__bitCountPerGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__bitCountPerGroup)) = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x000653F8 File Offset: 0x000635F8
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x00065420 File Offset: 0x00063620
		public unsafe int _excessBitsPer64Bits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__excessBitsPer64Bits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__excessBitsPer64Bits)) = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x00065444 File Offset: 0x00063644
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x0006546C File Offset: 0x0006366C
		public unsafe ulong _bitMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__bitMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__bitMask)) = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x00065490 File Offset: 0x00063690
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x000654B8 File Offset: 0x000636B8
		public unsafe ulong _bits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__bits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPow2RangeGeneratorBase.NativeFieldInfoPtr__bits)) = value;
			}
		}

		// Token: 0x04000BF2 RID: 3058
		private static readonly IntPtr NativeFieldInfoPtr__random;

		// Token: 0x04000BF3 RID: 3059
		private static readonly IntPtr NativeFieldInfoPtr__bitCountPerGroup;

		// Token: 0x04000BF4 RID: 3060
		private static readonly IntPtr NativeFieldInfoPtr__excessBitsPer64Bits;

		// Token: 0x04000BF5 RID: 3061
		private static readonly IntPtr NativeFieldInfoPtr__bitMask;

		// Token: 0x04000BF6 RID: 3062
		private static readonly IntPtr NativeFieldInfoPtr__bits;

		// Token: 0x04000BF7 RID: 3063
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

		// Token: 0x04000BF8 RID: 3064
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Protected_UInt64_0;

		// Token: 0x04000BF9 RID: 3065
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Protected_UInt64_0;
	}
}
