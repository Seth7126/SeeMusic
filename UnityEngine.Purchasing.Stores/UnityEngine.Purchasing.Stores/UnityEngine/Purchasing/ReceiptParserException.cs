using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000B4 RID: 180
	public class ReceiptParserException : Exception
	{
		// Token: 0x06000713 RID: 1811 RVA: 0x00021630 File Offset: 0x0001F830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069039, XrefRangeEnd = 1069043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReceiptParserException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReceiptParserException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReceiptParserException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0002167C File Offset: 0x0001F87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069043, XrefRangeEnd = 1069047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReceiptParserException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReceiptParserException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReceiptParserException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000216E0 File Offset: 0x0001F8E0
		// Note: this type is marked as 'beforefieldinit'.
		static ReceiptParserException()
		{
			Il2CppClassPointerStore<ReceiptParserException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ReceiptParserException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReceiptParserException>.NativeClassPtr);
			ReceiptParserException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReceiptParserException>.NativeClassPtr, 100663959);
			ReceiptParserException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReceiptParserException>.NativeClassPtr, 100663960);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00021738 File Offset: 0x0001F938
		public ReceiptParserException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
