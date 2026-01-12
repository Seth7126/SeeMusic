using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002D1 RID: 721
	public class TypeDescriptionProvider : Object
	{
		// Token: 0x060029D3 RID: 10707 RVA: 0x000D1414 File Offset: 0x000CF614
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeDescriptionProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptionProvider.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x000D1460 File Offset: 0x000CF660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610305, XrefRangeEnd = 610311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object CreateInstance(IServiceProvider provider, Type objectType, Il2CppReferenceArray<Type> argTypes, Il2CppReferenceArray<Object> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argTypes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeDescriptionProvider.NativeMethodInfoPtr_CreateInstance_Public_Virtual_New_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060029D5 RID: 10709 RVA: 0x000D1520 File Offset: 0x000CF720
		[CallerCount(0)]
		public unsafe virtual IDictionary GetCache(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeDescriptionProvider.NativeMethodInfoPtr_GetCache_Public_Virtual_New_IDictionary_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x060029D6 RID: 10710 RVA: 0x000D1598 File Offset: 0x000CF798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610311, XrefRangeEnd = 610316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ICustomTypeDescriptor GetExtendedTypeDescriptor(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedTypeDescriptor_Public_Virtual_New_ICustomTypeDescriptor_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
			}
		}

		// Token: 0x060029D7 RID: 10711 RVA: 0x000D1610 File Offset: 0x000CF810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610316, XrefRangeEnd = 610326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppReferenceArray<IExtenderProvider> GetExtenderProviders(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeDescriptionProvider.NativeMethodInfoPtr_GetExtenderProviders_FamOrAssem_Virtual_New_Il2CppReferenceArray_1_IExtenderProvider_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IExtenderProvider>>(intPtr3) : null;
			}
		}

		// Token: 0x060029D8 RID: 10712 RVA: 0x000D1688 File Offset: 0x000CF888
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 610326, RefRangeEnd = 610327, XrefRangeStart = 610326, XrefRangeEnd = 610326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetReflectionType(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptionProvider.NativeMethodInfoPtr_GetReflectionType_Public_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x000D16F8 File Offset: 0x000CF8F8
		[CallerCount(0)]
		public unsafe virtual Type GetReflectionType(Type objectType, Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeDescriptionProvider.NativeMethodInfoPtr_GetReflectionType_Public_Virtual_New_Type_Type_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x000D1788 File Offset: 0x000CF988
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 610327, RefRangeEnd = 610331, XrefRangeStart = 610327, XrefRangeEnd = 610327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ICustomTypeDescriptor GetTypeDescriptor(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptionProvider.NativeMethodInfoPtr_GetTypeDescriptor_Public_ICustomTypeDescriptor_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
			}
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x000D17F8 File Offset: 0x000CF9F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 610339, RefRangeEnd = 610340, XrefRangeStart = 610331, XrefRangeEnd = 610339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ICustomTypeDescriptor GetTypeDescriptor(Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptionProvider.NativeMethodInfoPtr_GetTypeDescriptor_Public_ICustomTypeDescriptor_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
			}
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x000D1868 File Offset: 0x000CFA68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610340, XrefRangeEnd = 610345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, Object instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeDescriptionProvider.NativeMethodInfoPtr_GetTypeDescriptor_Public_Virtual_New_ICustomTypeDescriptor_Type_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomTypeDescriptor>(intPtr3) : null;
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x000D18F8 File Offset: 0x000CFAF8
		// Note: this type is marked as 'beforefieldinit'.
		static TypeDescriptionProvider()
		{
			Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "TypeDescriptionProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr);
			TypeDescriptionProvider.NativeFieldInfoPtr__parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, "_parent");
			TypeDescriptionProvider.NativeFieldInfoPtr__emptyDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, "_emptyDescriptor");
			TypeDescriptionProvider.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668313);
			TypeDescriptionProvider.NativeMethodInfoPtr_CreateInstance_Public_Virtual_New_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668314);
			TypeDescriptionProvider.NativeMethodInfoPtr_GetCache_Public_Virtual_New_IDictionary_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668315);
			TypeDescriptionProvider.NativeMethodInfoPtr_GetExtendedTypeDescriptor_Public_Virtual_New_ICustomTypeDescriptor_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668316);
			TypeDescriptionProvider.NativeMethodInfoPtr_GetExtenderProviders_FamOrAssem_Virtual_New_Il2CppReferenceArray_1_IExtenderProvider_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668317);
			TypeDescriptionProvider.NativeMethodInfoPtr_GetReflectionType_Public_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668318);
			TypeDescriptionProvider.NativeMethodInfoPtr_GetReflectionType_Public_Virtual_New_Type_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668319);
			TypeDescriptionProvider.NativeMethodInfoPtr_GetTypeDescriptor_Public_ICustomTypeDescriptor_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668320);
			TypeDescriptionProvider.NativeMethodInfoPtr_GetTypeDescriptor_Public_ICustomTypeDescriptor_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668321);
			TypeDescriptionProvider.NativeMethodInfoPtr_GetTypeDescriptor_Public_Virtual_New_ICustomTypeDescriptor_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, 100668322);
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x0000257C File Offset: 0x0000077C
		public TypeDescriptionProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x060029DF RID: 10719 RVA: 0x000D1A18 File Offset: 0x000CFC18
		// (set) Token: 0x060029E0 RID: 10720 RVA: 0x000D1A4C File Offset: 0x000CFC4C
		public unsafe TypeDescriptionProvider _parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptionProvider.NativeFieldInfoPtr__parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeDescriptionProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptionProvider.NativeFieldInfoPtr__parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x060029E1 RID: 10721 RVA: 0x000D1A74 File Offset: 0x000CFC74
		// (set) Token: 0x060029E2 RID: 10722 RVA: 0x000D1AA8 File Offset: 0x000CFCA8
		public unsafe TypeDescriptionProvider.EmptyCustomTypeDescriptor _emptyDescriptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptionProvider.NativeFieldInfoPtr__emptyDescriptor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeDescriptionProvider.EmptyCustomTypeDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDescriptionProvider.NativeFieldInfoPtr__emptyDescriptor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040020F6 RID: 8438
		private static readonly IntPtr NativeFieldInfoPtr__parent;

		// Token: 0x040020F7 RID: 8439
		private static readonly IntPtr NativeFieldInfoPtr__emptyDescriptor;

		// Token: 0x040020F8 RID: 8440
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040020F9 RID: 8441
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Public_Virtual_New_Object_IServiceProvider_Type_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040020FA RID: 8442
		private static readonly IntPtr NativeMethodInfoPtr_GetCache_Public_Virtual_New_IDictionary_Object_0;

		// Token: 0x040020FB RID: 8443
		private static readonly IntPtr NativeMethodInfoPtr_GetExtendedTypeDescriptor_Public_Virtual_New_ICustomTypeDescriptor_Object_0;

		// Token: 0x040020FC RID: 8444
		private static readonly IntPtr NativeMethodInfoPtr_GetExtenderProviders_FamOrAssem_Virtual_New_Il2CppReferenceArray_1_IExtenderProvider_Object_0;

		// Token: 0x040020FD RID: 8445
		private static readonly IntPtr NativeMethodInfoPtr_GetReflectionType_Public_Type_Type_0;

		// Token: 0x040020FE RID: 8446
		private static readonly IntPtr NativeMethodInfoPtr_GetReflectionType_Public_Virtual_New_Type_Type_Object_0;

		// Token: 0x040020FF RID: 8447
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeDescriptor_Public_ICustomTypeDescriptor_Type_0;

		// Token: 0x04002100 RID: 8448
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeDescriptor_Public_ICustomTypeDescriptor_Object_0;

		// Token: 0x04002101 RID: 8449
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeDescriptor_Public_Virtual_New_ICustomTypeDescriptor_Type_Object_0;

		// Token: 0x020002D2 RID: 722
		public sealed class EmptyCustomTypeDescriptor : CustomTypeDescriptor
		{
			// Token: 0x060029E3 RID: 10723 RVA: 0x000D1AD0 File Offset: 0x000CFCD0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EmptyCustomTypeDescriptor()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDescriptionProvider.EmptyCustomTypeDescriptor>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDescriptionProvider.EmptyCustomTypeDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060029E4 RID: 10724 RVA: 0x000D1B1B File Offset: 0x000CFD1B
			// Note: this type is marked as 'beforefieldinit'.
			static EmptyCustomTypeDescriptor()
			{
				Il2CppClassPointerStore<TypeDescriptionProvider.EmptyCustomTypeDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeDescriptionProvider>.NativeClassPtr, "EmptyCustomTypeDescriptor");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDescriptionProvider.EmptyCustomTypeDescriptor>.NativeClassPtr);
				TypeDescriptionProvider.EmptyCustomTypeDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDescriptionProvider.EmptyCustomTypeDescriptor>.NativeClassPtr, 100668323);
			}

			// Token: 0x060029E5 RID: 10725 RVA: 0x000D1B4F File Offset: 0x000CFD4F
			public EmptyCustomTypeDescriptor(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04002102 RID: 8450
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
