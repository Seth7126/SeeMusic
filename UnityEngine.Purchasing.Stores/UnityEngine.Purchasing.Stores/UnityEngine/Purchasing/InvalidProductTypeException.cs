using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000B5 RID: 181
	public class InvalidProductTypeException : ReceiptParserException
	{
		// Token: 0x06000717 RID: 1815 RVA: 0x00021744 File Offset: 0x0001F944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InvalidProductTypeException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InvalidProductTypeException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InvalidProductTypeException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0002178F File Offset: 0x0001F98F
		// Note: this type is marked as 'beforefieldinit'.
		static InvalidProductTypeException()
		{
			Il2CppClassPointerStore<InvalidProductTypeException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "InvalidProductTypeException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InvalidProductTypeException>.NativeClassPtr);
			InvalidProductTypeException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InvalidProductTypeException>.NativeClassPtr, 100663961);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x000217C8 File Offset: 0x0001F9C8
		public InvalidProductTypeException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
