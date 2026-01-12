using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200013F RID: 319
	public class IGenericMenu : Il2CppObjectBase
	{
		// Token: 0x06001083 RID: 4227 RVA: 0x00052290 File Offset: 0x00050490
		[CallerCount(0)]
		public unsafe virtual void AddItem(string itemName, bool isChecked, Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(itemName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isChecked;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGenericMenu.NativeMethodInfoPtr_AddItem_Public_Abstract_Virtual_New_Void_String_Boolean_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x00052320 File Offset: 0x00050520
		[CallerCount(0)]
		public unsafe virtual void DropDown(Rect position, VisualElement targetElement = null, bool anchored = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetElement);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anchored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGenericMenu.NativeMethodInfoPtr_DropDown_Public_Abstract_Virtual_New_Void_Rect_VisualElement_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x000523AC File Offset: 0x000505AC
		// Note: this type is marked as 'beforefieldinit'.
		static IGenericMenu()
		{
			Il2CppClassPointerStore<IGenericMenu>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IGenericMenu");
			IGenericMenu.NativeMethodInfoPtr_AddItem_Public_Abstract_Virtual_New_Void_String_Boolean_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGenericMenu>.NativeClassPtr, 100665305);
			IGenericMenu.NativeMethodInfoPtr_DropDown_Public_Abstract_Virtual_New_Void_Rect_VisualElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGenericMenu>.NativeClassPtr, 100665306);
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IGenericMenu(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000BCC RID: 3020
		private static readonly IntPtr NativeMethodInfoPtr_AddItem_Public_Abstract_Virtual_New_Void_String_Boolean_Action_0;

		// Token: 0x04000BCD RID: 3021
		private static readonly IntPtr NativeMethodInfoPtr_DropDown_Public_Abstract_Virtual_New_Void_Rect_VisualElement_Boolean_0;
	}
}
