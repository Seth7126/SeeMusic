using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppSystem.Dynamic
{
	// Token: 0x02000342 RID: 834
	public class IDynamicMetaObjectProvider : Il2CppObjectBase
	{
		// Token: 0x06001BB4 RID: 7092 RVA: 0x0009AE84 File Offset: 0x00099084
		[CallerCount(0)]
		public unsafe virtual DynamicMetaObject GetMetaObject(Expression parameter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDynamicMetaObjectProvider.NativeMethodInfoPtr_GetMetaObject_Public_Abstract_Virtual_New_DynamicMetaObject_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x0009AEFC File Offset: 0x000990FC
		// Note: this type is marked as 'beforefieldinit'.
		static IDynamicMetaObjectProvider()
		{
			Il2CppClassPointerStore<IDynamicMetaObjectProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic", "IDynamicMetaObjectProvider");
			IDynamicMetaObjectProvider.NativeMethodInfoPtr_GetMetaObject_Public_Abstract_Virtual_New_DynamicMetaObject_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDynamicMetaObjectProvider>.NativeClassPtr, 100666703);
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x0000ADE5 File Offset: 0x00008FE5
		public IDynamicMetaObjectProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012A6 RID: 4774
		private static readonly IntPtr NativeMethodInfoPtr_GetMetaObject_Public_Abstract_Virtual_New_DynamicMetaObject_Expression_0;
	}
}
