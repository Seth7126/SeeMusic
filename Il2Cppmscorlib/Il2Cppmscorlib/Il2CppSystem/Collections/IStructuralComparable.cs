using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Collections
{
	// Token: 0x020006C6 RID: 1734
	public class IStructuralComparable : Il2CppObjectBase
	{
		// Token: 0x060053C9 RID: 21449 RVA: 0x001C3E90 File Offset: 0x001C2090
		[CallerCount(0)]
		public unsafe virtual int CompareTo(Object other, IComparer comparer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStructuralComparable.NativeMethodInfoPtr_CompareTo_Public_Abstract_Virtual_New_Int32_Object_IComparer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060053CA RID: 21450 RVA: 0x001C3F1A File Offset: 0x001C211A
		// Note: this type is marked as 'beforefieldinit'.
		static IStructuralComparable()
		{
			Il2CppClassPointerStore<IStructuralComparable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections", "IStructuralComparable");
			IStructuralComparable.NativeMethodInfoPtr_CompareTo_Public_Abstract_Virtual_New_Int32_Object_IComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStructuralComparable>.NativeClassPtr, 100674431);
		}

		// Token: 0x060053CB RID: 21451 RVA: 0x000068BA File Offset: 0x00004ABA
		public IStructuralComparable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040046E4 RID: 18148
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Abstract_Virtual_New_Int32_Object_IComparer_0;
	}
}
