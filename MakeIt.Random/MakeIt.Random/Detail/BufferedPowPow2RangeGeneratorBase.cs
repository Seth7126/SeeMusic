using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random.Detail
{
	// Token: 0x0200023C RID: 572
	public class BufferedPowPow2RangeGeneratorBase : Object
	{
		// Token: 0x06001019 RID: 4121 RVA: 0x000654DC File Offset: 0x000636DC
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 987043, RefRangeEnd = 987078, XrefRangeStart = 987041, XrefRangeEnd = 987043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BufferedPowPow2RangeGeneratorBase(IRandom random, int bitCount, ulong bitMask)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedPowPow2RangeGeneratorBase.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x00065564 File Offset: 0x00063764
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 987081, RefRangeEnd = 987094, XrefRangeStart = 987078, XrefRangeEnd = 987081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedPowPow2RangeGeneratorBase.NativeMethodInfoPtr_Next32_Protected_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x000655B4 File Offset: 0x000637B4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 987097, RefRangeEnd = 987102, XrefRangeStart = 987094, XrefRangeEnd = 987097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedPowPow2RangeGeneratorBase.NativeMethodInfoPtr_Next64_Protected_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00065604 File Offset: 0x00063804
		// Note: this type is marked as 'beforefieldinit'.
		static BufferedPowPow2RangeGeneratorBase()
		{
			Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random.Detail", "BufferedPowPow2RangeGeneratorBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr);
			BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr, "_random");
			BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__bitCountPerGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr, "_bitCountPerGroup");
			BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__bitMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr, "_bitMask");
			BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__bits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr, "_bits");
			BufferedPowPow2RangeGeneratorBase.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr, 100665631);
			BufferedPowPow2RangeGeneratorBase.NativeMethodInfoPtr_Next32_Protected_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr, 100665632);
			BufferedPowPow2RangeGeneratorBase.NativeMethodInfoPtr_Next64_Protected_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedPowPow2RangeGeneratorBase>.NativeClassPtr, 100665633);
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x00002F24 File Offset: 0x00001124
		public BufferedPowPow2RangeGeneratorBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x000656C0 File Offset: 0x000638C0
		// (set) Token: 0x0600101F RID: 4127 RVA: 0x000656F4 File Offset: 0x000638F4
		public unsafe IRandom _random
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__random);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x0006571C File Offset: 0x0006391C
		// (set) Token: 0x06001021 RID: 4129 RVA: 0x00065744 File Offset: 0x00063944
		public unsafe int _bitCountPerGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__bitCountPerGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__bitCountPerGroup)) = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06001022 RID: 4130 RVA: 0x00065768 File Offset: 0x00063968
		// (set) Token: 0x06001023 RID: 4131 RVA: 0x00065790 File Offset: 0x00063990
		public unsafe ulong _bitMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__bitMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__bitMask)) = value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x000657B4 File Offset: 0x000639B4
		// (set) Token: 0x06001025 RID: 4133 RVA: 0x000657DC File Offset: 0x000639DC
		public unsafe ulong _bits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__bits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedPowPow2RangeGeneratorBase.NativeFieldInfoPtr__bits)) = value;
			}
		}

		// Token: 0x04000BFA RID: 3066
		private static readonly IntPtr NativeFieldInfoPtr__random;

		// Token: 0x04000BFB RID: 3067
		private static readonly IntPtr NativeFieldInfoPtr__bitCountPerGroup;

		// Token: 0x04000BFC RID: 3068
		private static readonly IntPtr NativeFieldInfoPtr__bitMask;

		// Token: 0x04000BFD RID: 3069
		private static readonly IntPtr NativeFieldInfoPtr__bits;

		// Token: 0x04000BFE RID: 3070
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

		// Token: 0x04000BFF RID: 3071
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Protected_UInt64_0;

		// Token: 0x04000C00 RID: 3072
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Protected_UInt64_0;
	}
}
