using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004AD RID: 1197
	public class IDeserializationCallback : Il2CppObjectBase
	{
		// Token: 0x06003A15 RID: 14869 RVA: 0x00140F50 File Offset: 0x0013F150
		[CallerCount(0)]
		public unsafe virtual void OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDeserializationCallback.NativeMethodInfoPtr_OnDeserialization_Public_Abstract_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x00140FB4 File Offset: 0x0013F1B4
		// Note: this type is marked as 'beforefieldinit'.
		static IDeserializationCallback()
		{
			Il2CppClassPointerStore<IDeserializationCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "IDeserializationCallback");
			IDeserializationCallback.NativeMethodInfoPtr_OnDeserialization_Public_Abstract_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDeserializationCallback>.NativeClassPtr, 100671338);
		}

		// Token: 0x06003A17 RID: 14871 RVA: 0x000068BA File Offset: 0x00004ABA
		public IDeserializationCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003185 RID: 12677
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialization_Public_Abstract_Virtual_New_Void_Object_0;
	}
}
