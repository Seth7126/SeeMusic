using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004C3 RID: 1219
	public class IFormatter : Il2CppObjectBase
	{
		// Token: 0x06003AE1 RID: 15073 RVA: 0x00144D08 File Offset: 0x00142F08
		[CallerCount(0)]
		public unsafe virtual Object Deserialize(Stream serializationStream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationStream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFormatter.NativeMethodInfoPtr_Deserialize_Public_Abstract_Virtual_New_Object_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x00144D80 File Offset: 0x00142F80
		[CallerCount(0)]
		public unsafe virtual void Serialize(Stream serializationStream, Object graph)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graph);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFormatter.NativeMethodInfoPtr_Serialize_Public_Abstract_Virtual_New_Void_Stream_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003AE3 RID: 15075 RVA: 0x00144DFC File Offset: 0x00142FFC
		// Note: this type is marked as 'beforefieldinit'.
		static IFormatter()
		{
			Il2CppClassPointerStore<IFormatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "IFormatter");
			IFormatter.NativeMethodInfoPtr_Deserialize_Public_Abstract_Virtual_New_Object_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFormatter>.NativeClassPtr, 100671431);
			IFormatter.NativeMethodInfoPtr_Serialize_Public_Abstract_Virtual_New_Void_Stream_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFormatter>.NativeClassPtr, 100671432);
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x000068BA File Offset: 0x00004ABA
		public IFormatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040031FE RID: 12798
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Abstract_Virtual_New_Object_Stream_0;

		// Token: 0x040031FF RID: 12799
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Abstract_Virtual_New_Void_Stream_Object_0;
	}
}
