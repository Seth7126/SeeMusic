using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000028 RID: 40
	public class DependencyTree : Object
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x000051C0 File Offset: 0x000033C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159841, XrefRangeEnd = 1159871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DependencyTree()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DependencyTree>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTree.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000520C File Offset: 0x0000340C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 949040, RefRangeEnd = 949042, XrefRangeStart = 949040, XrefRangeEnd = 949042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DependencyTree(Dictionary<int, IInitializablePackage> packageToInstance, Dictionary<int, int> componentToPackage, Dictionary<int, List<int>> packageToComponentDependencies, Dictionary<int, IServiceComponent> componentToInstance)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DependencyTree>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(packageToInstance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(componentToPackage);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(packageToComponentDependencies);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(componentToInstance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTree.NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_Int32_IInitializablePackage_Dictionary_2_Int32_Int32_Dictionary_2_Int32_List_1_Int32_Dictionary_2_Int32_IServiceComponent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000052B8 File Offset: 0x000034B8
		// Note: this type is marked as 'beforefieldinit'.
		static DependencyTree()
		{
			Il2CppClassPointerStore<DependencyTree>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "DependencyTree");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DependencyTree>.NativeClassPtr);
			DependencyTree.NativeFieldInfoPtr_PackageTypeHashToInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DependencyTree>.NativeClassPtr, "PackageTypeHashToInstance");
			DependencyTree.NativeFieldInfoPtr_ComponentTypeHashToPackageTypeHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DependencyTree>.NativeClassPtr, "ComponentTypeHashToPackageTypeHash");
			DependencyTree.NativeFieldInfoPtr_PackageTypeHashToComponentTypeHashDependencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DependencyTree>.NativeClassPtr, "PackageTypeHashToComponentTypeHashDependencies");
			DependencyTree.NativeFieldInfoPtr_ComponentTypeHashToInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DependencyTree>.NativeClassPtr, "ComponentTypeHashToInstance");
			DependencyTree.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTree>.NativeClassPtr, 100663360);
			DependencyTree.NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_Int32_IInitializablePackage_Dictionary_2_Int32_Int32_Dictionary_2_Int32_List_1_Int32_Dictionary_2_Int32_IServiceComponent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTree>.NativeClassPtr, 100663361);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00002E68 File Offset: 0x00001068
		public DependencyTree(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005360 File Offset: 0x00003560
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00005394 File Offset: 0x00003594
		public unsafe Dictionary<int, IInitializablePackage> PackageTypeHashToInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTree.NativeFieldInfoPtr_PackageTypeHashToInstance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, IInitializablePackage>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTree.NativeFieldInfoPtr_PackageTypeHashToInstance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000053BC File Offset: 0x000035BC
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000053F0 File Offset: 0x000035F0
		public unsafe Dictionary<int, int> ComponentTypeHashToPackageTypeHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTree.NativeFieldInfoPtr_ComponentTypeHashToPackageTypeHash);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTree.NativeFieldInfoPtr_ComponentTypeHashToPackageTypeHash), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005418 File Offset: 0x00003618
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x0000544C File Offset: 0x0000364C
		public unsafe Dictionary<int, List<int>> PackageTypeHashToComponentTypeHashDependencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTree.NativeFieldInfoPtr_PackageTypeHashToComponentTypeHashDependencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, List<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTree.NativeFieldInfoPtr_PackageTypeHashToComponentTypeHashDependencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005474 File Offset: 0x00003674
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x000054A8 File Offset: 0x000036A8
		public unsafe Dictionary<int, IServiceComponent> ComponentTypeHashToInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTree.NativeFieldInfoPtr_ComponentTypeHashToInstance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, IServiceComponent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTree.NativeFieldInfoPtr_ComponentTypeHashToInstance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr_PackageTypeHashToInstance;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_ComponentTypeHashToPackageTypeHash;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_PackageTypeHashToComponentTypeHashDependencies;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_ComponentTypeHashToInstance;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_Int32_IInitializablePackage_Dictionary_2_Int32_Int32_Dictionary_2_Int32_List_1_Int32_Dictionary_2_Int32_IServiceComponent_0;
	}
}
