using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000A8 RID: 168
	public class INullable : Il2CppObjectBase
	{
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x000523D4 File Offset: 0x000505D4
		public unsafe virtual bool IsNull
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INullable.NativeMethodInfoPtr_get_IsNull_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0005242F File Offset: 0x0005062F
		// Note: this type is marked as 'beforefieldinit'.
		static INullable()
		{
			Il2CppClassPointerStore<INullable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "INullable");
			INullable.NativeMethodInfoPtr_get_IsNull_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INullable>.NativeClassPtr, 100665429);
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0003723C File Offset: 0x0003543C
		public INullable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Abstract_Virtual_New_get_Boolean_0;
	}
}
