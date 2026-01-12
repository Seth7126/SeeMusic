using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000067 RID: 103
	public class IElementGenerator<TElement> : Il2CppObjectBase
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x0001B5A4 File Offset: 0x000197A4
		[CallerCount(0)]
		public unsafe virtual TElement Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0001B5FC File Offset: 0x000197FC
		[CallerCount(0)]
		public unsafe virtual int NextIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0001B658 File Offset: 0x00019858
		[CallerCount(0)]
		public unsafe virtual TElement Next(out int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TElement>(intPtr, false, true);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0001B6C4 File Offset: 0x000198C4
		// Note: this type is marked as 'beforefieldinit'.
		static IElementGenerator()
		{
			Il2CppClassPointerStore<IElementGenerator<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "IElementGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
			IElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IElementGenerator<TElement>>.NativeClassPtr, 100663933);
			IElementGenerator<TElement>.NativeMethodInfoPtr_NextIndex_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IElementGenerator<TElement>>.NativeClassPtr, 100663934);
			IElementGenerator<TElement>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IElementGenerator<TElement>>.NativeClassPtr, 100663935);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x000021DE File Offset: 0x000003DE
		public IElementGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_0;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeMethodInfoPtr_NextIndex_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TElement_byref_Int32_0;
	}
}
