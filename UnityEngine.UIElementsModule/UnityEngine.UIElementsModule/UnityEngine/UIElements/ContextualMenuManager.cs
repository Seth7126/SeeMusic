using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000012 RID: 18
	public class ContextualMenuManager : Object
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x00006020 File Offset: 0x00004220
		[CallerCount(0)]
		public unsafe virtual void DisplayMenuIfEventMatches(EventBase evt, IEventHandler eventHandler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventHandler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualMenuManager.NativeMethodInfoPtr_DisplayMenuIfEventMatches_Public_Abstract_Virtual_New_Void_EventBase_IEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000609C File Offset: 0x0000429C
		[CallerCount(0)]
		public unsafe virtual void DoDisplayMenu(DropdownMenu menu, EventBase triggerEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(menu);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualMenuManager.NativeMethodInfoPtr_DoDisplayMenu_FamOrAssem_Abstract_Virtual_New_Void_DropdownMenu_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00006118 File Offset: 0x00004318
		// Note: this type is marked as 'beforefieldinit'.
		static ContextualMenuManager()
		{
			Il2CppClassPointerStore<ContextualMenuManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ContextualMenuManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualMenuManager>.NativeClassPtr);
			ContextualMenuManager.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualMenuManager>.NativeClassPtr, "<displayMenuHandledOSX>k__BackingField");
			ContextualMenuManager.NativeMethodInfoPtr_DisplayMenuIfEventMatches_Public_Abstract_Virtual_New_Void_EventBase_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuManager>.NativeClassPtr, 100663398);
			ContextualMenuManager.NativeMethodInfoPtr_DoDisplayMenu_FamOrAssem_Abstract_Virtual_New_Void_DropdownMenu_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuManager>.NativeClassPtr, 100663399);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000022B4 File Offset: 0x000004B4
		public ContextualMenuManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00006184 File Offset: 0x00004384
		// (set) Token: 0x060000DE RID: 222 RVA: 0x000061AC File Offset: 0x000043AC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMenuManager.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMenuManager.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00003789 File Offset: 0x00001989
		public bool displayMenuHandledOSX
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000061D0 File Offset: 0x000043D0
		public void DisplayMenu(EventBase triggerEvent, IEventHandler target)
		{
			DropdownMenu dropdownMenu = new DropdownMenu();
			ContextualMenuPopulateEvent pooled = ContextualMenuPopulateEvent.GetPooled(triggerEvent, dropdownMenu, target, this);
			if (target != null)
			{
				target.SendEvent(pooled);
			}
			bool flag = Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer;
			if (flag)
			{
				this.displayMenuHandledOSX = true;
			}
		}

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_DisplayMenuIfEventMatches_Public_Abstract_Virtual_New_Void_EventBase_IEventHandler_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_DoDisplayMenu_FamOrAssem_Abstract_Virtual_New_Void_DropdownMenu_EventBase_0;
	}
}
