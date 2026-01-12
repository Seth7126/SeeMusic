using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMono
{
	// Token: 0x02000031 RID: 49
	public class ISystemDependencyProvider : Il2CppObjectBase
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000068C4 File Offset: 0x00004AC4
		public unsafe virtual ISystemCertificateProvider CertificateProvider
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISystemDependencyProvider.NativeMethodInfoPtr_get_CertificateProvider_Public_Abstract_Virtual_New_get_ISystemCertificateProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISystemCertificateProvider>(intPtr3) : null;
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00006925 File Offset: 0x00004B25
		// Note: this type is marked as 'beforefieldinit'.
		static ISystemDependencyProvider()
		{
			Il2CppClassPointerStore<ISystemDependencyProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "ISystemDependencyProvider");
			ISystemDependencyProvider.NativeMethodInfoPtr_get_CertificateProvider_Public_Abstract_Virtual_New_get_ISystemCertificateProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISystemDependencyProvider>.NativeClassPtr, 100663394);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000068BA File Offset: 0x00004ABA
		public ISystemDependencyProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateProvider_Public_Abstract_Virtual_New_get_ISystemCertificateProvider_0;
	}
}
