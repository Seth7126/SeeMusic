using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.SubsystemsImplementation
{
	// Token: 0x02000014 RID: 20
	public static class SubsystemDescriptorStore : Object
	{
		// Token: 0x06000066 RID: 102 RVA: 0x000031BC File Offset: 0x000013BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182895, XrefRangeEnd = 1182903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeManagedDescriptor(IntPtr ptr, IntegratedSubsystemDescriptor desc)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(desc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemDescriptorStore.NativeMethodInfoPtr_InitializeManagedDescriptor_Internal_Static_Void_IntPtr_IntegratedSubsystemDescriptor_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000321C File Offset: 0x0000141C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182903, XrefRangeEnd = 1182928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearManagedDescriptors()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemDescriptorStore.NativeMethodInfoPtr_ClearManagedDescriptors_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003250 File Offset: 0x00001450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182928, XrefRangeEnd = 1182959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReportSingleSubsystemAnalytics(string id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemDescriptorStore.NativeMethodInfoPtr_ReportSingleSubsystemAnalytics_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000329C File Offset: 0x0000149C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1182980, RefRangeEnd = 1182982, XrefRangeStart = 1182959, XrefRangeEnd = 1182980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterDescriptor<TDescriptor, TBaseTypeInList>(TDescriptor descriptor, List<TBaseTypeInList> storeInList) where TDescriptor : TBaseTypeInList
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TDescriptor).IsValueType)
				{
					TDescriptor tdescriptor = descriptor;
					intPtr = ((tdescriptor is string) ? IL2CPP.ManagedStringToIl2Cpp(tdescriptor as string) : IL2CPP.Il2CppObjectBaseToPtr(tdescriptor as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref descriptor;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(storeInList);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SubsystemDescriptorStore.MethodInfoStoreGeneric_RegisterDescriptor_Internal_Static_Void_TDescriptor_List_1_TBaseTypeInList_0<TDescriptor, TBaseTypeInList>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000333C File Offset: 0x0000153C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182982, XrefRangeEnd = 1182989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterDeprecatedDescriptor(SubsystemDescriptor descriptor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(descriptor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemDescriptorStore.NativeMethodInfoPtr_RegisterDeprecatedDescriptor_Internal_Static_Void_SubsystemDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003388 File Offset: 0x00001588
		// Note: this type is marked as 'beforefieldinit'.
		static SubsystemDescriptorStore()
		{
			Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SubsystemsModule.dll", "UnityEngine.SubsystemsImplementation", "SubsystemDescriptorStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr);
			SubsystemDescriptorStore.NativeFieldInfoPtr_s_IntegratedDescriptors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr, "s_IntegratedDescriptors");
			SubsystemDescriptorStore.NativeFieldInfoPtr_s_StandaloneDescriptors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr, "s_StandaloneDescriptors");
			SubsystemDescriptorStore.NativeFieldInfoPtr_s_DeprecatedDescriptors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr, "s_DeprecatedDescriptors");
			SubsystemDescriptorStore.NativeMethodInfoPtr_InitializeManagedDescriptor_Internal_Static_Void_IntPtr_IntegratedSubsystemDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr, 100663322);
			SubsystemDescriptorStore.NativeMethodInfoPtr_ClearManagedDescriptors_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr, 100663323);
			SubsystemDescriptorStore.NativeMethodInfoPtr_ReportSingleSubsystemAnalytics_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr, 100663324);
			SubsystemDescriptorStore.NativeMethodInfoPtr_RegisterDescriptor_Internal_Static_Void_TDescriptor_List_1_TBaseTypeInList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr, 100663325);
			SubsystemDescriptorStore.NativeMethodInfoPtr_RegisterDeprecatedDescriptor_Internal_Static_Void_SubsystemDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr, 100663326);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000022C2 File Offset: 0x000004C2
		public SubsystemDescriptorStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003458 File Offset: 0x00001658
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003483 File Offset: 0x00001683
		public unsafe static List<IntegratedSubsystemDescriptor> s_IntegratedDescriptors
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemDescriptorStore.NativeFieldInfoPtr_s_IntegratedDescriptors, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IntegratedSubsystemDescriptor>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemDescriptorStore.NativeFieldInfoPtr_s_IntegratedDescriptors, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003498 File Offset: 0x00001698
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000034C3 File Offset: 0x000016C3
		public unsafe static List<SubsystemDescriptorWithProvider> s_StandaloneDescriptors
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemDescriptorStore.NativeFieldInfoPtr_s_StandaloneDescriptors, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SubsystemDescriptorWithProvider>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemDescriptorStore.NativeFieldInfoPtr_s_StandaloneDescriptors, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000034D8 File Offset: 0x000016D8
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003503 File Offset: 0x00001703
		public unsafe static List<SubsystemDescriptor> s_DeprecatedDescriptors
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemDescriptorStore.NativeFieldInfoPtr_s_DeprecatedDescriptors, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SubsystemDescriptor>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemDescriptorStore.NativeFieldInfoPtr_s_DeprecatedDescriptors, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000026DC File Offset: 0x000008DC
		public static void RegisterDescriptor(SubsystemDescriptorWithProvider descriptor)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000026DC File Offset: 0x000008DC
		public static void GetAllSubsystemDescriptors(List<ISubsystemDescriptor> descriptors)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_s_IntegratedDescriptors;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_s_StandaloneDescriptors;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeFieldInfoPtr_s_DeprecatedDescriptors;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_InitializeManagedDescriptor_Internal_Static_Void_IntPtr_IntegratedSubsystemDescriptor_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_ClearManagedDescriptors_Internal_Static_Void_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_ReportSingleSubsystemAnalytics_Private_Static_Void_String_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDescriptor_Internal_Static_Void_TDescriptor_List_1_TBaseTypeInList_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDeprecatedDescriptor_Internal_Static_Void_SubsystemDescriptor_0;

		// Token: 0x02000015 RID: 21
		private sealed class MethodInfoStoreGeneric_RegisterDescriptor_Internal_Static_Void_TDescriptor_List_1_TBaseTypeInList_0<TDescriptor, TBaseTypeInList>
		{
			// Token: 0x04000033 RID: 51
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SubsystemDescriptorStore.NativeMethodInfoPtr_RegisterDescriptor_Internal_Static_Void_TDescriptor_List_1_TBaseTypeInList_0, Il2CppClassPointerStore<SubsystemDescriptorStore>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TDescriptor>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TBaseTypeInList>.NativeClassPtr))
			}))));
		}
	}
}
