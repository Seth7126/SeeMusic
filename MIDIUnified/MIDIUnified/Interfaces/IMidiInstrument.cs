using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x0200012B RID: 299
	public class IMidiInstrument : Il2CppObjectBase
	{
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001303 RID: 4867 RVA: 0x000572E0 File Offset: 0x000554E0
		public unsafe virtual string Id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiInstrument.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00057338 File Offset: 0x00055538
		[CallerCount(0)]
		public unsafe virtual void Show(bool animated = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref animated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiInstrument.NativeMethodInfoPtr_Show_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x00057398 File Offset: 0x00055598
		[CallerCount(0)]
		public unsafe virtual void Hide(bool animated = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref animated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiInstrument.NativeMethodInfoPtr_Hide_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x000573F8 File Offset: 0x000555F8
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiInstrument()
		{
			Il2CppClassPointerStore<IMidiInstrument>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "IMidiInstrument");
			IMidiInstrument.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiInstrument>.NativeClassPtr, 100665368);
			IMidiInstrument.NativeMethodInfoPtr_Show_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiInstrument>.NativeClassPtr, 100665369);
			IMidiInstrument.NativeMethodInfoPtr_Hide_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiInstrument>.NativeClassPtr, 100665370);
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiInstrument(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F24 RID: 3876
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000F25 RID: 3877
		private static readonly IntPtr NativeMethodInfoPtr_Show_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x04000F26 RID: 3878
		private static readonly IntPtr NativeMethodInfoPtr_Hide_Public_Abstract_Virtual_New_Void_Boolean_0;
	}
}
