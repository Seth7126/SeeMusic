using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace Namotion.Reflection
{
	// Token: 0x0200002E RID: 46
	public class IPropertyWriter : Il2CppObjectBase
	{
		// Token: 0x06000181 RID: 385 RVA: 0x0000917C File Offset: 0x0000737C
		[CallerCount(0)]
		public unsafe virtual void SetValue(Object obj, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPropertyWriter.NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000091F8 File Offset: 0x000073F8
		// Note: this type is marked as 'beforefieldinit'.
		static IPropertyWriter()
		{
			Il2CppClassPointerStore<IPropertyWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "IPropertyWriter");
			IPropertyWriter.NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPropertyWriter>.NativeClassPtr, 100663458);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00009173 File Offset: 0x00007373
		public IPropertyWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_Object_0;
	}
}
