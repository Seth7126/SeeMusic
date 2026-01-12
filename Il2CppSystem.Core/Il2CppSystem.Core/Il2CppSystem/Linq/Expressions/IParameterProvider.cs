using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000F2 RID: 242
	public class IParameterProvider : Il2CppObjectBase
	{
		// Token: 0x0600089E RID: 2206 RVA: 0x00039B58 File Offset: 0x00037D58
		[CallerCount(0)]
		public unsafe virtual ParameterExpression GetParameter(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParameterProvider.NativeMethodInfoPtr_GetParameter_Public_Abstract_Virtual_New_ParameterExpression_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00039BCC File Offset: 0x00037DCC
		public unsafe virtual int ParameterCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParameterProvider.NativeMethodInfoPtr_get_ParameterCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00039C28 File Offset: 0x00037E28
		// Note: this type is marked as 'beforefieldinit'.
		static IParameterProvider()
		{
			Il2CppClassPointerStore<IParameterProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "IParameterProvider");
			IParameterProvider.NativeMethodInfoPtr_GetParameter_Public_Abstract_Virtual_New_ParameterExpression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParameterProvider>.NativeClassPtr, 100664449);
			IParameterProvider.NativeMethodInfoPtr_get_ParameterCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParameterProvider>.NativeClassPtr, 100664450);
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0000ADE5 File Offset: 0x00008FE5
		public IParameterProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400068A RID: 1674
		private static readonly IntPtr NativeMethodInfoPtr_GetParameter_Public_Abstract_Virtual_New_ParameterExpression_Int32_0;

		// Token: 0x0400068B RID: 1675
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterCount_Public_Abstract_Virtual_New_get_Int32_0;
	}
}
