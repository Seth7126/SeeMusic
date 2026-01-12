using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000114 RID: 276
	public class IMidiObjects : Il2CppObjectBase
	{
		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x00053B80 File Offset: 0x00051D80
		public unsafe virtual string Id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiObjects.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00053BD8 File Offset: 0x00051DD8
		[CallerCount(0)]
		public unsafe virtual void SetId(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiObjects.NativeMethodInfoPtr_SetId_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00053C3C File Offset: 0x00051E3C
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiObjects()
		{
			Il2CppClassPointerStore<IMidiObjects>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "IMidiObjects");
			IMidiObjects.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiObjects>.NativeClassPtr, 100665261);
			IMidiObjects.NativeMethodInfoPtr_SetId_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiObjects>.NativeClassPtr, 100665262);
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiObjects(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E9F RID: 3743
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000EA0 RID: 3744
		private static readonly IntPtr NativeMethodInfoPtr_SetId_Public_Abstract_Virtual_New_Void_String_0;
	}
}
