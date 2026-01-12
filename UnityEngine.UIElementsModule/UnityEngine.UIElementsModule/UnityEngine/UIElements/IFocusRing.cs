using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000030 RID: 48
	public class IFocusRing : Il2CppObjectBase
	{
		// Token: 0x06000225 RID: 549 RVA: 0x0000B6A0 File Offset: 0x000098A0
		[CallerCount(0)]
		public unsafe virtual FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentFocusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFocusRing.NativeMethodInfoPtr_GetFocusChangeDirection_Public_Abstract_Virtual_New_FocusChangeDirection_Focusable_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000B730 File Offset: 0x00009930
		[CallerCount(0)]
		public unsafe virtual Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentFocusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFocusRing.NativeMethodInfoPtr_GetNextFocusable_Public_Abstract_Virtual_New_Focusable_Focusable_FocusChangeDirection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000B7C0 File Offset: 0x000099C0
		// Note: this type is marked as 'beforefieldinit'.
		static IFocusRing()
		{
			Il2CppClassPointerStore<IFocusRing>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IFocusRing");
			IFocusRing.NativeMethodInfoPtr_GetFocusChangeDirection_Public_Abstract_Virtual_New_FocusChangeDirection_Focusable_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFocusRing>.NativeClassPtr, 100663523);
			IFocusRing.NativeMethodInfoPtr_GetNextFocusable_Public_Abstract_Virtual_New_Focusable_Focusable_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFocusRing>.NativeClassPtr, 100663524);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IFocusRing(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_GetFocusChangeDirection_Public_Abstract_Virtual_New_FocusChangeDirection_Focusable_EventBase_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_GetNextFocusable_Public_Abstract_Virtual_New_Focusable_Focusable_FocusChangeDirection_0;
	}
}
