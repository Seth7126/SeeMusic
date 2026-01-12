using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace NJsonSchema
{
	// Token: 0x0200000C RID: 12
	public class IJsonExtensionObject : Il2CppObjectBase
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002EEC File Offset: 0x000010EC
		public unsafe virtual IDictionary<string, Object> ExtensionData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonExtensionObject.NativeMethodInfoPtr_get_ExtensionData_Public_Abstract_Virtual_New_get_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002F4D File Offset: 0x0000114D
		// Note: this type is marked as 'beforefieldinit'.
		static IJsonExtensionObject()
		{
			Il2CppClassPointerStore<IJsonExtensionObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "IJsonExtensionObject");
			IJsonExtensionObject.NativeMethodInfoPtr_get_ExtensionData_Public_Abstract_Virtual_New_get_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonExtensionObject>.NativeClassPtr, 100663319);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002EE1 File Offset: 0x000010E1
		public IJsonExtensionObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtensionData_Public_Abstract_Virtual_New_get_IDictionary_2_String_Object_0;
	}
}
