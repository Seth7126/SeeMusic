using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Remoting.Services
{
	// Token: 0x0200043F RID: 1087
	public class ITrackingHandler : Il2CppObjectBase
	{
		// Token: 0x0600352E RID: 13614 RVA: 0x00129AC8 File Offset: 0x00127CC8
		[CallerCount(0)]
		public unsafe virtual void DisconnectedObject(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITrackingHandler.NativeMethodInfoPtr_DisconnectedObject_Public_Abstract_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600352F RID: 13615 RVA: 0x00129B2C File Offset: 0x00127D2C
		[CallerCount(0)]
		public unsafe virtual void MarshaledObject(Object obj, ObjRef or)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(or);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITrackingHandler.NativeMethodInfoPtr_MarshaledObject_Public_Abstract_Virtual_New_Void_Object_ObjRef_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x00129BA8 File Offset: 0x00127DA8
		[CallerCount(0)]
		public unsafe virtual void UnmarshaledObject(Object obj, ObjRef or)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(or);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITrackingHandler.NativeMethodInfoPtr_UnmarshaledObject_Public_Abstract_Virtual_New_Void_Object_ObjRef_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x00129C24 File Offset: 0x00127E24
		// Note: this type is marked as 'beforefieldinit'.
		static ITrackingHandler()
		{
			Il2CppClassPointerStore<ITrackingHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Services", "ITrackingHandler");
			ITrackingHandler.NativeMethodInfoPtr_DisconnectedObject_Public_Abstract_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITrackingHandler>.NativeClassPtr, 100670772);
			ITrackingHandler.NativeMethodInfoPtr_MarshaledObject_Public_Abstract_Virtual_New_Void_Object_ObjRef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITrackingHandler>.NativeClassPtr, 100670773);
			ITrackingHandler.NativeMethodInfoPtr_UnmarshaledObject_Public_Abstract_Virtual_New_Void_Object_ObjRef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITrackingHandler>.NativeClassPtr, 100670774);
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x000068BA File Offset: 0x00004ABA
		public ITrackingHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002E60 RID: 11872
		private static readonly IntPtr NativeMethodInfoPtr_DisconnectedObject_Public_Abstract_Virtual_New_Void_Object_0;

		// Token: 0x04002E61 RID: 11873
		private static readonly IntPtr NativeMethodInfoPtr_MarshaledObject_Public_Abstract_Virtual_New_Void_Object_ObjRef_0;

		// Token: 0x04002E62 RID: 11874
		private static readonly IntPtr NativeMethodInfoPtr_UnmarshaledObject_Public_Abstract_Virtual_New_Void_Object_ObjRef_0;
	}
}
