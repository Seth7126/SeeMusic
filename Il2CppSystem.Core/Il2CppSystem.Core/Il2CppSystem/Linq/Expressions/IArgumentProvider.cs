using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000F1 RID: 241
	public class IArgumentProvider : Il2CppObjectBase
	{
		// Token: 0x0600089A RID: 2202 RVA: 0x00039A38 File Offset: 0x00037C38
		[CallerCount(0)]
		public unsafe virtual Expression GetArgument(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IArgumentProvider.NativeMethodInfoPtr_GetArgument_Public_Abstract_Virtual_New_Expression_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x00039AAC File Offset: 0x00037CAC
		public unsafe virtual int ArgumentCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IArgumentProvider.NativeMethodInfoPtr_get_ArgumentCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00039B08 File Offset: 0x00037D08
		// Note: this type is marked as 'beforefieldinit'.
		static IArgumentProvider()
		{
			Il2CppClassPointerStore<IArgumentProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "IArgumentProvider");
			IArgumentProvider.NativeMethodInfoPtr_GetArgument_Public_Abstract_Virtual_New_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IArgumentProvider>.NativeClassPtr, 100664447);
			IArgumentProvider.NativeMethodInfoPtr_get_ArgumentCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IArgumentProvider>.NativeClassPtr, 100664448);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0000ADE5 File Offset: 0x00008FE5
		public IArgumentProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000688 RID: 1672
		private static readonly IntPtr NativeMethodInfoPtr_GetArgument_Public_Abstract_Virtual_New_Expression_Int32_0;

		// Token: 0x04000689 RID: 1673
		private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentCount_Public_Abstract_Virtual_New_get_Int32_0;
	}
}
