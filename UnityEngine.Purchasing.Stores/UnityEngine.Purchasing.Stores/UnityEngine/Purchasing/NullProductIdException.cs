using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000B6 RID: 182
	public class NullProductIdException : ReceiptParserException
	{
		// Token: 0x0600071A RID: 1818 RVA: 0x000217D4 File Offset: 0x0001F9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullProductIdException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullProductIdException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullProductIdException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0002181F File Offset: 0x0001FA1F
		// Note: this type is marked as 'beforefieldinit'.
		static NullProductIdException()
		{
			Il2CppClassPointerStore<NullProductIdException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "NullProductIdException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullProductIdException>.NativeClassPtr);
			NullProductIdException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullProductIdException>.NativeClassPtr, 100663962);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x000217C8 File Offset: 0x0001F9C8
		public NullProductIdException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
