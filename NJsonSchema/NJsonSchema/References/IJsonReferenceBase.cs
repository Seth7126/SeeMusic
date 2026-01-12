using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace NJsonSchema.References
{
	// Token: 0x02000038 RID: 56
	public class IJsonReferenceBase : Il2CppObjectBase
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000D314 File Offset: 0x0000B514
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000D36C File Offset: 0x0000B56C
		public unsafe virtual string ReferencePath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonReferenceBase.NativeMethodInfoPtr_get_ReferencePath_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonReferenceBase.NativeMethodInfoPtr_set_ReferencePath_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000D3D0 File Offset: 0x0000B5D0
		public unsafe virtual IJsonReference Reference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IJsonReferenceBase.NativeMethodInfoPtr_get_Reference_Public_Abstract_Virtual_New_get_IJsonReference_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IJsonReference>(intPtr3) : null;
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000D434 File Offset: 0x0000B634
		// Note: this type is marked as 'beforefieldinit'.
		static IJsonReferenceBase()
		{
			Il2CppClassPointerStore<IJsonReferenceBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.References", "IJsonReferenceBase");
			IJsonReferenceBase.NativeMethodInfoPtr_get_ReferencePath_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonReferenceBase>.NativeClassPtr, 100663557);
			IJsonReferenceBase.NativeMethodInfoPtr_set_ReferencePath_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonReferenceBase>.NativeClassPtr, 100663558);
			IJsonReferenceBase.NativeMethodInfoPtr_get_Reference_Public_Abstract_Virtual_New_get_IJsonReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJsonReferenceBase>.NativeClassPtr, 100663559);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00002EE1 File Offset: 0x000010E1
		public IJsonReferenceBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferencePath_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_set_ReferencePath_Public_Abstract_Virtual_New_set_Void_String_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_get_Reference_Public_Abstract_Virtual_New_get_IJsonReference_0;
	}
}
