using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200000E RID: 14
	public class IObscuredType : Il2CppObjectBase
	{
		// Token: 0x060000FC RID: 252 RVA: 0x00006CA8 File Offset: 0x00004EA8
		[CallerCount(0)]
		public unsafe virtual void RandomizeCryptoKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObscuredType.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006CF5 File Offset: 0x00004EF5
		// Note: this type is marked as 'beforefieldinit'.
		static IObscuredType()
		{
			Il2CppClassPointerStore<IObscuredType>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.ObscuredTypes", "IObscuredType");
			IObscuredType.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObscuredType>.NativeClassPtr, 100663437);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006D24 File Offset: 0x00004F24
		public IObscuredType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Abstract_Virtual_New_Void_0;
	}
}
