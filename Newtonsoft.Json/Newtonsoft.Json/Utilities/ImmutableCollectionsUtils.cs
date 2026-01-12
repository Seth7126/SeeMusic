using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200007E RID: 126
	public static class ImmutableCollectionsUtils : Object
	{
		// Token: 0x0600066F RID: 1647 RVA: 0x00024074 File Offset: 0x00022274
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885513, RefRangeEnd = 885514, XrefRangeStart = 885453, XrefRangeEnd = 885513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryBuildImmutableForArrayContract(Type underlyingType, Type collectionItemType, out Type createdType, out ObjectConstructor<Object> parameterizedCreator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(collectionItemType);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.NativeMethodInfoPtr_TryBuildImmutableForArrayContract_Internal_Static_Boolean_Type_Type_byref_Type_byref_ObjectConstructor_1_Object_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			createdType = ((intPtr5 == 0) ? null : new Type(intPtr5));
			IntPtr intPtr6 = intPtr2;
			parameterizedCreator = ((intPtr6 == 0) ? null : new ObjectConstructor(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00024144 File Offset: 0x00022344
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885578, RefRangeEnd = 885579, XrefRangeStart = 885514, XrefRangeEnd = 885578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryBuildImmutableForDictionaryContract(Type underlyingType, Type keyItemType, Type valueItemType, out Type createdType, out ObjectConstructor<Object> parameterizedCreator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyItemType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueItemType);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.NativeMethodInfoPtr_TryBuildImmutableForDictionaryContract_Internal_Static_Boolean_Type_Type_Type_byref_Type_byref_ObjectConstructor_1_Object_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			createdType = ((intPtr5 == 0) ? null : new Type(intPtr5));
			IntPtr intPtr6 = intPtr2;
			parameterizedCreator = ((intPtr6 == 0) ? null : new ObjectConstructor(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0002422C File Offset: 0x0002242C
		// Note: this type is marked as 'beforefieldinit'.
		static ImmutableCollectionsUtils()
		{
			Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "ImmutableCollectionsUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr);
			ImmutableCollectionsUtils.NativeFieldInfoPtr_ArrayContractImmutableCollectionDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr, "ArrayContractImmutableCollectionDefinitions");
			ImmutableCollectionsUtils.NativeFieldInfoPtr_DictionaryContractImmutableCollectionDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr, "DictionaryContractImmutableCollectionDefinitions");
			ImmutableCollectionsUtils.NativeMethodInfoPtr_TryBuildImmutableForArrayContract_Internal_Static_Boolean_Type_Type_byref_Type_byref_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr, 100664103);
			ImmutableCollectionsUtils.NativeMethodInfoPtr_TryBuildImmutableForDictionaryContract_Internal_Static_Boolean_Type_Type_Type_byref_Type_byref_ObjectConstructor_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr, 100664104);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ImmutableCollectionsUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x000242AC File Offset: 0x000224AC
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x000242D7 File Offset: 0x000224D7
		public unsafe static IList<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo> ArrayContractImmutableCollectionDefinitions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ImmutableCollectionsUtils.NativeFieldInfoPtr_ArrayContractImmutableCollectionDefinitions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ImmutableCollectionsUtils.NativeFieldInfoPtr_ArrayContractImmutableCollectionDefinitions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x000242EC File Offset: 0x000224EC
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x00024317 File Offset: 0x00022517
		public unsafe static IList<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo> DictionaryContractImmutableCollectionDefinitions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ImmutableCollectionsUtils.NativeFieldInfoPtr_DictionaryContractImmutableCollectionDefinitions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ImmutableCollectionsUtils.NativeFieldInfoPtr_DictionaryContractImmutableCollectionDefinitions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeFieldInfoPtr_ArrayContractImmutableCollectionDefinitions;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeFieldInfoPtr_DictionaryContractImmutableCollectionDefinitions;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr_TryBuildImmutableForArrayContract_Internal_Static_Boolean_Type_Type_byref_Type_byref_ObjectConstructor_1_Object_0;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeMethodInfoPtr_TryBuildImmutableForDictionaryContract_Internal_Static_Boolean_Type_Type_Type_byref_Type_byref_ObjectConstructor_1_Object_0;

		// Token: 0x0200007F RID: 127
		public class ImmutableCollectionTypeInfo : Object
		{
			// Token: 0x06000677 RID: 1655 RVA: 0x0002432C File Offset: 0x0002252C
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 602317, RefRangeEnd = 602327, XrefRangeStart = 602317, XrefRangeEnd = 602327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ImmutableCollectionTypeInfo(string contractTypeName, string createdTypeName, string builderTypeName)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(contractTypeName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(createdTypeName);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(builderTypeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170001DC RID: 476
			// (get) Token: 0x06000678 RID: 1656 RVA: 0x000243C0 File Offset: 0x000225C0
			// (set) Token: 0x06000679 RID: 1657 RVA: 0x0002440C File Offset: 0x0002260C
			public unsafe string ContractTypeName
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_get_ContractTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_set_ContractTypeName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170001DD RID: 477
			// (get) Token: 0x0600067A RID: 1658 RVA: 0x00024468 File Offset: 0x00022668
			// (set) Token: 0x0600067B RID: 1659 RVA: 0x000244B4 File Offset: 0x000226B4
			public unsafe string CreatedTypeName
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_get_CreatedTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_set_CreatedTypeName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170001DE RID: 478
			// (get) Token: 0x0600067C RID: 1660 RVA: 0x00024510 File Offset: 0x00022710
			// (set) Token: 0x0600067D RID: 1661 RVA: 0x0002455C File Offset: 0x0002275C
			public unsafe string BuilderTypeName
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_get_BuilderTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_set_BuilderTypeName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600067E RID: 1662 RVA: 0x000245B8 File Offset: 0x000227B8
			// Note: this type is marked as 'beforefieldinit'.
			static ImmutableCollectionTypeInfo()
			{
				Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr, "ImmutableCollectionTypeInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr);
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, "<ContractTypeName>k__BackingField");
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, "<CreatedTypeName>k__BackingField");
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, "<BuilderTypeName>k__BackingField");
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, 100664106);
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_get_ContractTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, 100664107);
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_set_ContractTypeName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, 100664108);
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_get_CreatedTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, 100664109);
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_set_CreatedTypeName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, 100664110);
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_get_BuilderTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, 100664111);
				ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeMethodInfoPtr_set_BuilderTypeName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>.NativeClassPtr, 100664112);
			}

			// Token: 0x0600067F RID: 1663 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ImmutableCollectionTypeInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x06000680 RID: 1664 RVA: 0x000246AC File Offset: 0x000228AC
			// (set) Token: 0x06000681 RID: 1665 RVA: 0x000246D5 File Offset: 0x000228D5
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x06000682 RID: 1666 RVA: 0x000246FC File Offset: 0x000228FC
			// (set) Token: 0x06000683 RID: 1667 RVA: 0x00024725 File Offset: 0x00022925
			public unsafe string field_Private_String_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeFieldInfoPtr_field_Private_String_1);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001DB RID: 475
			// (get) Token: 0x06000684 RID: 1668 RVA: 0x0002474C File Offset: 0x0002294C
			// (set) Token: 0x06000685 RID: 1669 RVA: 0x00024775 File Offset: 0x00022975
			public unsafe string field_Private_String_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeFieldInfoPtr_field_Private_String_2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400053D RID: 1341
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x0400053E RID: 1342
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

			// Token: 0x0400053F RID: 1343
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

			// Token: 0x04000540 RID: 1344
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0;

			// Token: 0x04000541 RID: 1345
			private static readonly IntPtr NativeMethodInfoPtr_get_ContractTypeName_Public_get_String_0;

			// Token: 0x04000542 RID: 1346
			private static readonly IntPtr NativeMethodInfoPtr_set_ContractTypeName_Public_set_Void_String_0;

			// Token: 0x04000543 RID: 1347
			private static readonly IntPtr NativeMethodInfoPtr_get_CreatedTypeName_Public_get_String_0;

			// Token: 0x04000544 RID: 1348
			private static readonly IntPtr NativeMethodInfoPtr_set_CreatedTypeName_Public_set_Void_String_0;

			// Token: 0x04000545 RID: 1349
			private static readonly IntPtr NativeMethodInfoPtr_get_BuilderTypeName_Public_get_String_0;

			// Token: 0x04000546 RID: 1350
			private static readonly IntPtr NativeMethodInfoPtr_set_BuilderTypeName_Public_set_Void_String_0;
		}

		// Token: 0x02000080 RID: 128
		[ObfuscatedName("Newtonsoft.Json.Utilities.ImmutableCollectionsUtils/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique : Object
		{
			// Token: 0x06000686 RID: 1670 RVA: 0x0002479C File Offset: 0x0002299C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000687 RID: 1671 RVA: 0x000247E8 File Offset: 0x000229E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885440, XrefRangeEnd = 885443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _TryBuildImmutableForArrayContract_b__24_1(MethodInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeMethodInfoPtr__TryBuildImmutableForArrayContract_b__24_1_Internal_Boolean_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000688 RID: 1672 RVA: 0x00024850 File Offset: 0x00022A50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885443, XrefRangeEnd = 885453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _TryBuildImmutableForDictionaryContract_b__25_1(MethodInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeMethodInfoPtr__TryBuildImmutableForDictionaryContract_b__25_1_Internal_Boolean_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000689 RID: 1673 RVA: 0x000248B8 File Offset: 0x00022AB8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique()
			{
				Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>.NativeClassPtr);
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>.NativeClassPtr, "<>9");
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeFieldInfoPtr___9__24_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>.NativeClassPtr, "<>9__24_1");
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeFieldInfoPtr___9__25_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>.NativeClassPtr, "<>9__25_1");
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>.NativeClassPtr, 100664114);
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeMethodInfoPtr__TryBuildImmutableForArrayContract_b__24_1_Internal_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>.NativeClassPtr, 100664115);
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeMethodInfoPtr__TryBuildImmutableForDictionaryContract_b__25_1_Internal_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>.NativeClassPtr, 100664116);
			}

			// Token: 0x0600068A RID: 1674 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001DF RID: 479
			// (get) Token: 0x0600068B RID: 1675 RVA: 0x0002495C File Offset: 0x00022B5C
			// (set) Token: 0x0600068C RID: 1676 RVA: 0x00024987 File Offset: 0x00022B87
			public unsafe static ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E0 RID: 480
			// (get) Token: 0x0600068D RID: 1677 RVA: 0x0002499C File Offset: 0x00022B9C
			// (set) Token: 0x0600068E RID: 1678 RVA: 0x000249C7 File Offset: 0x00022BC7
			public unsafe static Func<MethodInfo, bool> __9__24_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeFieldInfoPtr___9__24_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MethodInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeFieldInfoPtr___9__24_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E1 RID: 481
			// (get) Token: 0x0600068F RID: 1679 RVA: 0x000249DC File Offset: 0x00022BDC
			// (set) Token: 0x06000690 RID: 1680 RVA: 0x00024A07 File Offset: 0x00022C07
			public unsafe static Func<MethodInfo, bool> __9__25_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeFieldInfoPtr___9__25_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MethodInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoFu2MeBoUnique.NativeFieldInfoPtr___9__25_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000547 RID: 1351
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000548 RID: 1352
			private static readonly IntPtr NativeFieldInfoPtr___9__24_1;

			// Token: 0x04000549 RID: 1353
			private static readonly IntPtr NativeFieldInfoPtr___9__25_1;

			// Token: 0x0400054A RID: 1354
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400054B RID: 1355
			private static readonly IntPtr NativeMethodInfoPtr__TryBuildImmutableForArrayContract_b__24_1_Internal_Boolean_MethodInfo_0;

			// Token: 0x0400054C RID: 1356
			private static readonly IntPtr NativeMethodInfoPtr__TryBuildImmutableForDictionaryContract_b__25_1_Internal_Boolean_MethodInfo_0;
		}

		// Token: 0x02000081 RID: 129
		[ObfuscatedName("Newtonsoft.Json.Utilities.ImmutableCollectionsUtils/<>c__DisplayClass24_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0 : Object
		{
			// Token: 0x06000691 RID: 1681 RVA: 0x00024A1C File Offset: 0x00022C1C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000692 RID: 1682 RVA: 0x00024A68 File Offset: 0x00022C68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _TryBuildImmutableForArrayContract_b__0(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0.NativeMethodInfoPtr__TryBuildImmutableForArrayContract_b__0_Internal_Boolean_ImmutableCollectionTypeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000693 RID: 1683 RVA: 0x00024AD0 File Offset: 0x00022CD0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0()
			{
				Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr, "<>c__DisplayClass24_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0>.NativeClassPtr);
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0>.NativeClassPtr, "name");
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0>.NativeClassPtr, 100664117);
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0.NativeMethodInfoPtr__TryBuildImmutableForArrayContract_b__0_Internal_Boolean_ImmutableCollectionTypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0>.NativeClassPtr, 100664118);
			}

			// Token: 0x06000694 RID: 1684 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x06000695 RID: 1685 RVA: 0x00024B38 File Offset: 0x00022D38
			// (set) Token: 0x06000696 RID: 1686 RVA: 0x00024B61 File Offset: 0x00022D61
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm0.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400054D RID: 1357
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x0400054E RID: 1358
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400054F RID: 1359
			private static readonly IntPtr NativeMethodInfoPtr__TryBuildImmutableForArrayContract_b__0_Internal_Boolean_ImmutableCollectionTypeInfo_0;
		}

		// Token: 0x02000082 RID: 130
		[ObfuscatedName("Newtonsoft.Json.Utilities.ImmutableCollectionsUtils/<>c__DisplayClass25_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1 : Object
		{
			// Token: 0x06000697 RID: 1687 RVA: 0x00024B88 File Offset: 0x00022D88
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000698 RID: 1688 RVA: 0x00024BD4 File Offset: 0x00022DD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _TryBuildImmutableForDictionaryContract_b__0(ImmutableCollectionsUtils.ImmutableCollectionTypeInfo d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1.NativeMethodInfoPtr__TryBuildImmutableForDictionaryContract_b__0_Internal_Boolean_ImmutableCollectionTypeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000699 RID: 1689 RVA: 0x00024C3C File Offset: 0x00022E3C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1()
			{
				Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ImmutableCollectionsUtils>.NativeClassPtr, "<>c__DisplayClass25_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1>.NativeClassPtr);
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1>.NativeClassPtr, "name");
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1>.NativeClassPtr, 100664119);
				ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1.NativeMethodInfoPtr__TryBuildImmutableForDictionaryContract_b__0_Internal_Boolean_ImmutableCollectionTypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1>.NativeClassPtr, 100664120);
			}

			// Token: 0x0600069A RID: 1690 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x0600069B RID: 1691 RVA: 0x00024CA4 File Offset: 0x00022EA4
			// (set) Token: 0x0600069C RID: 1692 RVA: 0x00024CCD File Offset: 0x00022ECD
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImmutableCollectionsUtils.ObjectCompilerGeneratedNPrivateSealedStnaVoBodIm1.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000550 RID: 1360
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000551 RID: 1361
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000552 RID: 1362
			private static readonly IntPtr NativeMethodInfoPtr__TryBuildImmutableForDictionaryContract_b__0_Internal_Boolean_ImmutableCollectionTypeInfo_0;
		}
	}
}
