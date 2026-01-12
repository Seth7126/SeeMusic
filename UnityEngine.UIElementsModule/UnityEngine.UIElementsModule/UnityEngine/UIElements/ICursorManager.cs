using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x02000014 RID: 20
	public class ICursorManager : Il2CppObjectBase
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x000068C8 File Offset: 0x00004AC8
		[CallerCount(0)]
		public unsafe virtual void SetCursor(Cursor cursor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cursor));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICursorManager.NativeMethodInfoPtr_SetCursor_Public_Abstract_Virtual_New_Void_Cursor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006934 File Offset: 0x00004B34
		[CallerCount(0)]
		public unsafe virtual void ResetCursor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICursorManager.NativeMethodInfoPtr_ResetCursor_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006984 File Offset: 0x00004B84
		// Note: this type is marked as 'beforefieldinit'.
		static ICursorManager()
		{
			Il2CppClassPointerStore<ICursorManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ICursorManager");
			ICursorManager.NativeMethodInfoPtr_SetCursor_Public_Abstract_Virtual_New_Void_Cursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICursorManager>.NativeClassPtr, 100663411);
			ICursorManager.NativeMethodInfoPtr_ResetCursor_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICursorManager>.NativeClassPtr, 100663412);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000069D2 File Offset: 0x00004BD2
		public ICursorManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_SetCursor_Public_Abstract_Virtual_New_Void_Cursor_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_ResetCursor_Public_Abstract_Virtual_New_Void_0;
	}
}
