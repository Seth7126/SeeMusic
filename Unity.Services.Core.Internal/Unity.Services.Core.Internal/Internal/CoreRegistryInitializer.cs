using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Diagnostics;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000024 RID: 36
	public class CoreRegistryInitializer : Object
	{
		// Token: 0x06000081 RID: 129 RVA: 0x000044BC File Offset: 0x000026BC
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreRegistryInitializer(CoreRegistry registry, List<int> sortedPackageTypeHashes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreRegistryInitializer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortedPackageTypeHashes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer.NativeMethodInfoPtr__ctor_Public_Void_CoreRegistry_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004538 File Offset: 0x00002738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159827, XrefRangeEnd = 1159841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<List<PackageInitializationInfo>> InitializeRegistryAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer.NativeMethodInfoPtr_InitializeRegistryAsync_Public_Task_1_List_1_PackageInitializationInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<List<PackageInitializationInfo>>>(intPtr3) : null;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004590 File Offset: 0x00002790
		// Note: this type is marked as 'beforefieldinit'.
		static CoreRegistryInitializer()
		{
			Il2CppClassPointerStore<CoreRegistryInitializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "CoreRegistryInitializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreRegistryInitializer>.NativeClassPtr);
			CoreRegistryInitializer.NativeFieldInfoPtr_m_Registry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer>.NativeClassPtr, "m_Registry");
			CoreRegistryInitializer.NativeFieldInfoPtr_m_SortedPackageTypeHashes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer>.NativeClassPtr, "m_SortedPackageTypeHashes");
			CoreRegistryInitializer.NativeMethodInfoPtr__ctor_Public_Void_CoreRegistry_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer>.NativeClassPtr, 100663350);
			CoreRegistryInitializer.NativeMethodInfoPtr_InitializeRegistryAsync_Public_Task_1_List_1_PackageInitializationInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer>.NativeClassPtr, 100663351);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002E68 File Offset: 0x00001068
		public CoreRegistryInitializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00004610 File Offset: 0x00002810
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00004644 File Offset: 0x00002844
		public unsafe CoreRegistry m_Registry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.NativeFieldInfoPtr_m_Registry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.NativeFieldInfoPtr_m_Registry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0000466C File Offset: 0x0000286C
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000046A0 File Offset: 0x000028A0
		public unsafe List<int> m_SortedPackageTypeHashes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.NativeFieldInfoPtr_m_SortedPackageTypeHashes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.NativeFieldInfoPtr_m_SortedPackageTypeHashes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeFieldInfoPtr_m_Registry;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeFieldInfoPtr_m_SortedPackageTypeHashes;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CoreRegistry_List_1_Int32_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_InitializeRegistryAsync_Public_Task_1_List_1_PackageInitializationInfo_0;

		// Token: 0x02000025 RID: 37
		[ObfuscatedName("Unity.Services.Core.Internal.CoreRegistryInitializer/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique : Object
		{
			// Token: 0x06000089 RID: 137 RVA: 0x000046C8 File Offset: 0x000028C8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600008A RID: 138 RVA: 0x00004714 File Offset: 0x00002914
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159720, XrefRangeEnd = 1159731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _InitializeRegistryAsync_g__TryInitializePackageAsync_0(IInitializablePackage package)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(package);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeMethodInfoPtr__InitializeRegistryAsync_g__TryInitializePackageAsync_0_Internal_Task_IInitializablePackage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600008B RID: 139 RVA: 0x00004784 File Offset: 0x00002984
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159731, XrefRangeEnd = 1159738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IInitializablePackage _InitializeRegistryAsync_g__GetPackageAt_1(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeMethodInfoPtr__InitializeRegistryAsync_g__GetPackageAt_1_Internal_IInitializablePackage_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInitializablePackage>(intPtr3) : null;
				}
			}

			// Token: 0x0600008C RID: 140 RVA: 0x000047EC File Offset: 0x000029EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159738, XrefRangeEnd = 1159749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _InitializeRegistryAsync_g__Fail_2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeMethodInfoPtr__InitializeRegistryAsync_g__Fail_2_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600008D RID: 141 RVA: 0x00004830 File Offset: 0x00002A30
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique()
			{
				Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreRegistryInitializer>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr);
				CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_stopwatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, "stopwatch");
				CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_field_Public_CoreRegistryInitializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, "<>4__this");
				CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_packagesInitInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, "packagesInitInfos");
				CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_failureReasons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, "failureReasons");
				CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_dependencyTree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, "dependencyTree");
				CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, 100663352);
				CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeMethodInfoPtr__InitializeRegistryAsync_g__TryInitializePackageAsync_0_Internal_Task_IInitializablePackage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, 100663353);
				CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeMethodInfoPtr__InitializeRegistryAsync_g__GetPackageAt_1_Internal_IInitializablePackage_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, 100663354);
				CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeMethodInfoPtr__InitializeRegistryAsync_g__Fail_2_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, 100663355);
			}

			// Token: 0x0600008E RID: 142 RVA: 0x00002E68 File Offset: 0x00001068
			public ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600008F RID: 143 RVA: 0x00004910 File Offset: 0x00002B10
			// (set) Token: 0x06000090 RID: 144 RVA: 0x00004944 File Offset: 0x00002B44
			public unsafe Stopwatch stopwatch
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_stopwatch);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_stopwatch), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000091 RID: 145 RVA: 0x0000496C File Offset: 0x00002B6C
			// (set) Token: 0x06000092 RID: 146 RVA: 0x000049A0 File Offset: 0x00002BA0
			public unsafe CoreRegistryInitializer field_Public_CoreRegistryInitializer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_field_Public_CoreRegistryInitializer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistryInitializer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_field_Public_CoreRegistryInitializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000093 RID: 147 RVA: 0x000049C8 File Offset: 0x00002BC8
			// (set) Token: 0x06000094 RID: 148 RVA: 0x000049FC File Offset: 0x00002BFC
			public unsafe List<PackageInitializationInfo> packagesInitInfos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_packagesInitInfos);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PackageInitializationInfo>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_packagesInitInfos), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000095 RID: 149 RVA: 0x00004A24 File Offset: 0x00002C24
			// (set) Token: 0x06000096 RID: 150 RVA: 0x00004A58 File Offset: 0x00002C58
			public unsafe List<Exception> failureReasons
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_failureReasons);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Exception>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_failureReasons), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000097 RID: 151 RVA: 0x00004A80 File Offset: 0x00002C80
			// (set) Token: 0x06000098 RID: 152 RVA: 0x00004AB4 File Offset: 0x00002CB4
			public unsafe DependencyTree dependencyTree
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_dependencyTree);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DependencyTree>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.NativeFieldInfoPtr_dependencyTree), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeFieldInfoPtr_stopwatch;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CoreRegistryInitializer_0;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeFieldInfoPtr_packagesInitInfos;

			// Token: 0x04000052 RID: 82
			private static readonly IntPtr NativeFieldInfoPtr_failureReasons;

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeFieldInfoPtr_dependencyTree;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeMethodInfoPtr__InitializeRegistryAsync_g__TryInitializePackageAsync_0_Internal_Task_IInitializablePackage_0;

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeMethodInfoPtr__InitializeRegistryAsync_g__GetPackageAt_1_Internal_IInitializablePackage_Int32_0;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeMethodInfoPtr__InitializeRegistryAsync_g__Fail_2_Internal_Void_0;

			// Token: 0x02000026 RID: 38
			[ObfuscatedName("Unity.Services.Core.Internal.CoreRegistryInitializer/<>c__DisplayClass3_0/<<InitializeRegistryAsync>g__TryInitializePackageAsync|0>d")]
			public sealed class __InitializeRegistryAsync_g__TryInitializePackageAsync_0_d : ValueType
			{
				// Token: 0x06000099 RID: 153 RVA: 0x00004ADC File Offset: 0x00002CDC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159677, XrefRangeEnd = 1159716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600009A RID: 154 RVA: 0x00004B24 File Offset: 0x00002D24
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159716, XrefRangeEnd = 1159720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600009B RID: 155 RVA: 0x00004B84 File Offset: 0x00002D84
				// Note: this type is marked as 'beforefieldinit'.
				static __InitializeRegistryAsync_g__TryInitializePackageAsync_0_d()
				{
					Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>.NativeClassPtr, "<<InitializeRegistryAsync>g__TryInitializePackageAsync|0>d");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr);
					CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr, "<>1__state");
					CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr, "<>t__builder");
					CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr, "<>4__this");
					CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr_package = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr, "package");
					CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr, "<>u__1");
					CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr, 100663356);
					CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr, 100663357);
				}

				// Token: 0x0600009C RID: 156 RVA: 0x00003B54 File Offset: 0x00001D54
				public __InitializeRegistryAsync_g__TryInitializePackageAsync_0_d(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600009D RID: 157 RVA: 0x00004C3B File Offset: 0x00002E3B
				public __InitializeRegistryAsync_g__TryInitializePackageAsync_0_d()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d>.NativeClassPtr))
				{
				}

				// Token: 0x1700001A RID: 26
				// (get) Token: 0x0600009E RID: 158 RVA: 0x00004C50 File Offset: 0x00002E50
				// (set) Token: 0x0600009F RID: 159 RVA: 0x00004C78 File Offset: 0x00002E78
				public unsafe int field_Public_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr_field_Public_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
					}
				}

				// Token: 0x1700001B RID: 27
				// (get) Token: 0x060000A0 RID: 160 RVA: 0x00004C9C File Offset: 0x00002E9C
				// (set) Token: 0x060000A1 RID: 161 RVA: 0x00004CCE File Offset: 0x00002ECE
				public AsyncTaskMethodBuilder __t__builder
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr___t__builder);
						return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
					}
					set
					{
						cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
					}
				}

				// Token: 0x1700001C RID: 28
				// (get) Token: 0x060000A2 RID: 162 RVA: 0x00004D04 File Offset: 0x00002F04
				// (set) Token: 0x060000A3 RID: 163 RVA: 0x00004D38 File Offset: 0x00002F38
				public unsafe CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique field_Public_ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700001D RID: 29
				// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004D60 File Offset: 0x00002F60
				// (set) Token: 0x060000A5 RID: 165 RVA: 0x00004D94 File Offset: 0x00002F94
				public unsafe IInitializablePackage package
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr_package);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IInitializablePackage>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr_package), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700001E RID: 30
				// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004DBC File Offset: 0x00002FBC
				// (set) Token: 0x060000A7 RID: 167 RVA: 0x00004DEE File Offset: 0x00002FEE
				public TaskAwaiter __u__1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr___u__1);
						return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
					}
					set
					{
						cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique.__InitializeRegistryAsync_g__TryInitializePackageAsync_0_d.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
					}
				}

				// Token: 0x04000058 RID: 88
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

				// Token: 0x04000059 RID: 89
				private static readonly IntPtr NativeFieldInfoPtr___t__builder;

				// Token: 0x0400005A RID: 90
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique_0;

				// Token: 0x0400005B RID: 91
				private static readonly IntPtr NativeFieldInfoPtr_package;

				// Token: 0x0400005C RID: 92
				private static readonly IntPtr NativeFieldInfoPtr___u__1;

				// Token: 0x0400005D RID: 93
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

				// Token: 0x0400005E RID: 94
				private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
			}
		}

		// Token: 0x02000027 RID: 39
		[ObfuscatedName("Unity.Services.Core.Internal.CoreRegistryInitializer/<InitializeRegistryAsync>d__3")]
		public sealed class _InitializeRegistryAsync_d__3 : ValueType
		{
			// Token: 0x060000A8 RID: 168 RVA: 0x00004E24 File Offset: 0x00003024
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159749, XrefRangeEnd = 1159821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A9 RID: 169 RVA: 0x00004E6C File Offset: 0x0000306C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159821, XrefRangeEnd = 1159827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000AA RID: 170 RVA: 0x00004ECC File Offset: 0x000030CC
			// Note: this type is marked as 'beforefieldinit'.
			static _InitializeRegistryAsync_d__3()
			{
				Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CoreRegistryInitializer>.NativeClassPtr, "<InitializeRegistryAsync>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr);
				CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr, "<>1__state");
				CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr, "<>t__builder");
				CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr_field_Public_CoreRegistryInitializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr, "<>4__this");
				CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr, "<>8__1");
				CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr, "<i>5__2");
				CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr, "<>u__1");
				CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr, 100663358);
				CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr, 100663359);
			}

			// Token: 0x060000AB RID: 171 RVA: 0x00003B54 File Offset: 0x00001D54
			public _InitializeRegistryAsync_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00004F97 File Offset: 0x00003197
			public _InitializeRegistryAsync_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreRegistryInitializer._InitializeRegistryAsync_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x060000AD RID: 173 RVA: 0x00004FAC File Offset: 0x000031AC
			// (set) Token: 0x060000AE RID: 174 RVA: 0x00004FD4 File Offset: 0x000031D4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x060000AF RID: 175 RVA: 0x00004FF8 File Offset: 0x000031F8
			// (set) Token: 0x060000B0 RID: 176 RVA: 0x0000502C File Offset: 0x0000322C
			public unsafe AsyncTaskMethodBuilder<List<PackageInitializationInfo>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<List<PackageInitializationInfo>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005054 File Offset: 0x00003254
			// (set) Token: 0x060000B2 RID: 178 RVA: 0x00005088 File Offset: 0x00003288
			public unsafe CoreRegistryInitializer field_Public_CoreRegistryInitializer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr_field_Public_CoreRegistryInitializer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistryInitializer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr_field_Public_CoreRegistryInitializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x060000B3 RID: 179 RVA: 0x000050B0 File Offset: 0x000032B0
			// (set) Token: 0x060000B4 RID: 180 RVA: 0x000050E4 File Offset: 0x000032E4
			public unsafe CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique __8__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr___8__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistryInitializer.ObjectCompilerGeneratedNPrivateSealedStstCoLi1PapaExLi1Unique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000510C File Offset: 0x0000330C
			// (set) Token: 0x060000B6 RID: 182 RVA: 0x00005134 File Offset: 0x00003334
			public unsafe int _i_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr__i_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr__i_5__2)) = value;
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005158 File Offset: 0x00003358
			// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000518A File Offset: 0x0000338A
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreRegistryInitializer._InitializeRegistryAsync_d__3.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000061 RID: 97
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CoreRegistryInitializer_0;

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeFieldInfoPtr___8__1;

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000065 RID: 101
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000066 RID: 102
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
