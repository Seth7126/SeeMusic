using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x020001EF RID: 495
	public class IKeyboardEvent : Il2CppObjectBase
	{
		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x0007B574 File Offset: 0x00079774
		public unsafe virtual EventModifiers modifiers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IKeyboardEvent.NativeMethodInfoPtr_get_modifiers_Public_Abstract_Virtual_New_get_EventModifiers_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x060019F6 RID: 6646 RVA: 0x0007B5D0 File Offset: 0x000797D0
		public unsafe virtual char character
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IKeyboardEvent.NativeMethodInfoPtr_get_character_Public_Abstract_Virtual_New_get_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x0007B62C File Offset: 0x0007982C
		public unsafe virtual KeyCode keyCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IKeyboardEvent.NativeMethodInfoPtr_get_keyCode_Public_Abstract_Virtual_New_get_KeyCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x0007B688 File Offset: 0x00079888
		// Note: this type is marked as 'beforefieldinit'.
		static IKeyboardEvent()
		{
			Il2CppClassPointerStore<IKeyboardEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IKeyboardEvent");
			IKeyboardEvent.NativeMethodInfoPtr_get_modifiers_Public_Abstract_Virtual_New_get_EventModifiers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IKeyboardEvent>.NativeClassPtr, 100666277);
			IKeyboardEvent.NativeMethodInfoPtr_get_character_Public_Abstract_Virtual_New_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IKeyboardEvent>.NativeClassPtr, 100666278);
			IKeyboardEvent.NativeMethodInfoPtr_get_keyCode_Public_Abstract_Virtual_New_get_KeyCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IKeyboardEvent>.NativeClassPtr, 100666279);
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IKeyboardEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011DB RID: 4571
		private static readonly IntPtr NativeMethodInfoPtr_get_modifiers_Public_Abstract_Virtual_New_get_EventModifiers_0;

		// Token: 0x040011DC RID: 4572
		private static readonly IntPtr NativeMethodInfoPtr_get_character_Public_Abstract_Virtual_New_get_Char_0;

		// Token: 0x040011DD RID: 4573
		private static readonly IntPtr NativeMethodInfoPtr_get_keyCode_Public_Abstract_Virtual_New_get_KeyCode_0;
	}
}
