using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003AA RID: 938
	public class HMACMD5 : KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique
	{
		// Token: 0x06002D8F RID: 11663 RVA: 0x00102A2C File Offset: 0x00100C2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1312728, RefRangeEnd = 1312729, XrefRangeStart = 1312711, XrefRangeEnd = 1312728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HMACMD5()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HMACMD5>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HMACMD5.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x00102A78 File Offset: 0x00100C78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1312745, RefRangeEnd = 1312747, XrefRangeStart = 1312729, XrefRangeEnd = 1312745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HMACMD5(Il2CppStructArray<byte> key)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HMACMD5>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HMACMD5.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x00102ADC File Offset: 0x00100CDC
		// Note: this type is marked as 'beforefieldinit'.
		static HMACMD5()
		{
			Il2CppClassPointerStore<HMACMD5>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "HMACMD5");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HMACMD5>.NativeClassPtr);
			HMACMD5.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HMACMD5>.NativeClassPtr, 100669768);
			HMACMD5.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HMACMD5>.NativeClassPtr, 100669769);
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x00102B34 File Offset: 0x00100D34
		public HMACMD5(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002839 RID: 10297
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400283A RID: 10298
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;
	}
}
