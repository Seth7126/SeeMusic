using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema.Annotations
{
	// Token: 0x02000086 RID: 134
	public class IJsonSchemaExtensionDataAttribute : Il2CppObjectBase
	{
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0001F144 File Offset: 0x0001D344
		public unsafe virtual string Key
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonSchemaExtensionDataAttribute.NativeMethodInfoPtr_get_Key_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0001F19C File Offset: 0x0001D39C
		public unsafe virtual Object Value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonSchemaExtensionDataAttribute.NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0001F200 File Offset: 0x0001D400
		// Note: this type is marked as 'beforefieldinit'.
		static IJsonSchemaExtensionDataAttribute()
		{
			Il2CppClassPointerStore<IJsonSchemaExtensionDataAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Annotations", "IJsonSchemaExtensionDataAttribute");
			IJsonSchemaExtensionDataAttribute.NativeMethodInfoPtr_get_Key_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonSchemaExtensionDataAttribute>.NativeClassPtr, 100663849);
			IJsonSchemaExtensionDataAttribute.NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonSchemaExtensionDataAttribute>.NativeClassPtr, 100663850);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00002EE1 File Offset: 0x000010E1
		public IJsonSchemaExtensionDataAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_Object_0;
	}
}
