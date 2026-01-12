using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace Unity.Services.Core.Scheduler.Internal
{
	// Token: 0x02000008 RID: 8
	public class IActionScheduler : Il2CppObjectBase
	{
		// Token: 0x06000015 RID: 21 RVA: 0x000025B4 File Offset: 0x000007B4
		[CallerCount(0)]
		public unsafe virtual long ScheduleAction(Action action, double delaySeconds = 0.0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delaySeconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IActionScheduler.NativeMethodInfoPtr_ScheduleAction_Public_Abstract_Virtual_New_Int64_Action_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000263C File Offset: 0x0000083C
		[CallerCount(0)]
		public unsafe virtual void CancelAction(long actionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref actionId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IActionScheduler.NativeMethodInfoPtr_CancelAction_Public_Abstract_Virtual_New_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000269C File Offset: 0x0000089C
		// Note: this type is marked as 'beforefieldinit'.
		static IActionScheduler()
		{
			Il2CppClassPointerStore<IActionScheduler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Scheduler.Internal", "IActionScheduler");
			IActionScheduler.NativeMethodInfoPtr_ScheduleAction_Public_Abstract_Virtual_New_Int64_Action_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IActionScheduler>.NativeClassPtr, 100663305);
			IActionScheduler.NativeMethodInfoPtr_CancelAction_Public_Abstract_Virtual_New_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IActionScheduler>.NativeClassPtr, 100663306);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000206B File Offset: 0x0000026B
		public IActionScheduler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleAction_Public_Abstract_Virtual_New_Int64_Action_Double_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_CancelAction_Public_Abstract_Virtual_New_Void_Int64_0;
	}
}
