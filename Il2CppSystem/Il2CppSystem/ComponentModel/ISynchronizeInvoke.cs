using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x0200028F RID: 655
	public class ISynchronizeInvoke : Il2CppObjectBase
	{
		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x060026F3 RID: 9971 RVA: 0x000C1CE8 File Offset: 0x000BFEE8
		public unsafe virtual bool InvokeRequired
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISynchronizeInvoke.NativeMethodInfoPtr_get_InvokeRequired_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x000C1D44 File Offset: 0x000BFF44
		[CallerCount(0)]
		public unsafe virtual IAsyncResult BeginInvoke(Delegate method, Il2CppReferenceArray<Object> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISynchronizeInvoke.NativeMethodInfoPtr_BeginInvoke_Public_Abstract_Virtual_New_IAsyncResult_Delegate_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x000C1DD4 File Offset: 0x000BFFD4
		[CallerCount(0)]
		public unsafe virtual Object Invoke(Delegate method, Il2CppReferenceArray<Object> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISynchronizeInvoke.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Object_Delegate_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x000C1E64 File Offset: 0x000C0064
		// Note: this type is marked as 'beforefieldinit'.
		static ISynchronizeInvoke()
		{
			Il2CppClassPointerStore<ISynchronizeInvoke>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ISynchronizeInvoke");
			ISynchronizeInvoke.NativeMethodInfoPtr_get_InvokeRequired_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISynchronizeInvoke>.NativeClassPtr, 100667909);
			ISynchronizeInvoke.NativeMethodInfoPtr_BeginInvoke_Public_Abstract_Virtual_New_IAsyncResult_Delegate_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISynchronizeInvoke>.NativeClassPtr, 100667910);
			ISynchronizeInvoke.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Object_Delegate_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISynchronizeInvoke>.NativeClassPtr, 100667911);
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x00014B1A File Offset: 0x00012D1A
		public ISynchronizeInvoke(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001EFC RID: 7932
		private static readonly IntPtr NativeMethodInfoPtr_get_InvokeRequired_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04001EFD RID: 7933
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Abstract_Virtual_New_IAsyncResult_Delegate_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04001EFE RID: 7934
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Object_Delegate_Il2CppReferenceArray_1_Object_0;
	}
}
