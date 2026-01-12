using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Threading.Tasks.Sources
{
	// Token: 0x0200033C RID: 828
	public class IValueTaskSource : Il2CppObjectBase
	{
		// Token: 0x060026C3 RID: 9923 RVA: 0x000DD418 File Offset: 0x000DB618
		[CallerCount(0)]
		public unsafe virtual ValueTaskSourceStatus GetStatus(short token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IValueTaskSource.NativeMethodInfoPtr_GetStatus_Public_Abstract_Virtual_New_ValueTaskSourceStatus_Int16_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x000DD488 File Offset: 0x000DB688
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IValueTaskSource.NativeMethodInfoPtr_OnCompleted_Public_Abstract_Virtual_New_Void_Action_1_Object_Object_Int16_ValueTaskSourceOnCompletedFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x000DD52C File Offset: 0x000DB72C
		[CallerCount(0)]
		public unsafe virtual void GetResult(short token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IValueTaskSource.NativeMethodInfoPtr_GetResult_Public_Abstract_Virtual_New_Void_Int16_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x000DD58C File Offset: 0x000DB78C
		// Note: this type is marked as 'beforefieldinit'.
		static IValueTaskSource()
		{
			Il2CppClassPointerStore<IValueTaskSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks.Sources", "IValueTaskSource");
			IValueTaskSource.NativeMethodInfoPtr_GetStatus_Public_Abstract_Virtual_New_ValueTaskSourceStatus_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IValueTaskSource>.NativeClassPtr, 100668893);
			IValueTaskSource.NativeMethodInfoPtr_OnCompleted_Public_Abstract_Virtual_New_Void_Action_1_Object_Object_Int16_ValueTaskSourceOnCompletedFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IValueTaskSource>.NativeClassPtr, 100668894);
			IValueTaskSource.NativeMethodInfoPtr_GetResult_Public_Abstract_Virtual_New_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IValueTaskSource>.NativeClassPtr, 100668895);
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x000068BA File Offset: 0x00004ABA
		public IValueTaskSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002350 RID: 9040
		private static readonly IntPtr NativeMethodInfoPtr_GetStatus_Public_Abstract_Virtual_New_ValueTaskSourceStatus_Int16_0;

		// Token: 0x04002351 RID: 9041
		private static readonly IntPtr NativeMethodInfoPtr_OnCompleted_Public_Abstract_Virtual_New_Void_Action_1_Object_Object_Int16_ValueTaskSourceOnCompletedFlags_0;

		// Token: 0x04002352 RID: 9042
		private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_Abstract_Virtual_New_Void_Int16_0;
	}
}
