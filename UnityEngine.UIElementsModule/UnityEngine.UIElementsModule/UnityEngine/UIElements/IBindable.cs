using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200012B RID: 299
	public class IBindable : Il2CppObjectBase
	{
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x0004F8DC File Offset: 0x0004DADC
		public unsafe virtual IBinding binding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBindable.NativeMethodInfoPtr_get_binding_Public_Abstract_Virtual_New_get_IBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBinding>(intPtr3) : null;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x0004F940 File Offset: 0x0004DB40
		public unsafe virtual string bindingPath
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBindable.NativeMethodInfoPtr_set_bindingPath_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0004F9A4 File Offset: 0x0004DBA4
		// Note: this type is marked as 'beforefieldinit'.
		static IBindable()
		{
			Il2CppClassPointerStore<IBindable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IBindable");
			IBindable.NativeMethodInfoPtr_get_binding_Public_Abstract_Virtual_New_get_IBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBindable>.NativeClassPtr, 100665245);
			IBindable.NativeMethodInfoPtr_set_bindingPath_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBindable>.NativeClassPtr, 100665246);
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IBindable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B6F RID: 2927
		private static readonly IntPtr NativeMethodInfoPtr_get_binding_Public_Abstract_Virtual_New_get_IBinding_0;

		// Token: 0x04000B70 RID: 2928
		private static readonly IntPtr NativeMethodInfoPtr_set_bindingPath_Public_Abstract_Virtual_New_set_Void_String_0;
	}
}
