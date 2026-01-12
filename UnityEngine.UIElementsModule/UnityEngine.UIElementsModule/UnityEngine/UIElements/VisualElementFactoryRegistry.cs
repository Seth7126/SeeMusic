using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002EA RID: 746
	public class VisualElementFactoryRegistry : Object
	{
		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x000B7B28 File Offset: 0x000B5D28
		public unsafe static Dictionary<string, List<IUxmlFactory>> factories
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 663843, RefRangeEnd = 663850, XrefRangeStart = 663829, XrefRangeEnd = 663843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFactoryRegistry.NativeMethodInfoPtr_get_factories_Internal_Static_get_Dictionary_2_String_List_1_IUxmlFactory_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, List<IUxmlFactory>>>(intPtr3) : null;
			}
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x000B7B70 File Offset: 0x000B5D70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 663876, RefRangeEnd = 663879, XrefRangeStart = 663850, XrefRangeEnd = 663876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterFactory(IUxmlFactory factory)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(factory);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFactoryRegistry.NativeMethodInfoPtr_RegisterFactory_Protected_Static_Void_IUxmlFactory_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000B7BBC File Offset: 0x000B5DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663879, XrefRangeEnd = 663885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetValue(string fullTypeName, out List<IUxmlFactory> factoryList)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullTypeName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElementFactoryRegistry.NativeMethodInfoPtr_TryGetValue_Internal_Static_Boolean_String_byref_List_1_IUxmlFactory_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			factoryList = ((intPtr4 == 0) ? null : new List(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x000B7C44 File Offset: 0x000B5E44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 664102, RefRangeEnd = 664103, XrefRangeStart = 663885, XrefRangeEnd = 664102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterEngineFactories()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFactoryRegistry.NativeMethodInfoPtr_RegisterEngineFactories_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x000B7C78 File Offset: 0x000B5E78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 664138, RefRangeEnd = 664139, XrefRangeStart = 664103, XrefRangeEnd = 664138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterUserFactories()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementFactoryRegistry.NativeMethodInfoPtr_RegisterUserFactories_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x000B7CAC File Offset: 0x000B5EAC
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementFactoryRegistry()
		{
			Il2CppClassPointerStore<VisualElementFactoryRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementFactoryRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementFactoryRegistry>.NativeClassPtr);
			VisualElementFactoryRegistry.NativeFieldInfoPtr_s_Factories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementFactoryRegistry>.NativeClassPtr, "s_Factories");
			VisualElementFactoryRegistry.NativeMethodInfoPtr_get_factories_Internal_Static_get_Dictionary_2_String_List_1_IUxmlFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFactoryRegistry>.NativeClassPtr, 100667853);
			VisualElementFactoryRegistry.NativeMethodInfoPtr_RegisterFactory_Protected_Static_Void_IUxmlFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFactoryRegistry>.NativeClassPtr, 100667854);
			VisualElementFactoryRegistry.NativeMethodInfoPtr_TryGetValue_Internal_Static_Boolean_String_byref_List_1_IUxmlFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFactoryRegistry>.NativeClassPtr, 100667855);
			VisualElementFactoryRegistry.NativeMethodInfoPtr_RegisterEngineFactories_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFactoryRegistry>.NativeClassPtr, 100667856);
			VisualElementFactoryRegistry.NativeMethodInfoPtr_RegisterUserFactories_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementFactoryRegistry>.NativeClassPtr, 100667857);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x000022B4 File Offset: 0x000004B4
		public VisualElementFactoryRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x060026FF RID: 9983 RVA: 0x000B7D54 File Offset: 0x000B5F54
		// (set) Token: 0x06002700 RID: 9984 RVA: 0x000B7D7F File Offset: 0x000B5F7F
		public unsafe static Dictionary<string, List<IUxmlFactory>> s_Factories
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElementFactoryRegistry.NativeFieldInfoPtr_s_Factories, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, List<IUxmlFactory>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementFactoryRegistry.NativeFieldInfoPtr_s_Factories, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B35 RID: 6965
		private static readonly IntPtr NativeFieldInfoPtr_s_Factories;

		// Token: 0x04001B36 RID: 6966
		private static readonly IntPtr NativeMethodInfoPtr_get_factories_Internal_Static_get_Dictionary_2_String_List_1_IUxmlFactory_0;

		// Token: 0x04001B37 RID: 6967
		private static readonly IntPtr NativeMethodInfoPtr_RegisterFactory_Protected_Static_Void_IUxmlFactory_0;

		// Token: 0x04001B38 RID: 6968
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Internal_Static_Boolean_String_byref_List_1_IUxmlFactory_0;

		// Token: 0x04001B39 RID: 6969
		private static readonly IntPtr NativeMethodInfoPtr_RegisterEngineFactories_Private_Static_Void_0;

		// Token: 0x04001B3A RID: 6970
		private static readonly IntPtr NativeMethodInfoPtr_RegisterUserFactories_Internal_Static_Void_0;
	}
}
