using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000030 RID: 48
	public class IInitializablePackage : Il2CppObjectBase
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x000063DC File Offset: 0x000045DC
		[CallerCount(0)]
		public unsafe virtual Task Initialize(CoreRegistry registry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInitializablePackage.NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Task_CoreRegistry_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006454 File Offset: 0x00004654
		// Note: this type is marked as 'beforefieldinit'.
		static IInitializablePackage()
		{
			Il2CppClassPointerStore<IInitializablePackage>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "IInitializablePackage");
			IInitializablePackage.NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Task_CoreRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInitializablePackage>.NativeClassPtr, 100663386);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000206B File Offset: 0x0000026B
		public IInitializablePackage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Task_CoreRegistry_0;
	}
}
