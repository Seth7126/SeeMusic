using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Common.Internal
{
	// Token: 0x020000E7 RID: 231
	public class IJsonConvertible : Il2CppObjectBase
	{
		// Token: 0x060008C6 RID: 2246 RVA: 0x0002EF5C File Offset: 0x0002D15C
		[CallerCount(0)]
		public unsafe virtual IDictionary<string, Object> ToJSON()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonConvertible.NativeMethodInfoPtr_ToJSON_Public_Abstract_Virtual_New_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0002EFBD File Offset: 0x0002D1BD
		// Note: this type is marked as 'beforefieldinit'.
		static IJsonConvertible()
		{
			Il2CppClassPointerStore<IJsonConvertible>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "IJsonConvertible");
			IJsonConvertible.NativeMethodInfoPtr_ToJSON_Public_Abstract_Virtual_New_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonConvertible>.NativeClassPtr, 100664370);
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x000072A0 File Offset: 0x000054A0
		public IJsonConvertible(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr_ToJSON_Public_Abstract_Virtual_New_IDictionary_2_String_Object_0;
	}
}
