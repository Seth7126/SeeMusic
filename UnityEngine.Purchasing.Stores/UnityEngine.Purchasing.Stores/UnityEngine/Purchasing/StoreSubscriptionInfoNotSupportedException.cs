using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000B8 RID: 184
	public class StoreSubscriptionInfoNotSupportedException : ReceiptParserException
	{
		// Token: 0x06000720 RID: 1824 RVA: 0x000218DC File Offset: 0x0001FADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StoreSubscriptionInfoNotSupportedException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StoreSubscriptionInfoNotSupportedException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreSubscriptionInfoNotSupportedException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0002193E File Offset: 0x0001FB3E
		// Note: this type is marked as 'beforefieldinit'.
		static StoreSubscriptionInfoNotSupportedException()
		{
			Il2CppClassPointerStore<StoreSubscriptionInfoNotSupportedException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "StoreSubscriptionInfoNotSupportedException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StoreSubscriptionInfoNotSupportedException>.NativeClassPtr);
			StoreSubscriptionInfoNotSupportedException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreSubscriptionInfoNotSupportedException>.NativeClassPtr, 100663964);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x000217C8 File Offset: 0x0001F9C8
		public StoreSubscriptionInfoNotSupportedException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
