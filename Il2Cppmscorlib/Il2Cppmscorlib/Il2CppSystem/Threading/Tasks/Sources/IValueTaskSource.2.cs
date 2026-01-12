using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Threading.Tasks.Sources
{
	// Token: 0x0200033D RID: 829
	public class IValueTaskSource<TResult> : Il2CppObjectBase
	{
		// Token: 0x060026C8 RID: 9928 RVA: 0x000DD5F0 File Offset: 0x000DB7F0
		[CallerCount(0)]
		public unsafe virtual ValueTaskSourceStatus GetStatus(short token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IValueTaskSource<TResult>.NativeMethodInfoPtr_GetStatus_Public_Abstract_Virtual_New_ValueTaskSourceStatus_Int16_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x000DD660 File Offset: 0x000DB860
		[CallerCount(0)]
		public unsafe virtual void OnCompleted(Action<Object> continuation, Object state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IValueTaskSource<TResult>.NativeMethodInfoPtr_OnCompleted_Public_Abstract_Virtual_New_Void_Action_1_Object_Object_Int16_ValueTaskSourceOnCompletedFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x000DD704 File Offset: 0x000DB904
		[CallerCount(0)]
		public unsafe virtual TResult GetResult(short token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IValueTaskSource<TResult>.NativeMethodInfoPtr_GetResult_Public_Abstract_Virtual_New_TResult_Int16_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x000DD770 File Offset: 0x000DB970
		// Note: this type is marked as 'beforefieldinit'.
		static IValueTaskSource()
		{
			Il2CppClassPointerStore<IValueTaskSource<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks.Sources", "IValueTaskSource`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IValueTaskSource<TResult>.NativeMethodInfoPtr_GetStatus_Public_Abstract_Virtual_New_ValueTaskSourceStatus_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IValueTaskSource<TResult>>.NativeClassPtr, 100668896);
			IValueTaskSource<TResult>.NativeMethodInfoPtr_OnCompleted_Public_Abstract_Virtual_New_Void_Action_1_Object_Object_Int16_ValueTaskSourceOnCompletedFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IValueTaskSource<TResult>>.NativeClassPtr, 100668897);
			IValueTaskSource<TResult>.NativeMethodInfoPtr_GetResult_Public_Abstract_Virtual_New_TResult_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IValueTaskSource<TResult>>.NativeClassPtr, 100668898);
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x000068BA File Offset: 0x00004ABA
		public IValueTaskSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002353 RID: 9043
		private static readonly IntPtr NativeMethodInfoPtr_GetStatus_Public_Abstract_Virtual_New_ValueTaskSourceStatus_Int16_0;

		// Token: 0x04002354 RID: 9044
		private static readonly IntPtr NativeMethodInfoPtr_OnCompleted_Public_Abstract_Virtual_New_Void_Action_1_Object_Object_Int16_ValueTaskSourceOnCompletedFlags_0;

		// Token: 0x04002355 RID: 9045
		private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_Abstract_Virtual_New_TResult_Int16_0;
	}
}
