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
	// Token: 0x02000148 RID: 328
	public class IParseQueryController : Il2CppObjectBase
	{
		// Token: 0x06000C95 RID: 3221 RVA: 0x000428EC File Offset: 0x00040AEC
		[CallerCount(0)]
		public unsafe virtual Task<IEnumerable<IObjectState>> FindAsync<T>(ParseQuery<T> query, ParseUser user, CancellationToken cancellationToken) where T : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(user);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseQueryController.MethodInfoStoreGeneric_FindAsync_Public_Abstract_Virtual_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<IObjectState>>>(intPtr3) : null;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x0004299C File Offset: 0x00040B9C
		[CallerCount(0)]
		public unsafe virtual Task<int> CountAsync<T>(ParseQuery<T> query, ParseUser user, CancellationToken cancellationToken) where T : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(user);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseQueryController.MethodInfoStoreGeneric_CountAsync_Public_Abstract_Virtual_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00042A4C File Offset: 0x00040C4C
		[CallerCount(0)]
		public unsafe virtual Task<IObjectState> FirstAsync<T>(ParseQuery<T> query, ParseUser user, CancellationToken cancellationToken) where T : ParseObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(user);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseQueryController.MethodInfoStoreGeneric_FirstAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00042AFC File Offset: 0x00040CFC
		// Note: this type is marked as 'beforefieldinit'.
		static IParseQueryController()
		{
			Il2CppClassPointerStore<IParseQueryController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseQueryController");
			IParseQueryController.NativeMethodInfoPtr_FindAsync_Public_Abstract_Virtual_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseQueryController>.NativeClassPtr, 100664838);
			IParseQueryController.NativeMethodInfoPtr_CountAsync_Public_Abstract_Virtual_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseQueryController>.NativeClassPtr, 100664839);
			IParseQueryController.NativeMethodInfoPtr_FirstAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseQueryController>.NativeClassPtr, 100664840);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseQueryController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeMethodInfoPtr_FindAsync_Public_Abstract_Virtual_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeMethodInfoPtr_CountAsync_Public_Abstract_Virtual_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeMethodInfoPtr_FirstAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0;

		// Token: 0x02000149 RID: 329
		private sealed class MethodInfoStoreGeneric_FindAsync_Public_Abstract_Virtual_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0<T>
		{
			// Token: 0x04000890 RID: 2192
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IParseQueryController.NativeMethodInfoPtr_FindAsync_Public_Abstract_Virtual_New_Task_1_IEnumerable_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0, Il2CppClassPointerStore<IParseQueryController>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200014A RID: 330
		private sealed class MethodInfoStoreGeneric_CountAsync_Public_Abstract_Virtual_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0<T>
		{
			// Token: 0x04000891 RID: 2193
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IParseQueryController.NativeMethodInfoPtr_CountAsync_Public_Abstract_Virtual_New_Task_1_Int32_ParseQuery_1_T_ParseUser_CancellationToken_0, Il2CppClassPointerStore<IParseQueryController>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200014B RID: 331
		private sealed class MethodInfoStoreGeneric_FirstAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0<T>
		{
			// Token: 0x04000892 RID: 2194
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IParseQueryController.NativeMethodInfoPtr_FirstAsync_Public_Abstract_Virtual_New_Task_1_IObjectState_ParseQuery_1_T_ParseUser_CancellationToken_0, Il2CppClassPointerStore<IParseQueryController>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
