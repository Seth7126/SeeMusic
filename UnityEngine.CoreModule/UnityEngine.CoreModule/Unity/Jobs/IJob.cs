using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Unity.Jobs
{
	// Token: 0x0200003C RID: 60
	public class IJob : Il2CppObjectBase
	{
		// Token: 0x0600010F RID: 271 RVA: 0x0000485C File Offset: 0x00002A5C
		[CallerCount(0)]
		public unsafe virtual void Execute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJob.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000048A9 File Offset: 0x00002AA9
		// Note: this type is marked as 'beforefieldinit'.
		static IJob()
		{
			Il2CppClassPointerStore<IJob>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Jobs", "IJob");
			IJob.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJob>.NativeClassPtr, 100663353);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000048D8 File Offset: 0x00002AD8
		public IJob(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_0;
	}
}
