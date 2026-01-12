using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random.Detail
{
	// Token: 0x0200023D RID: 573
	public class BufferedBitGenerator : Object
	{
		// Token: 0x06001026 RID: 4134 RVA: 0x00065800 File Offset: 0x00063A00
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BufferedBitGenerator(IRandom random)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BufferedBitGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedBitGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x00065864 File Offset: 0x00063A64
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 987105, RefRangeEnd = 987109, XrefRangeStart = 987102, XrefRangeEnd = 987105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedBitGenerator.NativeMethodInfoPtr_Next32_Protected_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x000658B4 File Offset: 0x00063AB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 987112, RefRangeEnd = 987113, XrefRangeStart = 987109, XrefRangeEnd = 987112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferedBitGenerator.NativeMethodInfoPtr_Next64_Protected_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x00065904 File Offset: 0x00063B04
		// Note: this type is marked as 'beforefieldinit'.
		static BufferedBitGenerator()
		{
			Il2CppClassPointerStore<BufferedBitGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random.Detail", "BufferedBitGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedBitGenerator>.NativeClassPtr);
			BufferedBitGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedBitGenerator>.NativeClassPtr, "_random");
			BufferedBitGenerator.NativeFieldInfoPtr__bits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedBitGenerator>.NativeClassPtr, "_bits");
			BufferedBitGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedBitGenerator>.NativeClassPtr, 100665634);
			BufferedBitGenerator.NativeMethodInfoPtr_Next32_Protected_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedBitGenerator>.NativeClassPtr, 100665635);
			BufferedBitGenerator.NativeMethodInfoPtr_Next64_Protected_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferedBitGenerator>.NativeClassPtr, 100665636);
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x00002F24 File Offset: 0x00001124
		public BufferedBitGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x00065998 File Offset: 0x00063B98
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x000659CC File Offset: 0x00063BCC
		public unsafe IRandom _random
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedBitGenerator.NativeFieldInfoPtr__random);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedBitGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x000659F4 File Offset: 0x00063BF4
		// (set) Token: 0x0600102E RID: 4142 RVA: 0x00065A1C File Offset: 0x00063C1C
		public unsafe ulong _bits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedBitGenerator.NativeFieldInfoPtr__bits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BufferedBitGenerator.NativeFieldInfoPtr__bits)) = value;
			}
		}

		// Token: 0x04000C01 RID: 3073
		private static readonly IntPtr NativeFieldInfoPtr__random;

		// Token: 0x04000C02 RID: 3074
		private static readonly IntPtr NativeFieldInfoPtr__bits;

		// Token: 0x04000C03 RID: 3075
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

		// Token: 0x04000C04 RID: 3076
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Protected_UInt64_0;

		// Token: 0x04000C05 RID: 3077
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Protected_UInt64_0;
	}
}
