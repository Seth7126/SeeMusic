using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Push.Internal
{
	// Token: 0x020000BF RID: 191
	public class IParsePushController : Il2CppObjectBase
	{
		// Token: 0x060006D8 RID: 1752 RVA: 0x000253FC File Offset: 0x000235FC
		[CallerCount(0)]
		public unsafe virtual Task SendPushNotificationAsync(IPushState state, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParsePushController.NativeMethodInfoPtr_SendPushNotificationAsync_Public_Abstract_Virtual_New_Task_IPushState_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00025491 File Offset: 0x00023691
		// Note: this type is marked as 'beforefieldinit'.
		static IParsePushController()
		{
			Il2CppClassPointerStore<IParsePushController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "IParsePushController");
			IParsePushController.NativeMethodInfoPtr_SendPushNotificationAsync_Public_Abstract_Virtual_New_Task_IPushState_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParsePushController>.NativeClassPtr, 100664139);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParsePushController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeMethodInfoPtr_SendPushNotificationAsync_Public_Abstract_Virtual_New_Task_IPushState_CancellationToken_0;
	}
}
