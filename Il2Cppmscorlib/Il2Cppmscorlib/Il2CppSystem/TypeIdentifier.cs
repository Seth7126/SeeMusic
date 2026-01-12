using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem
{
	// Token: 0x02000224 RID: 548
	public class TypeIdentifier : Il2CppObjectBase
	{
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x000A5338 File Offset: 0x000A3538
		public unsafe virtual string InternalName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeIdentifier.NativeMethodInfoPtr_get_InternalName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x000A538E File Offset: 0x000A358E
		// Note: this type is marked as 'beforefieldinit'.
		static TypeIdentifier()
		{
			Il2CppClassPointerStore<TypeIdentifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TypeIdentifier");
			TypeIdentifier.NativeMethodInfoPtr_get_InternalName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeIdentifier>.NativeClassPtr, 100667539);
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x000068BA File Offset: 0x00004ABA
		public TypeIdentifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001AC8 RID: 6856
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalName_Public_Abstract_Virtual_New_get_String_0;
	}
}
