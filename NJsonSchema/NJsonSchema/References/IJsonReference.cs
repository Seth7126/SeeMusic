using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema.References
{
	// Token: 0x02000037 RID: 55
	public class IJsonReference : Il2CppObjectBase
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000D1FC File Offset: 0x0000B3FC
		public unsafe virtual IJsonReference ActualObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonReference.NativeMethodInfoPtr_get_ActualObject_Public_Abstract_Virtual_New_get_IJsonReference_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IJsonReference>(intPtr3) : null;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000D260 File Offset: 0x0000B460
		public unsafe virtual Object PossibleRoot
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonReference.NativeMethodInfoPtr_get_PossibleRoot_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000D2C4 File Offset: 0x0000B4C4
		// Note: this type is marked as 'beforefieldinit'.
		static IJsonReference()
		{
			Il2CppClassPointerStore<IJsonReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.References", "IJsonReference");
			IJsonReference.NativeMethodInfoPtr_get_ActualObject_Public_Abstract_Virtual_New_get_IJsonReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonReference>.NativeClassPtr, 100663555);
			IJsonReference.NativeMethodInfoPtr_get_PossibleRoot_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonReference>.NativeClassPtr, 100663556);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00002EE1 File Offset: 0x000010E1
		public IJsonReference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr_get_ActualObject_Public_Abstract_Virtual_New_get_IJsonReference_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_get_PossibleRoot_Public_Abstract_Virtual_New_get_Object_0;
	}
}
