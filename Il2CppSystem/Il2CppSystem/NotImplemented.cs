using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000B2 RID: 178
	public static class NotImplemented : Object
	{
		// Token: 0x06000721 RID: 1825 RVA: 0x00025CFC File Offset: 0x00023EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567281, XrefRangeEnd = 567285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception ByDesignWithMessage(string message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotImplemented.NativeMethodInfoPtr_ByDesignWithMessage_Internal_Static_Exception_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00025D5A File Offset: 0x00023F5A
		// Note: this type is marked as 'beforefieldinit'.
		static NotImplemented()
		{
			Il2CppClassPointerStore<NotImplemented>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "NotImplemented");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotImplemented>.NativeClassPtr);
			NotImplemented.NativeMethodInfoPtr_ByDesignWithMessage_Internal_Static_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotImplemented>.NativeClassPtr, 100664170);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0000257C File Offset: 0x0000077C
		public NotImplemented(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeMethodInfoPtr_ByDesignWithMessage_Internal_Static_Exception_String_0;
	}
}
