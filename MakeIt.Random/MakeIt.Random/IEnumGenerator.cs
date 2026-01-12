using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x0200001F RID: 31
	public class IEnumGenerator<TEnum> : Il2CppObjectBase where TEnum : new()
	{
		// Token: 0x060001D5 RID: 469 RVA: 0x0000F434 File Offset: 0x0000D634
		[CallerCount(0)]
		public unsafe virtual TEnum Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TEnum>(intPtr, false, true);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000F48C File Offset: 0x0000D68C
		[CallerCount(0)]
		public unsafe virtual string NextName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEnumGenerator<TEnum>.NativeMethodInfoPtr_NextName_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
		[CallerCount(0)]
		public unsafe virtual TEnum Next(out string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				name = IL2CPP.Il2CppStringToManaged(intPtr);
				return IL2CPP.PointerToValueGeneric<TEnum>(intPtr2, false, true);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000F564 File Offset: 0x0000D764
		// Note: this type is marked as 'beforefieldinit'.
		static IEnumGenerator()
		{
			Il2CppClassPointerStore<IEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "IEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
			IEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEnumGenerator<TEnum>>.NativeClassPtr, 100663645);
			IEnumGenerator<TEnum>.NativeMethodInfoPtr_NextName_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEnumGenerator<TEnum>>.NativeClassPtr, 100663646);
			IEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEnumGenerator<TEnum>>.NativeClassPtr, 100663647);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000021DE File Offset: 0x000003DE
		public IEnumGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_NextName_Public_Abstract_Virtual_New_String_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_byref_String_0;
	}
}
