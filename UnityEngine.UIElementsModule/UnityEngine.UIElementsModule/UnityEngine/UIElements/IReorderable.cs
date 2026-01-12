using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B8 RID: 440
	public class IReorderable : Il2CppObjectBase
	{
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x060017ED RID: 6125 RVA: 0x000711B4 File Offset: 0x0006F3B4
		// (set) Token: 0x060017EE RID: 6126 RVA: 0x00071210 File Offset: 0x0006F410
		public unsafe virtual bool enableReordering
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReorderable.NativeMethodInfoPtr_get_enableReordering_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IReorderable.NativeMethodInfoPtr_set_enableReordering_Public_Abstract_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x00071270 File Offset: 0x0006F470
		// Note: this type is marked as 'beforefieldinit'.
		static IReorderable()
		{
			Il2CppClassPointerStore<IReorderable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IReorderable");
			IReorderable.NativeMethodInfoPtr_get_enableReordering_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReorderable>.NativeClassPtr, 100666005);
			IReorderable.NativeMethodInfoPtr_set_enableReordering_Public_Abstract_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IReorderable>.NativeClassPtr, 100666006);
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IReorderable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001058 RID: 4184
		private static readonly IntPtr NativeMethodInfoPtr_get_enableReordering_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04001059 RID: 4185
		private static readonly IntPtr NativeMethodInfoPtr_set_enableReordering_Public_Abstract_Virtual_New_set_Void_Boolean_0;
	}
}
