using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Globalization;

namespace Il2CppSystem.ComponentModel.Design
{
	// Token: 0x02000306 RID: 774
	public class DesignerOptionService : Object
	{
		// Token: 0x06002C7E RID: 11390 RVA: 0x000DF5C8 File Offset: 0x000DD7C8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PopulateOptionCollection(DesignerOptionService.DesignerOptionCollection options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DesignerOptionService.NativeMethodInfoPtr_PopulateOptionCollection_Protected_Virtual_New_Void_DesignerOptionCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000DF62C File Offset: 0x000DD82C
		// Note: this type is marked as 'beforefieldinit'.
		static DesignerOptionService()
		{
			Il2CppClassPointerStore<DesignerOptionService>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel.Design", "DesignerOptionService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DesignerOptionService>.NativeClassPtr);
			DesignerOptionService.NativeMethodInfoPtr_PopulateOptionCollection_Protected_Virtual_New_Void_DesignerOptionCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService>.NativeClassPtr, 100668655);
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x0000257C File Offset: 0x0000077C
		public DesignerOptionService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040022BE RID: 8894
		private static readonly IntPtr NativeMethodInfoPtr_PopulateOptionCollection_Protected_Virtual_New_Void_DesignerOptionCollection_0;

		// Token: 0x02000307 RID: 775
		[DefaultMember("Item")]
		public sealed class DesignerOptionCollection : Object
		{
			// Token: 0x17000DB5 RID: 3509
			// (get) Token: 0x06002C81 RID: 11393 RVA: 0x000DF668 File Offset: 0x000DD868
			public unsafe int Count
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615245, XrefRangeEnd = 615247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000DB6 RID: 3510
			// (get) Token: 0x06002C82 RID: 11394 RVA: 0x000DF6B8 File Offset: 0x000DD8B8
			public unsafe string Name
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17000DB7 RID: 3511
			// (get) Token: 0x06002C83 RID: 11395 RVA: 0x000DF704 File Offset: 0x000DD904
			public unsafe PropertyDescriptorCollection Properties
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 615325, RefRangeEnd = 615327, XrefRangeStart = 615247, XrefRangeEnd = 615325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_get_Properties_Public_get_PropertyDescriptorCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
				}
			}

			// Token: 0x06002C84 RID: 11396 RVA: 0x000DF75C File Offset: 0x000DD95C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615327, XrefRangeEnd = 615329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CopyTo(Array array, int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C85 RID: 11397 RVA: 0x000DF7C8 File Offset: 0x000DD9C8
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 615334, RefRangeEnd = 615339, XrefRangeStart = 615329, XrefRangeEnd = 615334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EnsurePopulated()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_EnsurePopulated_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C86 RID: 11398 RVA: 0x000DF80C File Offset: 0x000DDA0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615339, XrefRangeEnd = 615341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x17000DB8 RID: 3512
			// (get) Token: 0x06002C87 RID: 11399 RVA: 0x000DF864 File Offset: 0x000DDA64
			public unsafe bool System.Collections.ICollection.IsSynchronized
			{
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000DB9 RID: 3513
			// (get) Token: 0x06002C88 RID: 11400 RVA: 0x000DF8B4 File Offset: 0x000DDAB4
			public unsafe Object System.Collections.ICollection.SyncRoot
			{
				[CallerCount(941)]
				[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002C89 RID: 11401 RVA: 0x000DF90C File Offset: 0x000DDB0C
			// Note: this type is marked as 'beforefieldinit'.
			static DesignerOptionCollection()
			{
				Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DesignerOptionService>.NativeClassPtr, "DesignerOptionCollection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr);
				DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__service = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, "_service");
				DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, "_name");
				DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, "_value");
				DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__children = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, "_children");
				DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, "_properties");
				DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, 100668656);
				DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, 100668657);
				DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_get_Properties_Public_get_PropertyDescriptorCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, 100668658);
				DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, 100668659);
				DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_EnsurePopulated_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, 100668660);
				DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, 100668661);
				DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, 100668662);
				DesignerOptionService.DesignerOptionCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, 100668663);
			}

			// Token: 0x06002C8A RID: 11402 RVA: 0x0000257C File Offset: 0x0000077C
			public DesignerOptionCollection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000DB0 RID: 3504
			// (get) Token: 0x06002C8B RID: 11403 RVA: 0x000DFA3C File Offset: 0x000DDC3C
			// (set) Token: 0x06002C8C RID: 11404 RVA: 0x000DFA70 File Offset: 0x000DDC70
			public unsafe DesignerOptionService _service
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__service);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerOptionService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__service), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DB1 RID: 3505
			// (get) Token: 0x06002C8D RID: 11405 RVA: 0x000DFA98 File Offset: 0x000DDC98
			// (set) Token: 0x06002C8E RID: 11406 RVA: 0x000DFAC1 File Offset: 0x000DDCC1
			public unsafe string _name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000DB2 RID: 3506
			// (get) Token: 0x06002C8F RID: 11407 RVA: 0x000DFAE8 File Offset: 0x000DDCE8
			// (set) Token: 0x06002C90 RID: 11408 RVA: 0x000DFB1C File Offset: 0x000DDD1C
			public unsafe Object _value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DB3 RID: 3507
			// (get) Token: 0x06002C91 RID: 11409 RVA: 0x000DFB44 File Offset: 0x000DDD44
			// (set) Token: 0x06002C92 RID: 11410 RVA: 0x000DFB78 File Offset: 0x000DDD78
			public unsafe ArrayList _children
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__children);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__children), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DB4 RID: 3508
			// (get) Token: 0x06002C93 RID: 11411 RVA: 0x000DFBA0 File Offset: 0x000DDDA0
			// (set) Token: 0x06002C94 RID: 11412 RVA: 0x000DFBD4 File Offset: 0x000DDDD4
			public unsafe PropertyDescriptorCollection _properties
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__properties);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.NativeFieldInfoPtr__properties), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040022BF RID: 8895
			private static readonly IntPtr NativeFieldInfoPtr__service;

			// Token: 0x040022C0 RID: 8896
			private static readonly IntPtr NativeFieldInfoPtr__name;

			// Token: 0x040022C1 RID: 8897
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x040022C2 RID: 8898
			private static readonly IntPtr NativeFieldInfoPtr__children;

			// Token: 0x040022C3 RID: 8899
			private static readonly IntPtr NativeFieldInfoPtr__properties;

			// Token: 0x040022C4 RID: 8900
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x040022C5 RID: 8901
			private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

			// Token: 0x040022C6 RID: 8902
			private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Public_get_PropertyDescriptorCollection_0;

			// Token: 0x040022C7 RID: 8903
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0;

			// Token: 0x040022C8 RID: 8904
			private static readonly IntPtr NativeMethodInfoPtr_EnsurePopulated_Private_Void_0;

			// Token: 0x040022C9 RID: 8905
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

			// Token: 0x040022CA RID: 8906
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x040022CB RID: 8907
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x02000308 RID: 776
			public sealed class WrappedPropertyDescriptor : PropertyDescriptor
			{
				// Token: 0x06002C95 RID: 11413 RVA: 0x000DFBFC File Offset: 0x000DDDFC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615232, XrefRangeEnd = 615236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe WrappedPropertyDescriptor(PropertyDescriptor property, Object target)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_PropertyDescriptor_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x17000DBC RID: 3516
				// (get) Token: 0x06002C96 RID: 11414 RVA: 0x000DFC78 File Offset: 0x000DDE78
				public unsafe override AttributeCollection Attributes
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615236, XrefRangeEnd = 615237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_get_Attributes_Public_Virtual_get_AttributeCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeCollection>(intPtr3) : null;
					}
				}

				// Token: 0x17000DBD RID: 3517
				// (get) Token: 0x06002C97 RID: 11415 RVA: 0x000DFCD0 File Offset: 0x000DDED0
				public unsafe override Type ComponentType
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615237, XrefRangeEnd = 615238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
					}
				}

				// Token: 0x17000DBE RID: 3518
				// (get) Token: 0x06002C98 RID: 11416 RVA: 0x000DFD28 File Offset: 0x000DDF28
				public unsafe override bool IsReadOnly
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615238, XrefRangeEnd = 615239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x17000DBF RID: 3519
				// (get) Token: 0x06002C99 RID: 11417 RVA: 0x000DFD78 File Offset: 0x000DDF78
				public unsafe override Type PropertyType
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615239, XrefRangeEnd = 615240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
					}
				}

				// Token: 0x06002C9A RID: 11418 RVA: 0x000DFDD0 File Offset: 0x000DDFD0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615240, XrefRangeEnd = 615241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override bool CanResetValue(Object component)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06002C9B RID: 11419 RVA: 0x000DFE38 File Offset: 0x000DE038
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615241, XrefRangeEnd = 615242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override Object GetValue(Object component)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06002C9C RID: 11420 RVA: 0x000DFEA8 File Offset: 0x000DE0A8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615242, XrefRangeEnd = 615243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void ResetValue(Object component)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06002C9D RID: 11421 RVA: 0x000DFF04 File Offset: 0x000DE104
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615243, XrefRangeEnd = 615244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void SetValue(Object component, Object value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06002C9E RID: 11422 RVA: 0x000DFF78 File Offset: 0x000DE178
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615244, XrefRangeEnd = 615245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override bool ShouldSerializeValue(Object component)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06002C9F RID: 11423 RVA: 0x000DFFE0 File Offset: 0x000DE1E0
				// Note: this type is marked as 'beforefieldinit'.
				static WrappedPropertyDescriptor()
				{
					Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection>.NativeClassPtr, "WrappedPropertyDescriptor");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, "target");
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeFieldInfoPtr_property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, "property");
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_PropertyDescriptor_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668664);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_get_Attributes_Public_Virtual_get_AttributeCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668665);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668666);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668667);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668668);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668669);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668670);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668671);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668672);
					DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor>.NativeClassPtr, 100668673);
				}

				// Token: 0x06002CA0 RID: 11424 RVA: 0x000C9768 File Offset: 0x000C7968
				public WrappedPropertyDescriptor(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000DBA RID: 3514
				// (get) Token: 0x06002CA1 RID: 11425 RVA: 0x000E00FC File Offset: 0x000DE2FC
				// (set) Token: 0x06002CA2 RID: 11426 RVA: 0x000E0130 File Offset: 0x000DE330
				public unsafe Object target
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeFieldInfoPtr_target);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000DBB RID: 3515
				// (get) Token: 0x06002CA3 RID: 11427 RVA: 0x000E0158 File Offset: 0x000DE358
				// (set) Token: 0x06002CA4 RID: 11428 RVA: 0x000E018C File Offset: 0x000DE38C
				public unsafe PropertyDescriptor property
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeFieldInfoPtr_property);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDescriptor>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionCollection.WrappedPropertyDescriptor.NativeFieldInfoPtr_property), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040022CC RID: 8908
				private static readonly IntPtr NativeFieldInfoPtr_target;

				// Token: 0x040022CD RID: 8909
				private static readonly IntPtr NativeFieldInfoPtr_property;

				// Token: 0x040022CE RID: 8910
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PropertyDescriptor_Object_0;

				// Token: 0x040022CF RID: 8911
				private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_Virtual_get_AttributeCollection_0;

				// Token: 0x040022D0 RID: 8912
				private static readonly IntPtr NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0;

				// Token: 0x040022D1 RID: 8913
				private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0;

				// Token: 0x040022D2 RID: 8914
				private static readonly IntPtr NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0;

				// Token: 0x040022D3 RID: 8915
				private static readonly IntPtr NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0;

				// Token: 0x040022D4 RID: 8916
				private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0;

				// Token: 0x040022D5 RID: 8917
				private static readonly IntPtr NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0;

				// Token: 0x040022D6 RID: 8918
				private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0;

				// Token: 0x040022D7 RID: 8919
				private static readonly IntPtr NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0;
			}
		}

		// Token: 0x02000309 RID: 777
		public sealed class DesignerOptionConverter : TypeConverter
		{
			// Token: 0x06002CA5 RID: 11429 RVA: 0x000E01B4 File Offset: 0x000DE3B4
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool GetPropertiesSupported(ITypeDescriptorContext cxt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cxt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionConverter.NativeMethodInfoPtr_GetPropertiesSupported_Public_Virtual_Boolean_ITypeDescriptorContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002CA6 RID: 11430 RVA: 0x000E021C File Offset: 0x000DE41C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615346, XrefRangeEnd = 615398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext cxt, Object value, Il2CppReferenceArray<Attribute> attributes)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cxt);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionConverter.NativeMethodInfoPtr_GetProperties_Public_Virtual_PropertyDescriptorCollection_ITypeDescriptorContext_Object_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}

			// Token: 0x06002CA7 RID: 11431 RVA: 0x000E02BC File Offset: 0x000DE4BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615398, XrefRangeEnd = 615410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Object ConvertTo(ITypeDescriptorContext cxt, CultureInfo culture, Object value, Type destinationType)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cxt);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionConverter.NativeMethodInfoPtr_ConvertTo_Public_Virtual_Object_ITypeDescriptorContext_CultureInfo_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06002CA8 RID: 11432 RVA: 0x000E0374 File Offset: 0x000DE574
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DesignerOptionConverter()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionConverter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002CA9 RID: 11433 RVA: 0x000E03C0 File Offset: 0x000DE5C0
			// Note: this type is marked as 'beforefieldinit'.
			static DesignerOptionConverter()
			{
				Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DesignerOptionService>.NativeClassPtr, "DesignerOptionConverter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter>.NativeClassPtr);
				DesignerOptionService.DesignerOptionConverter.NativeMethodInfoPtr_GetPropertiesSupported_Public_Virtual_Boolean_ITypeDescriptorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter>.NativeClassPtr, 100668674);
				DesignerOptionService.DesignerOptionConverter.NativeMethodInfoPtr_GetProperties_Public_Virtual_PropertyDescriptorCollection_ITypeDescriptorContext_Object_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter>.NativeClassPtr, 100668675);
				DesignerOptionService.DesignerOptionConverter.NativeMethodInfoPtr_ConvertTo_Public_Virtual_Object_ITypeDescriptorContext_CultureInfo_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter>.NativeClassPtr, 100668676);
				DesignerOptionService.DesignerOptionConverter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter>.NativeClassPtr, 100668677);
			}

			// Token: 0x06002CAA RID: 11434 RVA: 0x000302DC File Offset: 0x0002E4DC
			public DesignerOptionConverter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040022D8 RID: 8920
			private static readonly IntPtr NativeMethodInfoPtr_GetPropertiesSupported_Public_Virtual_Boolean_ITypeDescriptorContext_0;

			// Token: 0x040022D9 RID: 8921
			private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Virtual_PropertyDescriptorCollection_ITypeDescriptorContext_Object_Il2CppReferenceArray_1_Attribute_0;

			// Token: 0x040022DA RID: 8922
			private static readonly IntPtr NativeMethodInfoPtr_ConvertTo_Public_Virtual_Object_ITypeDescriptorContext_CultureInfo_Object_Type_0;

			// Token: 0x040022DB RID: 8923
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0200030A RID: 778
			public class OptionPropertyDescriptor : PropertyDescriptor
			{
				// Token: 0x06002CAB RID: 11435 RVA: 0x000E043C File Offset: 0x000DE63C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615341, XrefRangeEnd = 615344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe OptionPropertyDescriptor(DesignerOptionService.DesignerOptionCollection option)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_DesignerOptionCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x17000DC1 RID: 3521
				// (get) Token: 0x06002CAC RID: 11436 RVA: 0x000E04A0 File Offset: 0x000DE6A0
				public unsafe override Type ComponentType
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615344, XrefRangeEnd = 615346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
					}
				}

				// Token: 0x17000DC2 RID: 3522
				// (get) Token: 0x06002CAD RID: 11437 RVA: 0x000E0504 File Offset: 0x000DE704
				public unsafe override bool IsReadOnly
				{
					[CallerCount(21)]
					[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x17000DC3 RID: 3523
				// (get) Token: 0x06002CAE RID: 11438 RVA: 0x000E0560 File Offset: 0x000DE760
				public unsafe override Type PropertyType
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
					}
				}

				// Token: 0x06002CAF RID: 11439 RVA: 0x000E05C4 File Offset: 0x000DE7C4
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override bool CanResetValue(Object component)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06002CB0 RID: 11440 RVA: 0x000E0638 File Offset: 0x000DE838
				[CallerCount(0)]
				public unsafe override Object GetValue(Object component)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06002CB1 RID: 11441 RVA: 0x000E06B0 File Offset: 0x000DE8B0
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void ResetValue(Object component)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06002CB2 RID: 11442 RVA: 0x000E0714 File Offset: 0x000DE914
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void SetValue(Object component, Object value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06002CB3 RID: 11443 RVA: 0x000E0790 File Offset: 0x000DE990
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override bool ShouldSerializeValue(Object component)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06002CB4 RID: 11444 RVA: 0x000E0804 File Offset: 0x000DEA04
				// Note: this type is marked as 'beforefieldinit'.
				static OptionPropertyDescriptor()
				{
					Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter>.NativeClassPtr, "OptionPropertyDescriptor");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr);
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeFieldInfoPtr__option = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, "_option");
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr__ctor_Internal_Void_DesignerOptionCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, 100668678);
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, 100668679);
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, 100668680);
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, 100668681);
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, 100668682);
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, 100668683);
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, 100668684);
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, 100668685);
					DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor>.NativeClassPtr, 100668686);
				}

				// Token: 0x06002CB5 RID: 11445 RVA: 0x000C9768 File Offset: 0x000C7968
				public OptionPropertyDescriptor(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000DC0 RID: 3520
				// (get) Token: 0x06002CB6 RID: 11446 RVA: 0x000E08F8 File Offset: 0x000DEAF8
				// (set) Token: 0x06002CB7 RID: 11447 RVA: 0x000E092C File Offset: 0x000DEB2C
				public unsafe DesignerOptionService.DesignerOptionCollection _option
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeFieldInfoPtr__option);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerOptionService.DesignerOptionCollection>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerOptionService.DesignerOptionConverter.OptionPropertyDescriptor.NativeFieldInfoPtr__option), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040022DC RID: 8924
				private static readonly IntPtr NativeFieldInfoPtr__option;

				// Token: 0x040022DD RID: 8925
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DesignerOptionCollection_0;

				// Token: 0x040022DE RID: 8926
				private static readonly IntPtr NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0;

				// Token: 0x040022DF RID: 8927
				private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0;

				// Token: 0x040022E0 RID: 8928
				private static readonly IntPtr NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0;

				// Token: 0x040022E1 RID: 8929
				private static readonly IntPtr NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0;

				// Token: 0x040022E2 RID: 8930
				private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0;

				// Token: 0x040022E3 RID: 8931
				private static readonly IntPtr NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0;

				// Token: 0x040022E4 RID: 8932
				private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0;

				// Token: 0x040022E5 RID: 8933
				private static readonly IntPtr NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0;
			}
		}
	}
}
