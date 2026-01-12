using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004AF RID: 1199
	public class IObjectReference : Il2CppObjectBase
	{
		// Token: 0x06003A20 RID: 14880 RVA: 0x00141354 File Offset: 0x0013F554
		[CallerCount(0)]
		public unsafe virtual Object GetRealObject(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IObjectReference.NativeMethodInfoPtr_GetRealObject_Public_Abstract_Virtual_New_Object_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003A21 RID: 14881 RVA: 0x001413D1 File Offset: 0x0013F5D1
		// Note: this type is marked as 'beforefieldinit'.
		static IObjectReference()
		{
			Il2CppClassPointerStore<IObjectReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "IObjectReference");
			IObjectReference.NativeMethodInfoPtr_GetRealObject_Public_Abstract_Virtual_New_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IObjectReference>.NativeClassPtr, 100671345);
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x000068BA File Offset: 0x00004ABA
		public IObjectReference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400318C RID: 12684
		private static readonly IntPtr NativeMethodInfoPtr_GetRealObject_Public_Abstract_Virtual_New_Object_StreamingContext_0;
	}
}
