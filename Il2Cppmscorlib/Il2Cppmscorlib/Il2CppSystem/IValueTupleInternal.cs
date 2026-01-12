using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections;

namespace Il2CppSystem
{
	// Token: 0x0200016A RID: 362
	public class IValueTupleInternal : Il2CppObjectBase
	{
		// Token: 0x06001321 RID: 4897 RVA: 0x000743D8 File Offset: 0x000725D8
		[CallerCount(0)]
		public unsafe virtual int GetHashCode(IEqualityComparer comparer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IValueTupleInternal.NativeMethodInfoPtr_GetHashCode_Public_Abstract_Virtual_New_Int32_IEqualityComparer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0007444C File Offset: 0x0007264C
		[CallerCount(0)]
		public unsafe virtual string ToStringEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IValueTupleInternal.NativeMethodInfoPtr_ToStringEnd_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x000744A4 File Offset: 0x000726A4
		// Note: this type is marked as 'beforefieldinit'.
		static IValueTupleInternal()
		{
			Il2CppClassPointerStore<IValueTupleInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "IValueTupleInternal");
			IValueTupleInternal.NativeMethodInfoPtr_GetHashCode_Public_Abstract_Virtual_New_Int32_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IValueTupleInternal>.NativeClassPtr, 100666321);
			IValueTupleInternal.NativeMethodInfoPtr_ToStringEnd_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IValueTupleInternal>.NativeClassPtr, 100666322);
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x000068BA File Offset: 0x00004ABA
		public IValueTupleInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001152 RID: 4434
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Abstract_Virtual_New_Int32_IEqualityComparer_0;

		// Token: 0x04001153 RID: 4435
		private static readonly IntPtr NativeMethodInfoPtr_ToStringEnd_Public_Abstract_Virtual_New_String_0;
	}
}
