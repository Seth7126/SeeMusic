using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace ForieroEngine.Pooling.Concurrent
{
	// Token: 0x020000A7 RID: 167
	public class IRecycler : Il2CppObjectBase
	{
		// Token: 0x060004C0 RID: 1216 RVA: 0x000170E8 File Offset: 0x000152E8
		[CallerCount(0)]
		public unsafe virtual IRecyclable Acquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecycler.NativeMethodInfoPtr_Acquire_Public_Abstract_Virtual_New_IRecyclable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRecyclable>(intPtr3) : null;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001714C File Offset: 0x0001534C
		[CallerCount(0)]
		public unsafe virtual void Release(IRecyclable instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecycler.NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_IRecyclable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x000171B0 File Offset: 0x000153B0
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecycler.NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0001720C File Offset: 0x0001540C
		public unsafe virtual int AvailableCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecycler.NativeMethodInfoPtr_get_AvailableCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00017268 File Offset: 0x00015468
		public unsafe virtual int InUseCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecycler.NativeMethodInfoPtr_get_InUseCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000172C4 File Offset: 0x000154C4
		// Note: this type is marked as 'beforefieldinit'.
		static IRecycler()
		{
			Il2CppClassPointerStore<IRecycler>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Pooling.Concurrent", "IRecycler");
			IRecycler.NativeMethodInfoPtr_Acquire_Public_Abstract_Virtual_New_IRecyclable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecycler>.NativeClassPtr, 100663754);
			IRecycler.NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_IRecyclable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecycler>.NativeClassPtr, 100663755);
			IRecycler.NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecycler>.NativeClassPtr, 100663756);
			IRecycler.NativeMethodInfoPtr_get_AvailableCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecycler>.NativeClassPtr, 100663757);
			IRecycler.NativeMethodInfoPtr_get_InUseCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecycler>.NativeClassPtr, 100663758);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0000BB70 File Offset: 0x00009D70
		public IRecycler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_Abstract_Virtual_New_IRecyclable_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_IRecyclable_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeMethodInfoPtr_get_AvailableCount_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_get_InUseCount_Public_Abstract_Virtual_New_get_Int32_0;
	}
}
