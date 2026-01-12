using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200016F RID: 367
	public static class TcpValidationHelpers : Object
	{
		// Token: 0x06001525 RID: 5413 RVA: 0x0006DB2C File Offset: 0x0006BD2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588898, RefRangeEnd = 588899, XrefRangeStart = 588898, XrefRangeEnd = 588898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ValidatePortNumber(int port)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref port;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TcpValidationHelpers.NativeMethodInfoPtr_ValidatePortNumber_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x0006DB7F File Offset: 0x0006BD7F
		// Note: this type is marked as 'beforefieldinit'.
		static TcpValidationHelpers()
		{
			Il2CppClassPointerStore<TcpValidationHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "TcpValidationHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TcpValidationHelpers>.NativeClassPtr);
			TcpValidationHelpers.NativeMethodInfoPtr_ValidatePortNumber_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TcpValidationHelpers>.NativeClassPtr, 100666065);
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0000257C File Offset: 0x0000077C
		public TcpValidationHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001130 RID: 4400
		private static readonly IntPtr NativeMethodInfoPtr_ValidatePortNumber_Public_Static_Boolean_Int32_0;
	}
}
