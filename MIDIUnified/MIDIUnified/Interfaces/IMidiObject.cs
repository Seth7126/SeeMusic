using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000115 RID: 277
	public class IMidiObject : Il2CppObjectBase
	{
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x00053C8C File Offset: 0x00051E8C
		public unsafe virtual int Index
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiObject.NativeMethodInfoPtr_get_Index_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00053CE8 File Offset: 0x00051EE8
		[CallerCount(0)]
		public unsafe virtual void SetIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiObject.NativeMethodInfoPtr_SetIndex_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00053D48 File Offset: 0x00051F48
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiObject()
		{
			Il2CppClassPointerStore<IMidiObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "IMidiObject");
			IMidiObject.NativeMethodInfoPtr_get_Index_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiObject>.NativeClassPtr, 100665263);
			IMidiObject.NativeMethodInfoPtr_SetIndex_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiObject>.NativeClassPtr, 100665264);
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000EA1 RID: 3745
		private static readonly IntPtr NativeMethodInfoPtr_get_Index_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04000EA2 RID: 3746
		private static readonly IntPtr NativeMethodInfoPtr_SetIndex_Public_Abstract_Virtual_New_Void_Int32_0;
	}
}
