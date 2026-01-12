using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000032 RID: 50
	public class ICodeHashGenerator : Il2CppObjectBase
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0001B4A8 File Offset: 0x000196A8
		public unsafe virtual HashGeneratorResult LastResult
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICodeHashGenerator.NativeMethodInfoPtr_get_LastResult_Public_Abstract_Virtual_New_get_HashGeneratorResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashGeneratorResult>(intPtr3) : null;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0001B50C File Offset: 0x0001970C
		public unsafe virtual bool IsBusy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICodeHashGenerator.NativeMethodInfoPtr_get_IsBusy_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001B568 File Offset: 0x00019768
		[CallerCount(0)]
		public unsafe virtual ICodeHashGenerator Generate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICodeHashGenerator.NativeMethodInfoPtr_Generate_Public_Abstract_Virtual_New_ICodeHashGenerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICodeHashGenerator>(intPtr3) : null;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001B5CC File Offset: 0x000197CC
		// Note: this type is marked as 'beforefieldinit'.
		static ICodeHashGenerator()
		{
			Il2CppClassPointerStore<ICodeHashGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Genuine.CodeHash", "ICodeHashGenerator");
			ICodeHashGenerator.NativeMethodInfoPtr_get_LastResult_Public_Abstract_Virtual_New_get_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICodeHashGenerator>.NativeClassPtr, 100664169);
			ICodeHashGenerator.NativeMethodInfoPtr_get_IsBusy_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICodeHashGenerator>.NativeClassPtr, 100664170);
			ICodeHashGenerator.NativeMethodInfoPtr_Generate_Public_Abstract_Virtual_New_ICodeHashGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICodeHashGenerator>.NativeClassPtr, 100664171);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00006D24 File Offset: 0x00004F24
		public ICodeHashGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeMethodInfoPtr_get_LastResult_Public_Abstract_Virtual_New_get_HashGeneratorResult_0;

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBusy_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_Abstract_Virtual_New_ICodeHashGenerator_0;
	}
}
