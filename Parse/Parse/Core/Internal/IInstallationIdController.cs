using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000125 RID: 293
	public class IInstallationIdController : Il2CppObjectBase
	{
		// Token: 0x06000AB5 RID: 2741 RVA: 0x00038064 File Offset: 0x00036264
		[CallerCount(0)]
		public unsafe virtual Task<Nullable<Guid>> GetAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInstallationIdController.NativeMethodInfoPtr_GetAsync_Public_Abstract_Virtual_New_Task_1_Nullable_1_Guid_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Nullable<Guid>>>(intPtr3) : null;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x000380C5 File Offset: 0x000362C5
		// Note: this type is marked as 'beforefieldinit'.
		static IInstallationIdController()
		{
			Il2CppClassPointerStore<IInstallationIdController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IInstallationIdController");
			IInstallationIdController.NativeMethodInfoPtr_GetAsync_Public_Abstract_Virtual_New_Task_1_Nullable_1_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInstallationIdController>.NativeClassPtr, 100664574);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x000072A0 File Offset: 0x000054A0
		public IInstallationIdController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000741 RID: 1857
		private static readonly IntPtr NativeMethodInfoPtr_GetAsync_Public_Abstract_Virtual_New_Task_1_Nullable_1_Guid_0;
	}
}
