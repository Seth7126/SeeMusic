using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001D0 RID: 464
	public class NamespaceListV1Compat : NamespaceList
	{
		// Token: 0x06002195 RID: 8597 RVA: 0x000B7A78 File Offset: 0x000B5C78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 529424, RefRangeEnd = 529426, XrefRangeStart = 529423, XrefRangeEnd = 529424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamespaceListV1Compat(string namespaces, string targetNamespace)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamespaceListV1Compat>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaces);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceListV1Compat.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x000B7AF4 File Offset: 0x000B5CF4
		[CallerCount(0)]
		public unsafe override bool Allows(string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NamespaceListV1Compat.NativeMethodInfoPtr_Allows_Public_Virtual_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x000B7B68 File Offset: 0x000B5D68
		// Note: this type is marked as 'beforefieldinit'.
		static NamespaceListV1Compat()
		{
			Il2CppClassPointerStore<NamespaceListV1Compat>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "NamespaceListV1Compat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamespaceListV1Compat>.NativeClassPtr);
			NamespaceListV1Compat.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceListV1Compat>.NativeClassPtr, 100667878);
			NamespaceListV1Compat.NativeMethodInfoPtr_Allows_Public_Virtual_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceListV1Compat>.NativeClassPtr, 100667879);
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x000B7BC0 File Offset: 0x000B5DC0
		public NamespaceListV1Compat(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001A4E RID: 6734
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04001A4F RID: 6735
		private static readonly IntPtr NativeMethodInfoPtr_Allows_Public_Virtual_Boolean_String_0;
	}
}
