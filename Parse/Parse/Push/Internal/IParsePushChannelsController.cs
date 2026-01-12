using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Push.Internal
{
	// Token: 0x020000BE RID: 190
	public class IParsePushChannelsController : Il2CppObjectBase
	{
		// Token: 0x060006D4 RID: 1748 RVA: 0x0002527C File Offset: 0x0002347C
		[CallerCount(0)]
		public unsafe virtual Task SubscribeAsync(IEnumerable<string> channels, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channels);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParsePushChannelsController.NativeMethodInfoPtr_SubscribeAsync_Public_Abstract_Virtual_New_Task_IEnumerable_1_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00025314 File Offset: 0x00023514
		[CallerCount(0)]
		public unsafe virtual Task UnsubscribeAsync(IEnumerable<string> channels, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channels);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParsePushChannelsController.NativeMethodInfoPtr_UnsubscribeAsync_Public_Abstract_Virtual_New_Task_IEnumerable_1_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x000253AC File Offset: 0x000235AC
		// Note: this type is marked as 'beforefieldinit'.
		static IParsePushChannelsController()
		{
			Il2CppClassPointerStore<IParsePushChannelsController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "IParsePushChannelsController");
			IParsePushChannelsController.NativeMethodInfoPtr_SubscribeAsync_Public_Abstract_Virtual_New_Task_IEnumerable_1_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParsePushChannelsController>.NativeClassPtr, 100664137);
			IParsePushChannelsController.NativeMethodInfoPtr_UnsubscribeAsync_Public_Abstract_Virtual_New_Task_IEnumerable_1_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParsePushChannelsController>.NativeClassPtr, 100664138);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParsePushChannelsController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr_SubscribeAsync_Public_Abstract_Virtual_New_Task_IEnumerable_1_String_CancellationToken_0;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr_UnsubscribeAsync_Public_Abstract_Virtual_New_Task_IEnumerable_1_String_CancellationToken_0;
	}
}
