using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Security
{
	// Token: 0x02000004 RID: 4
	public class IAPSecurityException : Exception
	{
		// Token: 0x06000022 RID: 34 RVA: 0x00002801 File Offset: 0x00000A01
		// Note: this type is marked as 'beforefieldinit'.
		static IAPSecurityException()
		{
			Il2CppClassPointerStore<IAPSecurityException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.SecurityCore.dll", "UnityEngine.Purchasing.Security", "IAPSecurityException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPSecurityException>.NativeClassPtr);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002826 File Offset: 0x00000A26
		public IAPSecurityException(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
