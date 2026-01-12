using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Common.Internal
{
	// Token: 0x020000DA RID: 218
	public class IStorageController : Il2CppObjectBase
	{
		// Token: 0x06000812 RID: 2066 RVA: 0x0002AD0C File Offset: 0x00028F0C
		[CallerCount(0)]
		public unsafe virtual Task<IStorageDictionary<string, Object>> LoadAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStorageController.NativeMethodInfoPtr_LoadAsync_Public_Abstract_Virtual_New_Task_1_IStorageDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IStorageDictionary<string, Object>>>(intPtr3) : null;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0002AD70 File Offset: 0x00028F70
		[CallerCount(0)]
		public unsafe virtual Task<IStorageDictionary<string, Object>> SaveAsync(IDictionary<string, Object> contents)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contents);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStorageController.NativeMethodInfoPtr_SaveAsync_Public_Abstract_Virtual_New_Task_1_IStorageDictionary_2_String_Object_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IStorageDictionary<string, Object>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0002ADE8 File Offset: 0x00028FE8
		// Note: this type is marked as 'beforefieldinit'.
		static IStorageController()
		{
			Il2CppClassPointerStore<IStorageController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "IStorageController");
			IStorageController.NativeMethodInfoPtr_LoadAsync_Public_Abstract_Virtual_New_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStorageController>.NativeClassPtr, 100664269);
			IStorageController.NativeMethodInfoPtr_SaveAsync_Public_Abstract_Virtual_New_Task_1_IStorageDictionary_2_String_Object_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStorageController>.NativeClassPtr, 100664270);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x000072A0 File Offset: 0x000054A0
		public IStorageController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400059A RID: 1434
		private static readonly IntPtr NativeMethodInfoPtr_LoadAsync_Public_Abstract_Virtual_New_Task_1_IStorageDictionary_2_String_Object_0;

		// Token: 0x0400059B RID: 1435
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Abstract_Virtual_New_Task_1_IStorageDictionary_2_String_Object_IDictionary_2_String_Object_0;
	}
}
