using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x020001EA RID: 490
	public class IEventDispatchingStrategy : Il2CppObjectBase
	{
		// Token: 0x060019D4 RID: 6612 RVA: 0x0007AC00 File Offset: 0x00078E00
		[CallerCount(0)]
		public unsafe virtual bool CanDispatchEvent(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEventDispatchingStrategy.NativeMethodInfoPtr_CanDispatchEvent_Public_Abstract_Virtual_New_Boolean_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x0007AC74 File Offset: 0x00078E74
		[CallerCount(0)]
		public unsafe virtual void DispatchEvent(EventBase evt, IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEventDispatchingStrategy.NativeMethodInfoPtr_DispatchEvent_Public_Abstract_Virtual_New_Void_EventBase_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x0007ACF0 File Offset: 0x00078EF0
		// Note: this type is marked as 'beforefieldinit'.
		static IEventDispatchingStrategy()
		{
			Il2CppClassPointerStore<IEventDispatchingStrategy>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IEventDispatchingStrategy");
			IEventDispatchingStrategy.NativeMethodInfoPtr_CanDispatchEvent_Public_Abstract_Virtual_New_Boolean_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEventDispatchingStrategy>.NativeClassPtr, 100666260);
			IEventDispatchingStrategy.NativeMethodInfoPtr_DispatchEvent_Public_Abstract_Virtual_New_Void_EventBase_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEventDispatchingStrategy>.NativeClassPtr, 100666261);
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IEventDispatchingStrategy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011C8 RID: 4552
		private static readonly IntPtr NativeMethodInfoPtr_CanDispatchEvent_Public_Abstract_Virtual_New_Boolean_EventBase_0;

		// Token: 0x040011C9 RID: 4553
		private static readonly IntPtr NativeMethodInfoPtr_DispatchEvent_Public_Abstract_Virtual_New_Void_EventBase_IPanel_0;
	}
}
