using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000C3 RID: 195
	public static class PredefinedTypeFacts : Object
	{
		// Token: 0x060009CE RID: 2510 RVA: 0x0003A804 File Offset: 0x00038A04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974685, XrefRangeEnd = 974689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique GetFundType(PredefinedType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypeFacts.NativeMethodInfoPtr_GetFundType_Internal_Static_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0003A858 File Offset: 0x00038A58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974689, XrefRangeEnd = 974693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetAssociatedSystemType(PredefinedType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypeFacts.NativeMethodInfoPtr_GetAssociatedSystemType_Internal_Static_Type_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0003A8B4 File Offset: 0x00038AB4
		[CallerCount(0)]
		public unsafe static bool IsSimpleType(PredefinedType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypeFacts.NativeMethodInfoPtr_IsSimpleType_Internal_Static_Boolean_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0003A908 File Offset: 0x00038B08
		[CallerCount(0)]
		public unsafe static bool IsNumericType(PredefinedType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypeFacts.NativeMethodInfoPtr_IsNumericType_Internal_Static_Boolean_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0003A95C File Offset: 0x00038B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974693, XrefRangeEnd = 974709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNiceName(PredefinedType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypeFacts.NativeMethodInfoPtr_GetNiceName_Internal_Static_String_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0003A9AC File Offset: 0x00038BAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974716, RefRangeEnd = 974717, XrefRangeStart = 974709, XrefRangeEnd = 974716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PredefinedType TryGetPredefTypeIndex(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypeFacts.NativeMethodInfoPtr_TryGetPredefTypeIndex_Public_Static_PredefinedType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0003AA04 File Offset: 0x00038C04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974717, XrefRangeEnd = 974730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, PredefinedType> CreatePredefinedTypeFacts()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypeFacts.NativeMethodInfoPtr_CreatePredefinedTypeFacts_Private_Static_Dictionary_2_String_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PredefinedType>>(intPtr3) : null;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0003AA4C File Offset: 0x00038C4C
		// Note: this type is marked as 'beforefieldinit'.
		static PredefinedTypeFacts()
		{
			Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "PredefinedTypeFacts");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr);
			PredefinedTypeFacts.NativeFieldInfoPtr_s_types = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, "s_types");
			PredefinedTypeFacts.NativeFieldInfoPtr_s_typesByName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, "s_typesByName");
			PredefinedTypeFacts.NativeMethodInfoPtr_GetFundType_Internal_Static_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, 100664673);
			PredefinedTypeFacts.NativeMethodInfoPtr_GetAssociatedSystemType_Internal_Static_Type_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, 100664674);
			PredefinedTypeFacts.NativeMethodInfoPtr_IsSimpleType_Internal_Static_Boolean_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, 100664675);
			PredefinedTypeFacts.NativeMethodInfoPtr_IsNumericType_Internal_Static_Boolean_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, 100664676);
			PredefinedTypeFacts.NativeMethodInfoPtr_GetNiceName_Internal_Static_String_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, 100664677);
			PredefinedTypeFacts.NativeMethodInfoPtr_TryGetPredefTypeIndex_Public_Static_PredefinedType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, 100664678);
			PredefinedTypeFacts.NativeMethodInfoPtr_CreatePredefinedTypeFacts_Private_Static_Dictionary_2_String_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, 100664679);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x000020F4 File Offset: 0x000002F4
		public PredefinedTypeFacts(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0003AB30 File Offset: 0x00038D30
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x0003AB5B File Offset: 0x00038D5B
		public unsafe static Il2CppReferenceArray<PredefinedTypeFacts.PredefinedTypeInfo> s_types
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PredefinedTypeFacts.NativeFieldInfoPtr_s_types, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PredefinedTypeFacts.PredefinedTypeInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PredefinedTypeFacts.NativeFieldInfoPtr_s_types, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0003AB70 File Offset: 0x00038D70
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x0003AB9B File Offset: 0x00038D9B
		public unsafe static Dictionary<string, PredefinedType> s_typesByName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PredefinedTypeFacts.NativeFieldInfoPtr_s_typesByName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PredefinedType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PredefinedTypeFacts.NativeFieldInfoPtr_s_typesByName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A38 RID: 2616
		private static readonly IntPtr NativeFieldInfoPtr_s_types;

		// Token: 0x04000A39 RID: 2617
		private static readonly IntPtr NativeFieldInfoPtr_s_typesByName;

		// Token: 0x04000A3A RID: 2618
		private static readonly IntPtr NativeMethodInfoPtr_GetFundType_Internal_Static_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_PredefinedType_0;

		// Token: 0x04000A3B RID: 2619
		private static readonly IntPtr NativeMethodInfoPtr_GetAssociatedSystemType_Internal_Static_Type_PredefinedType_0;

		// Token: 0x04000A3C RID: 2620
		private static readonly IntPtr NativeMethodInfoPtr_IsSimpleType_Internal_Static_Boolean_PredefinedType_0;

		// Token: 0x04000A3D RID: 2621
		private static readonly IntPtr NativeMethodInfoPtr_IsNumericType_Internal_Static_Boolean_PredefinedType_0;

		// Token: 0x04000A3E RID: 2622
		private static readonly IntPtr NativeMethodInfoPtr_GetNiceName_Internal_Static_String_PredefinedType_0;

		// Token: 0x04000A3F RID: 2623
		private static readonly IntPtr NativeMethodInfoPtr_TryGetPredefTypeIndex_Public_Static_PredefinedType_String_0;

		// Token: 0x04000A40 RID: 2624
		private static readonly IntPtr NativeMethodInfoPtr_CreatePredefinedTypeFacts_Private_Static_Dictionary_2_String_PredefinedType_0;

		// Token: 0x020000C4 RID: 196
		public sealed class PredefinedTypeInfo : Object
		{
			// Token: 0x060009DB RID: 2523 RVA: 0x0003ABB0 File Offset: 0x00038DB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974679, XrefRangeEnd = 974682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PredefinedTypeInfo(PredefinedType type, Type associatedSystemType, string name, EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique fundType)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredefinedTypeFacts.PredefinedTypeInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(associatedSystemType);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fundType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypeFacts.PredefinedTypeInfo.NativeMethodInfoPtr__ctor_Internal_Void_PredefinedType_Type_String_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009DC RID: 2524 RVA: 0x0003AC50 File Offset: 0x00038E50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974682, XrefRangeEnd = 974685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PredefinedTypeInfo(PredefinedType type, Type associatedSystemType, string name)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredefinedTypeFacts.PredefinedTypeInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(associatedSystemType);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypeFacts.PredefinedTypeInfo.NativeMethodInfoPtr__ctor_Internal_Void_PredefinedType_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009DD RID: 2525 RVA: 0x0003ACE0 File Offset: 0x00038EE0
			// Note: this type is marked as 'beforefieldinit'.
			static PredefinedTypeInfo()
			{
				Il2CppClassPointerStore<PredefinedTypeFacts.PredefinedTypeInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredefinedTypeFacts>.NativeClassPtr, "PredefinedTypeInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredefinedTypeFacts.PredefinedTypeInfo>.NativeClassPtr);
				PredefinedTypeFacts.PredefinedTypeInfo.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedTypeFacts.PredefinedTypeInfo>.NativeClassPtr, "Name");
				PredefinedTypeFacts.PredefinedTypeInfo.NativeFieldInfoPtr_FundType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedTypeFacts.PredefinedTypeInfo>.NativeClassPtr, "FundType");
				PredefinedTypeFacts.PredefinedTypeInfo.NativeFieldInfoPtr_AssociatedSystemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedTypeFacts.PredefinedTypeInfo>.NativeClassPtr, "AssociatedSystemType");
				PredefinedTypeFacts.PredefinedTypeInfo.NativeMethodInfoPtr__ctor_Internal_Void_PredefinedType_Type_String_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypeFacts.PredefinedTypeInfo>.NativeClassPtr, 100664681);
				PredefinedTypeFacts.PredefinedTypeInfo.NativeMethodInfoPtr__ctor_Internal_Void_PredefinedType_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypeFacts.PredefinedTypeInfo>.NativeClassPtr, 100664682);
			}

			// Token: 0x060009DE RID: 2526 RVA: 0x000020F4 File Offset: 0x000002F4
			public PredefinedTypeInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002AB RID: 683
			// (get) Token: 0x060009DF RID: 2527 RVA: 0x0003AD70 File Offset: 0x00038F70
			// (set) Token: 0x060009E0 RID: 2528 RVA: 0x0003AD99 File Offset: 0x00038F99
			public unsafe string Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedTypeFacts.PredefinedTypeInfo.NativeFieldInfoPtr_Name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedTypeFacts.PredefinedTypeInfo.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002AC RID: 684
			// (get) Token: 0x060009E1 RID: 2529 RVA: 0x0003ADC0 File Offset: 0x00038FC0
			// (set) Token: 0x060009E2 RID: 2530 RVA: 0x0003ADE8 File Offset: 0x00038FE8
			public unsafe EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique FundType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedTypeFacts.PredefinedTypeInfo.NativeFieldInfoPtr_FundType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedTypeFacts.PredefinedTypeInfo.NativeFieldInfoPtr_FundType)) = value;
				}
			}

			// Token: 0x170002AD RID: 685
			// (get) Token: 0x060009E3 RID: 2531 RVA: 0x0003AE0C File Offset: 0x0003900C
			// (set) Token: 0x060009E4 RID: 2532 RVA: 0x0003AE40 File Offset: 0x00039040
			public unsafe Type AssociatedSystemType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedTypeFacts.PredefinedTypeInfo.NativeFieldInfoPtr_AssociatedSystemType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredefinedTypeFacts.PredefinedTypeInfo.NativeFieldInfoPtr_AssociatedSystemType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A41 RID: 2625
			private static readonly IntPtr NativeFieldInfoPtr_Name;

			// Token: 0x04000A42 RID: 2626
			private static readonly IntPtr NativeFieldInfoPtr_FundType;

			// Token: 0x04000A43 RID: 2627
			private static readonly IntPtr NativeFieldInfoPtr_AssociatedSystemType;

			// Token: 0x04000A44 RID: 2628
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PredefinedType_Type_String_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0;

			// Token: 0x04000A45 RID: 2629
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PredefinedType_Type_String_0;
		}
	}
}
