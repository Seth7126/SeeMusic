using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Xml
{
	// Token: 0x0200002F RID: 47
	public class IDtdParserAdapterV1 : Il2CppObjectBase
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00011458 File Offset: 0x0000F658
		public unsafe virtual bool V1CompatibilityMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDtdParserAdapterV1.NativeMethodInfoPtr_get_V1CompatibilityMode_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600030D RID: 781 RVA: 0x000114B4 File Offset: 0x0000F6B4
		public unsafe virtual bool Normalization
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDtdParserAdapterV1.NativeMethodInfoPtr_get_Normalization_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00011510 File Offset: 0x0000F710
		public unsafe virtual bool Namespaces
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDtdParserAdapterV1.NativeMethodInfoPtr_get_Namespaces_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0001156C File Offset: 0x0000F76C
		// Note: this type is marked as 'beforefieldinit'.
		static IDtdParserAdapterV1()
		{
			Il2CppClassPointerStore<IDtdParserAdapterV1>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "IDtdParserAdapterV1");
			IDtdParserAdapterV1.NativeMethodInfoPtr_get_V1CompatibilityMode_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDtdParserAdapterV1>.NativeClassPtr, 100663668);
			IDtdParserAdapterV1.NativeMethodInfoPtr_get_Normalization_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDtdParserAdapterV1>.NativeClassPtr, 100663669);
			IDtdParserAdapterV1.NativeMethodInfoPtr_get_Namespaces_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDtdParserAdapterV1>.NativeClassPtr, 100663670);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000F896 File Offset: 0x0000DA96
		public IDtdParserAdapterV1(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeMethodInfoPtr_get_V1CompatibilityMode_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeMethodInfoPtr_get_Normalization_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespaces_Public_Abstract_Virtual_New_get_Boolean_0;
	}
}
