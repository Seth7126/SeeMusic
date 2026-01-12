using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003AB RID: 939
	public class HMACRIPEMD160 : KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique
	{
		// Token: 0x06002D93 RID: 11667 RVA: 0x00102B40 File Offset: 0x00100D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312747, XrefRangeEnd = 1312764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HMACRIPEMD160()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HMACRIPEMD160>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HMACRIPEMD160.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x00102B8C File Offset: 0x00100D8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312764, XrefRangeEnd = 1312780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HMACRIPEMD160(Il2CppStructArray<byte> key)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HMACRIPEMD160>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HMACRIPEMD160.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x00102BF0 File Offset: 0x00100DF0
		// Note: this type is marked as 'beforefieldinit'.
		static HMACRIPEMD160()
		{
			Il2CppClassPointerStore<HMACRIPEMD160>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "HMACRIPEMD160");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HMACRIPEMD160>.NativeClassPtr);
			HMACRIPEMD160.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HMACRIPEMD160>.NativeClassPtr, 100669770);
			HMACRIPEMD160.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HMACRIPEMD160>.NativeClassPtr, 100669771);
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x00102B34 File Offset: 0x00100D34
		public HMACRIPEMD160(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400283B RID: 10299
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400283C RID: 10300
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;
	}
}
