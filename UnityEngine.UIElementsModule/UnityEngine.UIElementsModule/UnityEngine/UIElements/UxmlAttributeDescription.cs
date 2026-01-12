using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x020002C8 RID: 712
	public class UxmlAttributeDescription : Object
	{
		// Token: 0x0600260C RID: 9740 RVA: 0x000B39C0 File Offset: 0x000B1BC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 663037, RefRangeEnd = 663038, XrefRangeStart = 663035, XrefRangeEnd = 663037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlAttributeDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x0600260D RID: 9741 RVA: 0x000B3A0C File Offset: 0x000B1C0C
		// (set) Token: 0x0600260E RID: 9742 RVA: 0x000B3A58 File Offset: 0x000B1C58
		public unsafe string name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.NativeMethodInfoPtr_set_name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06002625 RID: 9765 RVA: 0x000B42B8 File Offset: 0x000B24B8
		// (set) Token: 0x0600260F RID: 9743 RVA: 0x000B3AB4 File Offset: 0x000B1CB4
		public unsafe IEnumerable<string> obsoleteNames
		{
			get
			{
				return this.m_ObsoleteNames;
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 663042, RefRangeEnd = 663050, XrefRangeStart = 663038, XrefRangeEnd = 663042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.NativeMethodInfoPtr_set_obsoleteNames_Public_set_Void_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06002626 RID: 9766 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002610 RID: 9744 RVA: 0x000B3B10 File Offset: 0x000B1D10
		public unsafe string type
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.NativeMethodInfoPtr_set_type_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06002627 RID: 9767 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002611 RID: 9745 RVA: 0x000B3B6C File Offset: 0x000B1D6C
		public unsafe string typeNamespace
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.NativeMethodInfoPtr_set_typeNamespace_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06002628 RID: 9768 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002612 RID: 9746 RVA: 0x000B3BC8 File Offset: 0x000B1DC8
		public unsafe UxmlAttributeDescription.Use use
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.NativeMethodInfoPtr_set_use_Public_set_Void_Use_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06002629 RID: 9769 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002613 RID: 9747 RVA: 0x000B3C1C File Offset: 0x000B1E1C
		public unsafe UxmlTypeRestriction restriction
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.NativeMethodInfoPtr_set_restriction_Public_set_Void_UxmlTypeRestriction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x000B3C78 File Offset: 0x000B1E78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 663109, RefRangeEnd = 663111, XrefRangeStart = 663050, XrefRangeEnd = 663109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValueFromBagAsString(IUxmlAttributes bag, CreationContext cc, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.NativeMethodInfoPtr_TryGetValueFromBagAsString_Internal_Boolean_IUxmlAttributes_CreationContext_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000B3D24 File Offset: 0x000B1F24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 663112, RefRangeEnd = 663113, XrefRangeStart = 663111, XrefRangeEnd = 663112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValueFromBag<T>(IUxmlAttributes bag, CreationContext cc, Func<string, T, T> converterFunc, T defaultValue, ref T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converterFunc);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = defaultValue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultValue;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.MethodInfoStoreGeneric_TryGetValueFromBag_Protected_Boolean_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr2;
			value = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000B3E50 File Offset: 0x000B2050
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 663114, RefRangeEnd = 663115, XrefRangeStart = 663113, XrefRangeEnd = 663114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetValueFromBag<T>(IUxmlAttributes bag, CreationContext cc, Func<string, T, T> converterFunc, T defaultValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converterFunc);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = defaultValue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultValue;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeDescription.MethodInfoStoreGeneric_GetValueFromBag_Protected_T_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x000B3F40 File Offset: 0x000B2140
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlAttributeDescription()
		{
			Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlAttributeDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr);
			UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, "<name>k__BackingField");
			UxmlAttributeDescription.NativeFieldInfoPtr_m_ObsoleteNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, "m_ObsoleteNames");
			UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, "<type>k__BackingField");
			UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, "<typeNamespace>k__BackingField");
			UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_Use_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, "<use>k__BackingField");
			UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_UxmlTypeRestriction_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, "<restriction>k__BackingField");
			UxmlAttributeDescription.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667763);
			UxmlAttributeDescription.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667764);
			UxmlAttributeDescription.NativeMethodInfoPtr_set_name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667765);
			UxmlAttributeDescription.NativeMethodInfoPtr_set_obsoleteNames_Public_set_Void_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667766);
			UxmlAttributeDescription.NativeMethodInfoPtr_set_type_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667767);
			UxmlAttributeDescription.NativeMethodInfoPtr_set_typeNamespace_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667768);
			UxmlAttributeDescription.NativeMethodInfoPtr_set_use_Public_set_Void_Use_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667769);
			UxmlAttributeDescription.NativeMethodInfoPtr_set_restriction_Public_set_Void_UxmlTypeRestriction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667770);
			UxmlAttributeDescription.NativeMethodInfoPtr_TryGetValueFromBagAsString_Internal_Boolean_IUxmlAttributes_CreationContext_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667771);
			UxmlAttributeDescription.NativeMethodInfoPtr_TryGetValueFromBag_Protected_Boolean_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667772);
			UxmlAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Protected_T_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr, 100667773);
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x000022B4 File Offset: 0x000004B4
		public UxmlAttributeDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06002619 RID: 9753 RVA: 0x000B40C4 File Offset: 0x000B22C4
		// (set) Token: 0x0600261A RID: 9754 RVA: 0x000B40ED File Offset: 0x000B22ED
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600261B RID: 9755 RVA: 0x000B4114 File Offset: 0x000B2314
		// (set) Token: 0x0600261C RID: 9756 RVA: 0x000B4148 File Offset: 0x000B2348
		public unsafe Il2CppStringArray m_ObsoleteNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_m_ObsoleteNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_m_ObsoleteNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x0600261D RID: 9757 RVA: 0x000B4170 File Offset: 0x000B2370
		// (set) Token: 0x0600261E RID: 9758 RVA: 0x000B4199 File Offset: 0x000B2399
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x0600261F RID: 9759 RVA: 0x000B41C0 File Offset: 0x000B23C0
		// (set) Token: 0x06002620 RID: 9760 RVA: 0x000B41E9 File Offset: 0x000B23E9
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06002621 RID: 9761 RVA: 0x000B4210 File Offset: 0x000B2410
		// (set) Token: 0x06002622 RID: 9762 RVA: 0x000B4238 File Offset: 0x000B2438
		public unsafe UxmlAttributeDescription.Use field_Private_Use_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_Use_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_Use_0)) = value;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06002623 RID: 9763 RVA: 0x000B425C File Offset: 0x000B245C
		// (set) Token: 0x06002624 RID: 9764 RVA: 0x000B4290 File Offset: 0x000B2490
		public unsafe UxmlTypeRestriction field_Private_UxmlTypeRestriction_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_UxmlTypeRestriction_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlTypeRestriction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeDescription.NativeFieldInfoPtr_field_Private_UxmlTypeRestriction_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001AB4 RID: 6836
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04001AB5 RID: 6837
		private static readonly IntPtr NativeFieldInfoPtr_m_ObsoleteNames;

		// Token: 0x04001AB6 RID: 6838
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04001AB7 RID: 6839
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x04001AB8 RID: 6840
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Use_0;

		// Token: 0x04001AB9 RID: 6841
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UxmlTypeRestriction_0;

		// Token: 0x04001ABA RID: 6842
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001ABB RID: 6843
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x04001ABC RID: 6844
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Public_set_Void_String_0;

		// Token: 0x04001ABD RID: 6845
		private static readonly IntPtr NativeMethodInfoPtr_set_obsoleteNames_Public_set_Void_IEnumerable_1_String_0;

		// Token: 0x04001ABE RID: 6846
		private static readonly IntPtr NativeMethodInfoPtr_set_type_Protected_set_Void_String_0;

		// Token: 0x04001ABF RID: 6847
		private static readonly IntPtr NativeMethodInfoPtr_set_typeNamespace_Protected_set_Void_String_0;

		// Token: 0x04001AC0 RID: 6848
		private static readonly IntPtr NativeMethodInfoPtr_set_use_Public_set_Void_Use_0;

		// Token: 0x04001AC1 RID: 6849
		private static readonly IntPtr NativeMethodInfoPtr_set_restriction_Public_set_Void_UxmlTypeRestriction_0;

		// Token: 0x04001AC2 RID: 6850
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValueFromBagAsString_Internal_Boolean_IUxmlAttributes_CreationContext_byref_String_0;

		// Token: 0x04001AC3 RID: 6851
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValueFromBag_Protected_Boolean_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_byref_T_0;

		// Token: 0x04001AC4 RID: 6852
		private static readonly IntPtr NativeMethodInfoPtr_GetValueFromBag_Protected_T_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_0;

		// Token: 0x020002C9 RID: 713
		public enum Use
		{
			// Token: 0x04001AC6 RID: 6854
			None,
			// Token: 0x04001AC7 RID: 6855
			Optional,
			// Token: 0x04001AC8 RID: 6856
			Prohibited,
			// Token: 0x04001AC9 RID: 6857
			Required
		}

		// Token: 0x020002CA RID: 714
		private sealed class MethodInfoStoreGeneric_TryGetValueFromBag_Protected_Boolean_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_byref_T_0<T>
		{
			// Token: 0x04001ACA RID: 6858
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UxmlAttributeDescription.NativeMethodInfoPtr_TryGetValueFromBag_Protected_Boolean_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_byref_T_0, Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020002CB RID: 715
		private sealed class MethodInfoStoreGeneric_GetValueFromBag_Protected_T_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_0<T>
		{
			// Token: 0x04001ACB RID: 6859
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UxmlAttributeDescription.NativeMethodInfoPtr_GetValueFromBag_Protected_T_IUxmlAttributes_CreationContext_Func_3_String_T_T_T_0, Il2CppClassPointerStore<UxmlAttributeDescription>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
