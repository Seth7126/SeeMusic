using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x02000087 RID: 135
	public class IMidiSender : Il2CppObjectBase
	{
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x00036E10 File Offset: 0x00035010
		public unsafe virtual string Id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiSender.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x00036E68 File Offset: 0x00035068
		[CallerCount(0)]
		public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiSender.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Abstract_Virtual_New_add_Void_ShortMessageEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00036ECC File Offset: 0x000350CC
		[CallerCount(0)]
		public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiSender.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Abstract_Virtual_New_rem_Void_ShortMessageEventHandler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00036F30 File Offset: 0x00035130
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiSender()
		{
			Il2CppClassPointerStore<IMidiSender>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "IMidiSender");
			IMidiSender.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiSender>.NativeClassPtr, 100664504);
			IMidiSender.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Abstract_Virtual_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiSender>.NativeClassPtr, 100664505);
			IMidiSender.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Abstract_Virtual_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiSender>.NativeClassPtr, 100664506);
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiSender(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000848 RID: 2120
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000849 RID: 2121
		private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Abstract_Virtual_New_add_Void_ShortMessageEventHandler_0;

		// Token: 0x0400084A RID: 2122
		private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Abstract_Virtual_New_rem_Void_ShortMessageEventHandler_0;
	}
}
