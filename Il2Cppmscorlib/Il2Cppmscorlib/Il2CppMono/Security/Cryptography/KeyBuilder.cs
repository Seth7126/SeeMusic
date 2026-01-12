using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Security.Cryptography;

namespace Il2CppMono.Security.Cryptography
{
	// Token: 0x02000065 RID: 101
	public sealed class KeyBuilder : Object
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0001364C File Offset: 0x0001184C
		public unsafe static RandomNumberGenerator Rng
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1189565, RefRangeEnd = 1189568, XrefRangeStart = 1189558, XrefRangeEnd = 1189565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyBuilder.NativeMethodInfoPtr_get_Rng_Private_Static_get_RandomNumberGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomNumberGenerator>(intPtr3) : null;
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00013694 File Offset: 0x00011894
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1189572, RefRangeEnd = 1189578, XrefRangeStart = 1189568, XrefRangeEnd = 1189572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> Key(int size)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyBuilder.NativeMethodInfoPtr_Key_Public_Static_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000136F0 File Offset: 0x000118F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1189582, RefRangeEnd = 1189583, XrefRangeStart = 1189578, XrefRangeEnd = 1189582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> IV(int size)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyBuilder.NativeMethodInfoPtr_IV_Public_Static_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0001374C File Offset: 0x0001194C
		// Note: this type is marked as 'beforefieldinit'.
		static KeyBuilder()
		{
			Il2CppClassPointerStore<KeyBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Security.Cryptography", "KeyBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyBuilder>.NativeClassPtr);
			KeyBuilder.NativeFieldInfoPtr_rng = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyBuilder>.NativeClassPtr, "rng");
			KeyBuilder.NativeMethodInfoPtr_get_Rng_Private_Static_get_RandomNumberGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyBuilder>.NativeClassPtr, 100663643);
			KeyBuilder.NativeMethodInfoPtr_Key_Public_Static_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyBuilder>.NativeClassPtr, 100663644);
			KeyBuilder.NativeMethodInfoPtr_IV_Public_Static_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyBuilder>.NativeClassPtr, 100663645);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000215C File Offset: 0x0000035C
		public KeyBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000347 RID: 839 RVA: 0x000137CC File Offset: 0x000119CC
		// (set) Token: 0x06000348 RID: 840 RVA: 0x000137F7 File Offset: 0x000119F7
		public unsafe static RandomNumberGenerator rng
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KeyBuilder.NativeFieldInfoPtr_rng, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomNumberGenerator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KeyBuilder.NativeFieldInfoPtr_rng, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeFieldInfoPtr_rng;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr_get_Rng_Private_Static_get_RandomNumberGenerator_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_Key_Public_Static_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_IV_Public_Static_Il2CppStructArray_1_Byte_Int32_0;
	}
}
