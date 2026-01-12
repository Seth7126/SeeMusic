using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000B7 RID: 183
	public class NullReceiptException : ReceiptParserException
	{
		// Token: 0x0600071D RID: 1821 RVA: 0x00021858 File Offset: 0x0001FA58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullReceiptException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullReceiptException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullReceiptException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x000218A3 File Offset: 0x0001FAA3
		// Note: this type is marked as 'beforefieldinit'.
		static NullReceiptException()
		{
			Il2CppClassPointerStore<NullReceiptException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "NullReceiptException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullReceiptException>.NativeClassPtr);
			NullReceiptException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullReceiptException>.NativeClassPtr, 100663963);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x000217C8 File Offset: 0x0001F9C8
		public NullReceiptException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
