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

namespace NatML.API.Graph
{
	// Token: 0x0200006B RID: 107
	public class IGraphClient : Il2CppObjectBase
	{
		// Token: 0x0600051F RID: 1311 RVA: 0x00017AFC File Offset: 0x00015CFC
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

		// Token: 0x06000520 RID: 1312 RVA: 0x00017BA4 File Offset: 0x00015DA4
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

		// Token: 0x06000521 RID: 1313 RVA: 0x00017C1C File Offset: 0x00015E1C
		[CallerCount(0)]
		public unsafe virtual Task Upload(MemoryStream stream, string url, string mime = null)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGraphClient.NativeMethodInfoPtr_Upload_Public_Abstract_Virtual_New_Task_MemoryStream_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00017CC4 File Offset: 0x00015EC4
		// Note: this type is marked as 'beforefieldinit'.
		static IGraphClient()
		{
			Il2CppClassPointerStore<IGraphClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Graph", "IGraphClient");
			IGraphClient.NativeMethodInfoPtr_Query_Public_Abstract_Virtual_New_Task_1_T_String_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGraphClient>.NativeClassPtr, 100663684);
			IGraphClient.NativeMethodInfoPtr_Download_Public_Abstract_Virtual_New_Task_1_MemoryStream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGraphClient>.NativeClassPtr, 100663685);
			IGraphClient.NativeMethodInfoPtr_Upload_Public_Abstract_Virtual_New_Task_MemoryStream_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGraphClient>.NativeClassPtr, 100663686);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00002501 File Offset: 0x00000701
		public IGraphClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_Query_Public_Abstract_Virtual_New_Task_1_T_String_String_Dictionary_2_String_Object_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_Download_Public_Abstract_Virtual_New_Task_1_MemoryStream_String_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_Upload_Public_Abstract_Virtual_New_Task_MemoryStream_String_String_0;

		// Token: 0x0200006C RID: 108
		private sealed class MethodInfoStoreGeneric_Query_Public_Abstract_Virtual_New_Task_1_T_String_String_Dictionary_2_String_Object_0<T>
		{
			// Token: 0x0400031C RID: 796
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IGraphClient.NativeMethodInfoPtr_Query_Public_Abstract_Virtual_New_Task_1_T_String_String_Dictionary_2_String_Object_0, Il2CppClassPointerStore<IGraphClient>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
