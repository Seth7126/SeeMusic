using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem
{
	// Token: 0x02000223 RID: 547
	public class TypeName : Il2CppObjectBase
	{
		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001B71 RID: 7025 RVA: 0x000A52B0 File Offset: 0x000A34B0
		public unsafe virtual string DisplayName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeName.NativeMethodInfoPtr_get_DisplayName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x000A5306 File Offset: 0x000A3506
		// Note: this type is marked as 'beforefieldinit'.
		static TypeName()
		{
			Il2CppClassPointerStore<TypeName>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TypeName");
			TypeName.NativeMethodInfoPtr_get_DisplayName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeName>.NativeClassPtr, 100667538);
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x000068BA File Offset: 0x00004ABA
		public TypeName(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001AC7 RID: 6855
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Abstract_Virtual_New_get_String_0;
	}
}
