using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Data
{
	// Token: 0x0200006A RID: 106
	public class IFilter : Il2CppObjectBase
	{
		// Token: 0x06000941 RID: 2369 RVA: 0x00037188 File Offset: 0x00035388
		[CallerCount(0)]
		public unsafe virtual bool Invoke(DataRow row, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFilter.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Boolean_DataRow_DataRowVersion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0003720D File Offset: 0x0003540D
		// Note: this type is marked as 'beforefieldinit'.
		static IFilter()
		{
			Il2CppClassPointerStore<IFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "IFilter");
			IFilter.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Boolean_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFilter>.NativeClassPtr, 100664758);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0003723C File Offset: 0x0003543C
		public IFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007D1 RID: 2001
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Boolean_DataRow_DataRowVersion_0;
	}
}
