using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F4 RID: 244
	public class IVisualElementScheduler : Il2CppObjectBase
	{
		// Token: 0x06000B61 RID: 2913 RVA: 0x0003A128 File Offset: 0x00038328
		[CallerCount(0)]
		public unsafe virtual IVisualElementScheduledItem Execute(Action<TimerState> timerUpdateEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(timerUpdateEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementScheduler.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Action_1_TimerState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr3) : null;
			}
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0003A1A0 File Offset: 0x000383A0
		[CallerCount(0)]
		public unsafe virtual IVisualElementScheduledItem Execute(Action updateEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(updateEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementScheduler.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr3) : null;
			}
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0003A218 File Offset: 0x00038418
		// Note: this type is marked as 'beforefieldinit'.
		static IVisualElementScheduler()
		{
			Il2CppClassPointerStore<IVisualElementScheduler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IVisualElementScheduler");
			IVisualElementScheduler.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Action_1_TimerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementScheduler>.NativeClassPtr, 100664717);
			IVisualElementScheduler.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementScheduler>.NativeClassPtr, 100664718);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IVisualElementScheduler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000851 RID: 2129
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Action_1_TimerState_0;

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Action_0;
	}
}
