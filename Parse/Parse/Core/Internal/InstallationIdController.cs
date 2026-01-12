using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;
using Parse.Common.Internal;

namespace Parse.Core.Internal
{
	// Token: 0x02000126 RID: 294
	public class InstallationIdController : Object
	{
		// Token: 0x06000AB8 RID: 2744 RVA: 0x000380F4 File Offset: 0x000362F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1025610, RefRangeEnd = 1025611, XrefRangeStart = 1025602, XrefRangeEnd = 1025610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstallationIdController(IStorageController storageController)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storageController);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.NativeMethodInfoPtr__ctor_Public_Void_IStorageController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00038158 File Offset: 0x00036358
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1025653, RefRangeEnd = 1025654, XrefRangeStart = 1025611, XrefRangeEnd = 1025653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task SetAsync(Nullable<Guid> installationId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(installationId));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.NativeMethodInfoPtr_SetAsync_Public_Virtual_Final_New_Task_Nullable_1_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x000381CC File Offset: 0x000363CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025654, XrefRangeEnd = 1025670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<Nullable<Guid>> GetAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.NativeMethodInfoPtr_GetAsync_Public_Virtual_Final_New_Task_1_Nullable_1_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Nullable<Guid>>>(intPtr3) : null;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00038224 File Offset: 0x00036424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025670, XrefRangeEnd = 1025708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Nullable<Guid>> _GetAsync_b__6_0(Task<IStorageDictionary<string, Object>> s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.NativeMethodInfoPtr__GetAsync_b__6_0_Private_Task_1_Nullable_1_Guid_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Nullable<Guid>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00038294 File Offset: 0x00036494
		// Note: this type is marked as 'beforefieldinit'.
		static InstallationIdController()
		{
			Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "InstallationIdController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr);
			InstallationIdController.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, "mutex");
			InstallationIdController.NativeFieldInfoPtr_installationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, "installationId");
			InstallationIdController.NativeFieldInfoPtr_storageController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, "storageController");
			InstallationIdController.NativeMethodInfoPtr__ctor_Public_Void_IStorageController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, 100664575);
			InstallationIdController.NativeMethodInfoPtr_SetAsync_Public_Virtual_Final_New_Task_Nullable_1_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, 100664576);
			InstallationIdController.NativeMethodInfoPtr_GetAsync_Public_Virtual_Final_New_Task_1_Nullable_1_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, 100664577);
			InstallationIdController.NativeMethodInfoPtr__GetAsync_b__6_0_Private_Task_1_Nullable_1_Guid_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, 100664578);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00002409 File Offset: 0x00000609
		public InstallationIdController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00038350 File Offset: 0x00036550
		// (set) Token: 0x06000ABF RID: 2751 RVA: 0x00038384 File Offset: 0x00036584
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x000383AC File Offset: 0x000365AC
		// (set) Token: 0x06000AC1 RID: 2753 RVA: 0x000383DE File Offset: 0x000365DE
		public Nullable<Guid> installationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.NativeFieldInfoPtr_installationId);
				return new Nullable<Guid>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Guid>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.NativeFieldInfoPtr_installationId), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Guid>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x00038414 File Offset: 0x00036614
		// (set) Token: 0x06000AC3 RID: 2755 RVA: 0x00038448 File Offset: 0x00036648
		public unsafe IStorageController storageController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.NativeFieldInfoPtr_storageController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStorageController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.NativeFieldInfoPtr_storageController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeFieldInfoPtr_installationId;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeFieldInfoPtr_storageController;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IStorageController_0;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeMethodInfoPtr_SetAsync_Public_Virtual_Final_New_Task_Nullable_1_Guid_0;

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeMethodInfoPtr_GetAsync_Public_Virtual_Final_New_Task_1_Nullable_1_Guid_0;

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__6_0_Private_Task_1_Nullable_1_Guid_Task_1_IStorageDictionary_2_String_Object_0;

		// Token: 0x02000127 RID: 295
		[ObfuscatedName("Parse.Core.Internal.InstallationIdController/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique : Object
		{
			// Token: 0x06000AC4 RID: 2756 RVA: 0x00038470 File Offset: 0x00036670
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AC5 RID: 2757 RVA: 0x000384BC File Offset: 0x000366BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025579, XrefRangeEnd = 1025590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetAsync_b__1(Task<IStorageDictionary<string, Object>> storage)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(storage);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique.NativeMethodInfoPtr__SetAsync_b__1_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000AC6 RID: 2758 RVA: 0x0003852C File Offset: 0x0003672C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique()
			{
				Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique>.NativeClassPtr);
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique.NativeFieldInfoPtr_installationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique>.NativeClassPtr, "installationId");
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique>.NativeClassPtr, 100664579);
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique.NativeMethodInfoPtr__SetAsync_b__1_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique>.NativeClassPtr, 100664580);
			}

			// Token: 0x06000AC7 RID: 2759 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002D9 RID: 729
			// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x00038594 File Offset: 0x00036794
			// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x000385C6 File Offset: 0x000367C6
			public Nullable<Guid> installationId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique.NativeFieldInfoPtr_installationId);
					return new Nullable<Guid>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Guid>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedNu1GuinUnique.NativeFieldInfoPtr_installationId), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Guid>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000749 RID: 1865
			private static readonly IntPtr NativeFieldInfoPtr_installationId;

			// Token: 0x0400074A RID: 1866
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400074B RID: 1867
			private static readonly IntPtr NativeMethodInfoPtr__SetAsync_b__1_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0;
		}

		// Token: 0x02000128 RID: 296
		[ObfuscatedName("Parse.Core.Internal.InstallationIdController/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique : Object
		{
			// Token: 0x06000ACA RID: 2762 RVA: 0x000385FC File Offset: 0x000367FC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ACB RID: 2763 RVA: 0x00038648 File Offset: 0x00036848
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025590, XrefRangeEnd = 1025599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SetAsync_b__5_0(Task<IStorageDictionary<string, Object>> storage)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(storage);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeMethodInfoPtr__SetAsync_b__5_0_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000ACC RID: 2764 RVA: 0x000386B8 File Offset: 0x000368B8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique()
			{
				Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr);
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr, "<>9");
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr, "<>9__5_0");
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr, 100664582);
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeMethodInfoPtr__SetAsync_b__5_0_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>.NativeClassPtr, 100664583);
			}

			// Token: 0x06000ACD RID: 2765 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002DA RID: 730
			// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00038734 File Offset: 0x00036934
			// (set) Token: 0x06000ACF RID: 2767 RVA: 0x0003875F File Offset: 0x0003695F
			public unsafe static InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002DB RID: 731
			// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00038774 File Offset: 0x00036974
			// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x0003879F File Offset: 0x0003699F
			public unsafe static Func<Task<IStorageDictionary<string, Object>>, Task> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IStorageDictionary<string, Object>>, Task>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1ISSt2ObTaUnique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400074C RID: 1868
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400074D RID: 1869
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x0400074E RID: 1870
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400074F RID: 1871
			private static readonly IntPtr NativeMethodInfoPtr__SetAsync_b__5_0_Internal_Task_Task_1_IStorageDictionary_2_String_Object_0;
		}

		// Token: 0x02000129 RID: 297
		[ObfuscatedName("Parse.Core.Internal.InstallationIdController/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGuneUnique : Object
		{
			// Token: 0x06000AD2 RID: 2770 RVA: 0x000387B4 File Offset: 0x000369B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGuneUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AD3 RID: 2771 RVA: 0x00038800 File Offset: 0x00036A00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1025599, XrefRangeEnd = 1025602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Nullable<Guid> _GetAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique.NativeMethodInfoPtr__GetAsync_b__1_Internal_Nullable_1_Guid_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new Nullable<Guid>(intPtr);
				}
			}

			// Token: 0x06000AD4 RID: 2772 RVA: 0x00038864 File Offset: 0x00036A64
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGuneUnique()
			{
				Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InstallationIdController>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique>.NativeClassPtr);
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique.NativeFieldInfoPtr_newInstallationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique>.NativeClassPtr, "newInstallationId");
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique>.NativeClassPtr, 100664584);
				InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique.NativeMethodInfoPtr__GetAsync_b__1_Internal_Nullable_1_Guid_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique>.NativeClassPtr, 100664585);
			}

			// Token: 0x06000AD5 RID: 2773 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedGuneUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002DC RID: 732
			// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x000388CC File Offset: 0x00036ACC
			// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x000388F4 File Offset: 0x00036AF4
			public unsafe Guid newInstallationId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique.NativeFieldInfoPtr_newInstallationId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationIdController.ObjectCompilerGeneratedNPrivateSealedGuneUnique.NativeFieldInfoPtr_newInstallationId)) = value;
				}
			}

			// Token: 0x04000750 RID: 1872
			private static readonly IntPtr NativeFieldInfoPtr_newInstallationId;

			// Token: 0x04000751 RID: 1873
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000752 RID: 1874
			private static readonly IntPtr NativeMethodInfoPtr__GetAsync_b__1_Internal_Nullable_1_Guid_Task_0;
		}
	}
}
