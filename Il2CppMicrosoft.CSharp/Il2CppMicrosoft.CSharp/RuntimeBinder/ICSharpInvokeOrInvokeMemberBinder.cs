using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x0200001D RID: 29
	public class ICSharpInvokeOrInvokeMemberBinder : Il2CppObjectBase
	{
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00009130 File Offset: 0x00007330
		public unsafe virtual bool StaticCall
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICSharpInvokeOrInvokeMemberBinder.NativeMethodInfoPtr_get_StaticCall_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000918C File Offset: 0x0000738C
		public unsafe virtual bool ResultDiscarded
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICSharpInvokeOrInvokeMemberBinder.NativeMethodInfoPtr_get_ResultDiscarded_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000091E8 File Offset: 0x000073E8
		public unsafe virtual CSharpCallFlags Flags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICSharpInvokeOrInvokeMemberBinder.NativeMethodInfoPtr_get_Flags_Public_Abstract_Virtual_New_get_CSharpCallFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00009244 File Offset: 0x00007444
		public unsafe virtual Il2CppReferenceArray<Type> TypeArguments
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICSharpInvokeOrInvokeMemberBinder.NativeMethodInfoPtr_get_TypeArguments_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000092A8 File Offset: 0x000074A8
		// Note: this type is marked as 'beforefieldinit'.
		static ICSharpInvokeOrInvokeMemberBinder()
		{
			Il2CppClassPointerStore<ICSharpInvokeOrInvokeMemberBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "ICSharpInvokeOrInvokeMemberBinder");
			ICSharpInvokeOrInvokeMemberBinder.NativeMethodInfoPtr_get_StaticCall_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICSharpInvokeOrInvokeMemberBinder>.NativeClassPtr, 100663473);
			ICSharpInvokeOrInvokeMemberBinder.NativeMethodInfoPtr_get_ResultDiscarded_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICSharpInvokeOrInvokeMemberBinder>.NativeClassPtr, 100663474);
			ICSharpInvokeOrInvokeMemberBinder.NativeMethodInfoPtr_get_Flags_Public_Abstract_Virtual_New_get_CSharpCallFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICSharpInvokeOrInvokeMemberBinder>.NativeClassPtr, 100663475);
			ICSharpInvokeOrInvokeMemberBinder.NativeMethodInfoPtr_get_TypeArguments_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICSharpInvokeOrInvokeMemberBinder>.NativeClassPtr, 100663476);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00009126 File Offset: 0x00007326
		public ICSharpInvokeOrInvokeMemberBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_get_StaticCall_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_get_ResultDiscarded_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Public_Abstract_Virtual_New_get_CSharpCallFlags_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeArguments_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Type_0;
	}
}
