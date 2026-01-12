using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ImaginationOverflow.UniversalFileAssociation
{
	// Token: 0x02000002 RID: 2
	public class FileAssociationProviderFactory : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1182995, RefRangeEnd = 1182996, XrefRangeStart = 1182989, XrefRangeEnd = 1182995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IFileProvider GetProvider(bool isSteamBuild)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isSteamBuild;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationProviderFactory.NativeMethodInfoPtr_GetProvider_Public_IFileProvider_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFileProvider>(intPtr3) : null;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020B8 File Offset: 0x000002B8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileAssociationProviderFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileAssociationProviderFactory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationProviderFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002104 File Offset: 0x00000304
		// Note: this type is marked as 'beforefieldinit'.
		static FileAssociationProviderFactory()
		{
			Il2CppClassPointerStore<FileAssociationProviderFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Platform.dll", "ImaginationOverflow.UniversalFileAssociation", "FileAssociationProviderFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileAssociationProviderFactory>.NativeClassPtr);
			FileAssociationProviderFactory.NativeFieldInfoPtr_DeferredExePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationProviderFactory>.NativeClassPtr, "DeferredExePath");
			FileAssociationProviderFactory.NativeMethodInfoPtr_GetProvider_Public_IFileProvider_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationProviderFactory>.NativeClassPtr, 100663297);
			FileAssociationProviderFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationProviderFactory>.NativeClassPtr, 100663298);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002170 File Offset: 0x00000370
		public FileAssociationProviderFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000217C File Offset: 0x0000037C
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000219C File Offset: 0x0000039C
		public unsafe static string DeferredExePath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileAssociationProviderFactory.NativeFieldInfoPtr_DeferredExePath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileAssociationProviderFactory.NativeFieldInfoPtr_DeferredExePath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_DeferredExePath;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_GetProvider_Public_IFileProvider_Boolean_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
