using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x0200045C RID: 1116
	public class IDynamicProperty : Il2CppObjectBase
	{
		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06003668 RID: 13928 RVA: 0x0012F898 File Offset: 0x0012DA98
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDynamicProperty.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x0012F8EE File Offset: 0x0012DAEE
		// Note: this type is marked as 'beforefieldinit'.
		static IDynamicProperty()
		{
			Il2CppClassPointerStore<IDynamicProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "IDynamicProperty");
			IDynamicProperty.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDynamicProperty>.NativeClassPtr, 100670920);
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x000068BA File Offset: 0x00004ABA
		public IDynamicProperty(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F2C RID: 12076
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0;
	}
}
