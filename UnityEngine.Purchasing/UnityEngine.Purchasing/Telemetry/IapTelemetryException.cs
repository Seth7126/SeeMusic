using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x0200003C RID: 60
	public class IapTelemetryException : Exception
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x0000AEBC File Offset: 0x000090BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1159243, RefRangeEnd = 1159245, XrefRangeStart = 1159239, XrefRangeEnd = 1159243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IapTelemetryException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IapTelemetryException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IapTelemetryException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000AF1E File Offset: 0x0000911E
		// Note: this type is marked as 'beforefieldinit'.
		static IapTelemetryException()
		{
			Il2CppClassPointerStore<IapTelemetryException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "IapTelemetryException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IapTelemetryException>.NativeClassPtr);
			IapTelemetryException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapTelemetryException>.NativeClassPtr, 100663503);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000AF57 File Offset: 0x00009157
		public IapTelemetryException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
