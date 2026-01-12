using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Collections
{
	// Token: 0x020006BF RID: 1727
	public class IComparer : Il2CppObjectBase
	{
		// Token: 0x0600539C RID: 21404 RVA: 0x001C2E5C File Offset: 0x001C105C
		[CallerCount(0)]
		public unsafe virtual int Compare(Object x, Object y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IComparer.NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Int32_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600539D RID: 21405 RVA: 0x001C2EE6 File Offset: 0x001C10E6
		// Note: this type is marked as 'beforefieldinit'.
		static IComparer()
		{
			Il2CppClassPointerStore<IComparer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections", "IComparer");
			IComparer.NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Int32_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IComparer>.NativeClassPtr, 100674400);
		}

		// Token: 0x0600539E RID: 21406 RVA: 0x000068BA File Offset: 0x00004ABA
		public IComparer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040046C5 RID: 18117
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Int32_Object_Object_0;
	}
}
