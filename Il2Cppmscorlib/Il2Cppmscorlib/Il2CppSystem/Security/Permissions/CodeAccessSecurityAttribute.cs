using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Permissions
{
	// Token: 0x0200038C RID: 908
	[Serializable]
	public class CodeAccessSecurityAttribute : SecurityAttribute
	{
		// Token: 0x06002C05 RID: 11269 RVA: 0x000FB911 File Offset: 0x000F9B11
		// Note: this type is marked as 'beforefieldinit'.
		static CodeAccessSecurityAttribute()
		{
			Il2CppClassPointerStore<CodeAccessSecurityAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Permissions", "CodeAccessSecurityAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodeAccessSecurityAttribute>.NativeClassPtr);
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x000FB936 File Offset: 0x000F9B36
		public CodeAccessSecurityAttribute(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
