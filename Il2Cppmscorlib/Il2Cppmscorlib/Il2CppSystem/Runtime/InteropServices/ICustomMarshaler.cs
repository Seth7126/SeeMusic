using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200052B RID: 1323
	public class ICustomMarshaler : Il2CppObjectBase
	{
		// Token: 0x0600416D RID: 16749 RVA: 0x001635A0 File Offset: 0x001617A0
		[CallerCount(0)]
		public unsafe virtual Object MarshalNativeToManaged(IntPtr pNativeData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pNativeData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomMarshaler.NativeMethodInfoPtr_MarshalNativeToManaged_Public_Abstract_Virtual_New_Object_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x00163614 File Offset: 0x00161814
		[CallerCount(0)]
		public unsafe virtual IntPtr MarshalManagedToNative(Object ManagedObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ManagedObj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomMarshaler.NativeMethodInfoPtr_MarshalManagedToNative_Public_Abstract_Virtual_New_IntPtr_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x00163688 File Offset: 0x00161888
		[CallerCount(0)]
		public unsafe virtual void CleanUpNativeData(IntPtr pNativeData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pNativeData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomMarshaler.NativeMethodInfoPtr_CleanUpNativeData_Public_Abstract_Virtual_New_Void_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x001636E8 File Offset: 0x001618E8
		[CallerCount(0)]
		public unsafe virtual void CleanUpManagedData(Object ManagedObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ManagedObj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomMarshaler.NativeMethodInfoPtr_CleanUpManagedData_Public_Abstract_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x0016374C File Offset: 0x0016194C
		[CallerCount(0)]
		public unsafe virtual int GetNativeDataSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomMarshaler.NativeMethodInfoPtr_GetNativeDataSize_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004172 RID: 16754 RVA: 0x001637A8 File Offset: 0x001619A8
		// Note: this type is marked as 'beforefieldinit'.
		static ICustomMarshaler()
		{
			Il2CppClassPointerStore<ICustomMarshaler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "ICustomMarshaler");
			ICustomMarshaler.NativeMethodInfoPtr_MarshalNativeToManaged_Public_Abstract_Virtual_New_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomMarshaler>.NativeClassPtr, 100672027);
			ICustomMarshaler.NativeMethodInfoPtr_MarshalManagedToNative_Public_Abstract_Virtual_New_IntPtr_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomMarshaler>.NativeClassPtr, 100672028);
			ICustomMarshaler.NativeMethodInfoPtr_CleanUpNativeData_Public_Abstract_Virtual_New_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomMarshaler>.NativeClassPtr, 100672029);
			ICustomMarshaler.NativeMethodInfoPtr_CleanUpManagedData_Public_Abstract_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomMarshaler>.NativeClassPtr, 100672030);
			ICustomMarshaler.NativeMethodInfoPtr_GetNativeDataSize_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomMarshaler>.NativeClassPtr, 100672031);
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x000068BA File Offset: 0x00004ABA
		public ICustomMarshaler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040036C0 RID: 14016
		private static readonly IntPtr NativeMethodInfoPtr_MarshalNativeToManaged_Public_Abstract_Virtual_New_Object_IntPtr_0;

		// Token: 0x040036C1 RID: 14017
		private static readonly IntPtr NativeMethodInfoPtr_MarshalManagedToNative_Public_Abstract_Virtual_New_IntPtr_Object_0;

		// Token: 0x040036C2 RID: 14018
		private static readonly IntPtr NativeMethodInfoPtr_CleanUpNativeData_Public_Abstract_Virtual_New_Void_IntPtr_0;

		// Token: 0x040036C3 RID: 14019
		private static readonly IntPtr NativeMethodInfoPtr_CleanUpManagedData_Public_Abstract_Virtual_New_Void_Object_0;

		// Token: 0x040036C4 RID: 14020
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeDataSize_Public_Abstract_Virtual_New_Int32_0;
	}
}
