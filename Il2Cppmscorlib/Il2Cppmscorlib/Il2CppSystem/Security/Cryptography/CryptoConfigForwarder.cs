using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003DF RID: 991
	public static class CryptoConfigForwarder : Object
	{
		// Token: 0x06003067 RID: 12391 RVA: 0x0011041C File Offset: 0x0010E61C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1315694, RefRangeEnd = 1315695, XrefRangeStart = 1315690, XrefRangeEnd = 1315694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateFromName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptoConfigForwarder.NativeMethodInfoPtr_CreateFromName_Internal_Static_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003068 RID: 12392 RVA: 0x0011047A File Offset: 0x0010E67A
		// Note: this type is marked as 'beforefieldinit'.
		static CryptoConfigForwarder()
		{
			Il2CppClassPointerStore<CryptoConfigForwarder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "CryptoConfigForwarder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptoConfigForwarder>.NativeClassPtr);
			CryptoConfigForwarder.NativeMethodInfoPtr_CreateFromName_Internal_Static_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptoConfigForwarder>.NativeClassPtr, 100670105);
		}

		// Token: 0x06003069 RID: 12393 RVA: 0x0000215C File Offset: 0x0000035C
		public CryptoConfigForwarder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002A15 RID: 10773
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromName_Internal_Static_Object_String_0;
	}
}
