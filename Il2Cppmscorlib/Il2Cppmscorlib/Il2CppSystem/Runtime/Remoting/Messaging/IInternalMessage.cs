using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000492 RID: 1170
	public class IInternalMessage : Il2CppObjectBase
	{
		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x0600389C RID: 14492 RVA: 0x00139A7C File Offset: 0x00137C7C
		// (set) Token: 0x0600389D RID: 14493 RVA: 0x00139AE0 File Offset: 0x00137CE0
		public unsafe virtual Identity TargetIdentity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInternalMessage.NativeMethodInfoPtr_get_TargetIdentity_Public_Abstract_Virtual_New_get_Identity_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Identity>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInternalMessage.NativeMethodInfoPtr_set_TargetIdentity_Public_Abstract_Virtual_New_set_Void_Identity_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x0600389E RID: 14494 RVA: 0x00139B44 File Offset: 0x00137D44
		// (set) Token: 0x0600389F RID: 14495 RVA: 0x00139B9C File Offset: 0x00137D9C
		public unsafe virtual string Uri
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInternalMessage.NativeMethodInfoPtr_get_Uri_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInternalMessage.NativeMethodInfoPtr_set_Uri_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x00139C00 File Offset: 0x00137E00
		// Note: this type is marked as 'beforefieldinit'.
		static IInternalMessage()
		{
			Il2CppClassPointerStore<IInternalMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "IInternalMessage");
			IInternalMessage.NativeMethodInfoPtr_get_TargetIdentity_Public_Abstract_Virtual_New_get_Identity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInternalMessage>.NativeClassPtr, 100671159);
			IInternalMessage.NativeMethodInfoPtr_set_TargetIdentity_Public_Abstract_Virtual_New_set_Void_Identity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInternalMessage>.NativeClassPtr, 100671160);
			IInternalMessage.NativeMethodInfoPtr_get_Uri_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInternalMessage>.NativeClassPtr, 100671161);
			IInternalMessage.NativeMethodInfoPtr_set_Uri_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInternalMessage>.NativeClassPtr, 100671162);
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x000068BA File Offset: 0x00004ABA
		public IInternalMessage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003086 RID: 12422
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetIdentity_Public_Abstract_Virtual_New_get_Identity_0;

		// Token: 0x04003087 RID: 12423
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetIdentity_Public_Abstract_Virtual_New_set_Void_Identity_0;

		// Token: 0x04003088 RID: 12424
		private static readonly IntPtr NativeMethodInfoPtr_get_Uri_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04003089 RID: 12425
		private static readonly IntPtr NativeMethodInfoPtr_set_Uri_Public_Abstract_Virtual_New_set_Void_String_0;
	}
}
