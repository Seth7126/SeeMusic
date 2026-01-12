using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading.Tasks;

namespace Function.Graph
{
	// Token: 0x0200004E RID: 78
	public class IGraphClient : Il2CppObjectBase
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000D7F4 File Offset: 0x0000B9F4
		public unsafe virtual string Id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGraphClient.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000D84C File Offset: 0x0000BA4C
		[CallerCount(0)]
		public unsafe virtual Task<T> Query<T>(string query, string key, Dictionary<string, Object> variables = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(query);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(variables);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGraphClient.MethodInfoStoreGeneric_Query_Public_Abstract_Virtual_New_Task_1_T_String_String_Dictionary_2_String_Object_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000D8F4 File Offset: 0x0000BAF4
		[CallerCount(0)]
		public unsafe virtual Task<MemoryStream> Download(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGraphClient.NativeMethodInfoPtr_Download_Public_Abstract_Virtual_New_Task_1_MemoryStream_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MemoryStream>>(intPtr3) : null;
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000D96C File Offset: 0x0000BB6C
		[CallerCount(0)]
		public unsafe virtual Task Upload(Stream stream, string url, string mime = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGraphClient.NativeMethodInfoPtr_Upload_Public_Abstract_Virtual_New_Task_Stream_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000DA14 File Offset: 0x0000BC14
		// Note: this type is marked as 'beforefieldinit'.
		static IGraphClient()
		{
			Il2CppClassPointerStore<IGraphClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Graph", "IGraphClient");
			IGraphClient.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGraphClient>.NativeClassPtr, 100663430);
			IGraphClient.NativeMethodInfoPtr_Query_Public_Abstract_Virtual_New_Task_1_T_String_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGraphClient>.NativeClassPtr, 100663431);
			IGraphClient.NativeMethodInfoPtr_Download_Public_Abstract_Virtual_New_Task_1_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGraphClient>.NativeClassPtr, 100663432);
			IGraphClient.NativeMethodInfoPtr_Upload_Public_Abstract_Virtual_New_Task_Stream_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGraphClient>.NativeClassPtr, 100663433);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000DA8A File Offset: 0x0000BC8A
		public IGraphClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_Query_Public_Abstract_Virtual_New_Task_1_T_String_String_Dictionary_2_String_Object_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_Download_Public_Abstract_Virtual_New_Task_1_MemoryStream_String_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_Upload_Public_Abstract_Virtual_New_Task_Stream_String_String_0;

		// Token: 0x0200004F RID: 79
		private sealed class MethodInfoStoreGeneric_Query_Public_Abstract_Virtual_New_Task_1_T_String_String_Dictionary_2_String_Object_0<T>
		{
			// Token: 0x040001BD RID: 445
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IGraphClient.NativeMethodInfoPtr_Query_Public_Abstract_Virtual_New_Task_1_T_String_String_Dictionary_2_String_Object_0, Il2CppClassPointerStore<IGraphClient>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
