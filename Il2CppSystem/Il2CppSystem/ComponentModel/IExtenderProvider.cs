using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002B6 RID: 694
	public class IExtenderProvider : Il2CppObjectBase
	{
		// Token: 0x0600288E RID: 10382 RVA: 0x000CA4AC File Offset: 0x000C86AC
		[CallerCount(0)]
		public unsafe virtual bool CanExtend(Object extendee)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extendee);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExtenderProvider.NativeMethodInfoPtr_CanExtend_Public_Abstract_Virtual_New_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x000CA51E File Offset: 0x000C871E
		// Note: this type is marked as 'beforefieldinit'.
		static IExtenderProvider()
		{
			Il2CppClassPointerStore<IExtenderProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "IExtenderProvider");
			IExtenderProvider.NativeMethodInfoPtr_CanExtend_Public_Abstract_Virtual_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExtenderProvider>.NativeClassPtr, 100668130);
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IExtenderProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400200F RID: 8207
		private static readonly IntPtr NativeMethodInfoPtr_CanExtend_Public_Abstract_Virtual_New_Boolean_Object_0;
	}
}
