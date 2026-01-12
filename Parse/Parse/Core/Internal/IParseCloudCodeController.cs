using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000108 RID: 264
	public class IParseCloudCodeController : Il2CppObjectBase
	{
		// Token: 0x060009CB RID: 2507 RVA: 0x00033ADC File Offset: 0x00031CDC
		[CallerCount(0)]
		public unsafe virtual Task<T> CallFunctionAsync<T>(string name, IDictionary<string, Object> parameters, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCloudCodeController.MethodInfoStoreGeneric_CallFunctionAsync_Public_Abstract_Virtual_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00033BA1 File Offset: 0x00031DA1
		// Note: this type is marked as 'beforefieldinit'.
		static IParseCloudCodeController()
		{
			Il2CppClassPointerStore<IParseCloudCodeController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseCloudCodeController");
			IParseCloudCodeController.NativeMethodInfoPtr_CallFunctionAsync_Public_Abstract_Virtual_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCloudCodeController>.NativeClassPtr, 100664474);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseCloudCodeController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006B6 RID: 1718
		private static readonly IntPtr NativeMethodInfoPtr_CallFunctionAsync_Public_Abstract_Virtual_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0;

		// Token: 0x02000109 RID: 265
		private sealed class MethodInfoStoreGeneric_CallFunctionAsync_Public_Abstract_Virtual_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0<T>
		{
			// Token: 0x040006B7 RID: 1719
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IParseCloudCodeController.NativeMethodInfoPtr_CallFunctionAsync_Public_Abstract_Virtual_New_Task_1_T_String_IDictionary_2_String_Object_String_CancellationToken_0, Il2CppClassPointerStore<IParseCloudCodeController>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
