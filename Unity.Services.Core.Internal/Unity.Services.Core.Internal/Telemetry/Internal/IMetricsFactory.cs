using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000007 RID: 7
	public class IMetricsFactory : Il2CppObjectBase
	{
		// Token: 0x06000012 RID: 18 RVA: 0x0000250C File Offset: 0x0000070C
		[CallerCount(0)]
		public unsafe virtual IMetrics Create(string packageName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMetricsFactory.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_IMetrics_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMetrics>(intPtr3) : null;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002584 File Offset: 0x00000784
		// Note: this type is marked as 'beforefieldinit'.
		static IMetricsFactory()
		{
			Il2CppClassPointerStore<IMetricsFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Telemetry.Internal", "IMetricsFactory");
			IMetricsFactory.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_IMetrics_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMetricsFactory>.NativeClassPtr, 100663304);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000206B File Offset: 0x0000026B
		public IMetricsFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_IMetrics_String_0;
	}
}
