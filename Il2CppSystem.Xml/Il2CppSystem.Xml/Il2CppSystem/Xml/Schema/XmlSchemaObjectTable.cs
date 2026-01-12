using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000236 RID: 566
	public class XmlSchemaObjectTable : Object
	{
		// Token: 0x06002B42 RID: 11074 RVA: 0x000E7C78 File Offset: 0x000E5E78
		[CallerCount(39)]
		[CachedScanResults(RefRangeStart = 545559, RefRangeEnd = 545598, XrefRangeStart = 545543, XrefRangeEnd = 545559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaObjectTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x000E7CC4 File Offset: 0x000E5EC4
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 545605, RefRangeEnd = 545628, XrefRangeStart = 545598, XrefRangeEnd = 545605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(XmlQualifiedName name, XmlSchemaObject value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_Add_Internal_Void_XmlQualifiedName_XmlSchemaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x000E7D38 File Offset: 0x000E5F38
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 545634, RefRangeEnd = 545644, XrefRangeStart = 545628, XrefRangeEnd = 545634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(XmlQualifiedName name, XmlSchemaObject value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_Insert_Internal_Void_XmlQualifiedName_XmlSchemaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B45 RID: 11077 RVA: 0x000E7DAC File Offset: 0x000E5FAC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 545656, RefRangeEnd = 545661, XrefRangeStart = 545644, XrefRangeEnd = 545656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Replace(XmlQualifiedName name, XmlSchemaObject value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_Replace_Internal_Void_XmlQualifiedName_XmlSchemaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B46 RID: 11078 RVA: 0x000E7E20 File Offset: 0x000E6020
		[CallerCount(64)]
		[CachedScanResults(RefRangeStart = 545666, RefRangeEnd = 545730, XrefRangeStart = 545661, XrefRangeEnd = 545666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x000E7E64 File Offset: 0x000E6064
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 545740, RefRangeEnd = 545747, XrefRangeStart = 545730, XrefRangeEnd = 545740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(XmlQualifiedName name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_Remove_Internal_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x000E7EC0 File Offset: 0x000E60C0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 545752, RefRangeEnd = 545757, XrefRangeStart = 545747, XrefRangeEnd = 545752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindIndexByValue(XmlSchemaObject xso)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xso);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_FindIndexByValue_Private_Int32_XmlSchemaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06002B49 RID: 11081 RVA: 0x000E7F28 File Offset: 0x000E6128
		public unsafe int Count
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 545761, RefRangeEnd = 545766, XrefRangeStart = 545757, XrefRangeEnd = 545761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x000E7F78 File Offset: 0x000E6178
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545770, RefRangeEnd = 545771, XrefRangeStart = 545766, XrefRangeEnd = 545770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(XmlQualifiedName name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_Contains_Public_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EAB RID: 3755
		public unsafe XmlSchemaObject this[XmlQualifiedName name]
		{
			[CallerCount(96)]
			[CachedScanResults(RefRangeStart = 545774, RefRangeEnd = 545870, XrefRangeStart = 545771, XrefRangeEnd = 545774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_get_Item_Public_get_XmlSchemaObject_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr3) : null;
				}
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06002B4C RID: 11084 RVA: 0x000E8050 File Offset: 0x000E6250
		public unsafe ICollection Values
		{
			[CallerCount(85)]
			[CachedScanResults(RefRangeStart = 545878, RefRangeEnd = 545963, XrefRangeStart = 545870, XrefRangeEnd = 545878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_get_Values_Public_get_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x000E80A8 File Offset: 0x000E62A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 545971, RefRangeEnd = 545974, XrefRangeStart = 545963, XrefRangeEnd = 545971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionaryEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.NativeMethodInfoPtr_GetEnumerator_Public_IDictionaryEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionaryEnumerator>(intPtr3) : null;
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x000E8100 File Offset: 0x000E6300
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaObjectTable()
		{
			Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaObjectTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr);
			XmlSchemaObjectTable.NativeFieldInfoPtr_table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, "table");
			XmlSchemaObjectTable.NativeFieldInfoPtr_entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, "entries");
			XmlSchemaObjectTable.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100668994);
			XmlSchemaObjectTable.NativeMethodInfoPtr_Add_Internal_Void_XmlQualifiedName_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100668995);
			XmlSchemaObjectTable.NativeMethodInfoPtr_Insert_Internal_Void_XmlQualifiedName_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100668996);
			XmlSchemaObjectTable.NativeMethodInfoPtr_Replace_Internal_Void_XmlQualifiedName_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100668997);
			XmlSchemaObjectTable.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100668998);
			XmlSchemaObjectTable.NativeMethodInfoPtr_Remove_Internal_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100668999);
			XmlSchemaObjectTable.NativeMethodInfoPtr_FindIndexByValue_Private_Int32_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100669000);
			XmlSchemaObjectTable.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100669001);
			XmlSchemaObjectTable.NativeMethodInfoPtr_Contains_Public_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100669002);
			XmlSchemaObjectTable.NativeMethodInfoPtr_get_Item_Public_get_XmlSchemaObject_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100669003);
			XmlSchemaObjectTable.NativeMethodInfoPtr_get_Values_Public_get_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100669004);
			XmlSchemaObjectTable.NativeMethodInfoPtr_GetEnumerator_Public_IDictionaryEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, 100669005);
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlSchemaObjectTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x000E8248 File Offset: 0x000E6448
		// (set) Token: 0x06002B51 RID: 11089 RVA: 0x000E827C File Offset: 0x000E647C
		public unsafe Dictionary<XmlQualifiedName, XmlSchemaObject> table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.NativeFieldInfoPtr_table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, XmlSchemaObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.NativeFieldInfoPtr_table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x000E82A4 File Offset: 0x000E64A4
		// (set) Token: 0x06002B53 RID: 11091 RVA: 0x000E82D8 File Offset: 0x000E64D8
		public unsafe List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.NativeFieldInfoPtr_entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<XmlSchemaObjectTable.XmlSchemaObjectEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.NativeFieldInfoPtr_entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040021C4 RID: 8644
		private static readonly IntPtr NativeFieldInfoPtr_table;

		// Token: 0x040021C5 RID: 8645
		private static readonly IntPtr NativeFieldInfoPtr_entries;

		// Token: 0x040021C6 RID: 8646
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040021C7 RID: 8647
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_XmlQualifiedName_XmlSchemaObject_0;

		// Token: 0x040021C8 RID: 8648
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Internal_Void_XmlQualifiedName_XmlSchemaObject_0;

		// Token: 0x040021C9 RID: 8649
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Internal_Void_XmlQualifiedName_XmlSchemaObject_0;

		// Token: 0x040021CA RID: 8650
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;

		// Token: 0x040021CB RID: 8651
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Internal_Void_XmlQualifiedName_0;

		// Token: 0x040021CC RID: 8652
		private static readonly IntPtr NativeMethodInfoPtr_FindIndexByValue_Private_Int32_XmlSchemaObject_0;

		// Token: 0x040021CD RID: 8653
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x040021CE RID: 8654
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_XmlQualifiedName_0;

		// Token: 0x040021CF RID: 8655
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_XmlSchemaObject_XmlQualifiedName_0;

		// Token: 0x040021D0 RID: 8656
		private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_get_ICollection_0;

		// Token: 0x040021D1 RID: 8657
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_IDictionaryEnumerator_0;

		// Token: 0x02000237 RID: 567
		public enum EnumeratorType
		{
			// Token: 0x040021D3 RID: 8659
			Keys,
			// Token: 0x040021D4 RID: 8660
			Values,
			// Token: 0x040021D5 RID: 8661
			DictionaryEntry
		}

		// Token: 0x02000238 RID: 568
		public sealed class XmlSchemaObjectEntry : ValueType
		{
			// Token: 0x06002B54 RID: 11092 RVA: 0x000E8300 File Offset: 0x000E6500
			[CallerCount(141)]
			[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XmlSchemaObjectEntry(XmlQualifiedName name, XmlSchemaObject value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaObjectTable.XmlSchemaObjectEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.XmlSchemaObjectEntry.NativeMethodInfoPtr__ctor_Public_Void_XmlQualifiedName_XmlSchemaObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002B55 RID: 11093 RVA: 0x000E8380 File Offset: 0x000E6580
			// Note: this type is marked as 'beforefieldinit'.
			static XmlSchemaObjectEntry()
			{
				Il2CppClassPointerStore<XmlSchemaObjectTable.XmlSchemaObjectEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, "XmlSchemaObjectEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaObjectTable.XmlSchemaObjectEntry>.NativeClassPtr);
				XmlSchemaObjectTable.XmlSchemaObjectEntry.NativeFieldInfoPtr_qname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.XmlSchemaObjectEntry>.NativeClassPtr, "qname");
				XmlSchemaObjectTable.XmlSchemaObjectEntry.NativeFieldInfoPtr_xso = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.XmlSchemaObjectEntry>.NativeClassPtr, "xso");
				XmlSchemaObjectTable.XmlSchemaObjectEntry.NativeMethodInfoPtr__ctor_Public_Void_XmlQualifiedName_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.XmlSchemaObjectEntry>.NativeClassPtr, 100669006);
			}

			// Token: 0x06002B56 RID: 11094 RVA: 0x0000A113 File Offset: 0x00008313
			public XmlSchemaObjectEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002B57 RID: 11095 RVA: 0x000E83E7 File Offset: 0x000E65E7
			public XmlSchemaObjectEntry()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaObjectTable.XmlSchemaObjectEntry>.NativeClassPtr))
			{
			}

			// Token: 0x17000EAD RID: 3757
			// (get) Token: 0x06002B58 RID: 11096 RVA: 0x000E83FC File Offset: 0x000E65FC
			// (set) Token: 0x06002B59 RID: 11097 RVA: 0x000E8430 File Offset: 0x000E6630
			public unsafe XmlQualifiedName qname
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XmlSchemaObjectEntry.NativeFieldInfoPtr_qname);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XmlSchemaObjectEntry.NativeFieldInfoPtr_qname), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000EAE RID: 3758
			// (get) Token: 0x06002B5A RID: 11098 RVA: 0x000E8458 File Offset: 0x000E6658
			// (set) Token: 0x06002B5B RID: 11099 RVA: 0x000E848C File Offset: 0x000E668C
			public unsafe XmlSchemaObject xso
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XmlSchemaObjectEntry.NativeFieldInfoPtr_xso);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XmlSchemaObjectEntry.NativeFieldInfoPtr_xso), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040021D6 RID: 8662
			private static readonly IntPtr NativeFieldInfoPtr_qname;

			// Token: 0x040021D7 RID: 8663
			private static readonly IntPtr NativeFieldInfoPtr_xso;

			// Token: 0x040021D8 RID: 8664
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlQualifiedName_XmlSchemaObject_0;
		}

		// Token: 0x02000239 RID: 569
		public class ValuesCollection : Object
		{
			// Token: 0x06002B5C RID: 11100 RVA: 0x000E84B4 File Offset: 0x000E66B4
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 424026, RefRangeEnd = 424048, XrefRangeStart = 424026, XrefRangeEnd = 424048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValuesCollection(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(entries);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr__ctor_Internal_Void_List_1_XmlSchemaObjectEntry_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000EB1 RID: 3761
			// (get) Token: 0x06002B5D RID: 11101 RVA: 0x000E852C File Offset: 0x000E672C
			public unsafe virtual int Count
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000EB2 RID: 3762
			// (get) Token: 0x06002B5E RID: 11102 RVA: 0x000E857C File Offset: 0x000E677C
			public unsafe virtual Object SyncRoot
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545513, XrefRangeEnd = 545517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x17000EB3 RID: 3763
			// (get) Token: 0x06002B5F RID: 11103 RVA: 0x000E85D4 File Offset: 0x000E67D4
			public unsafe virtual bool IsSynchronized
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545517, XrefRangeEnd = 545521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002B60 RID: 11104 RVA: 0x000E8624 File Offset: 0x000E6824
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545521, XrefRangeEnd = 545525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void CopyTo(Array array, int arrayIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002B61 RID: 11105 RVA: 0x000E8690 File Offset: 0x000E6890
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545525, XrefRangeEnd = 545530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06002B62 RID: 11106 RVA: 0x000E86E8 File Offset: 0x000E68E8
			// Note: this type is marked as 'beforefieldinit'.
			static ValuesCollection()
			{
				Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, "ValuesCollection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr);
				XmlSchemaObjectTable.ValuesCollection.NativeFieldInfoPtr_entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr, "entries");
				XmlSchemaObjectTable.ValuesCollection.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr, "size");
				XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr__ctor_Internal_Void_List_1_XmlSchemaObjectEntry_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr, 100669007);
				XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr, 100669008);
				XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr, 100669009);
				XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr, 100669010);
				XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr, 100669011);
				XmlSchemaObjectTable.ValuesCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.ValuesCollection>.NativeClassPtr, 100669012);
			}

			// Token: 0x06002B63 RID: 11107 RVA: 0x000021EC File Offset: 0x000003EC
			public ValuesCollection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000EAF RID: 3759
			// (get) Token: 0x06002B64 RID: 11108 RVA: 0x000E87B4 File Offset: 0x000E69B4
			// (set) Token: 0x06002B65 RID: 11109 RVA: 0x000E87E8 File Offset: 0x000E69E8
			public unsafe List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.ValuesCollection.NativeFieldInfoPtr_entries);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<XmlSchemaObjectTable.XmlSchemaObjectEntry>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.ValuesCollection.NativeFieldInfoPtr_entries), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000EB0 RID: 3760
			// (get) Token: 0x06002B66 RID: 11110 RVA: 0x000E8810 File Offset: 0x000E6A10
			// (set) Token: 0x06002B67 RID: 11111 RVA: 0x000E8838 File Offset: 0x000E6A38
			public unsafe int size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.ValuesCollection.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.ValuesCollection.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x040021D9 RID: 8665
			private static readonly IntPtr NativeFieldInfoPtr_entries;

			// Token: 0x040021DA RID: 8666
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x040021DB RID: 8667
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_List_1_XmlSchemaObjectEntry_Int32_0;

			// Token: 0x040021DC RID: 8668
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x040021DD RID: 8669
			private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0;

			// Token: 0x040021DE RID: 8670
			private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x040021DF RID: 8671
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0;

			// Token: 0x040021E0 RID: 8672
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200023A RID: 570
		public class XSOEnumerator : Object
		{
			// Token: 0x06002B68 RID: 11112 RVA: 0x000E885C File Offset: 0x000E6A5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545530, XrefRangeEnd = 545532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XSOEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(entries);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enumType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.XSOEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_List_1_XmlSchemaObjectEntry_Int32_EnumeratorType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000EBA RID: 3770
			// (get) Token: 0x06002B69 RID: 11113 RVA: 0x000E88E4 File Offset: 0x000E6AE4
			public unsafe virtual Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545532, XrefRangeEnd = 545533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.XSOEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002B6A RID: 11114 RVA: 0x000E893C File Offset: 0x000E6B3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545533, XrefRangeEnd = 545540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.XSOEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002B6B RID: 11115 RVA: 0x000E898C File Offset: 0x000E6B8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545540, XrefRangeEnd = 545542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.XSOEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002B6C RID: 11116 RVA: 0x000E89D0 File Offset: 0x000E6BD0
			// Note: this type is marked as 'beforefieldinit'.
			static XSOEnumerator()
			{
				Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, "XSOEnumerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr);
				XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, "entries");
				XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_enumType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, "enumType");
				XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_currentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, "currentIndex");
				XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, "size");
				XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_currentKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, "currentKey");
				XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_currentValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, "currentValue");
				XmlSchemaObjectTable.XSOEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_List_1_XmlSchemaObjectEntry_Int32_EnumeratorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, 100669013);
				XmlSchemaObjectTable.XSOEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, 100669014);
				XmlSchemaObjectTable.XSOEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, 100669015);
				XmlSchemaObjectTable.XSOEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.XSOEnumerator>.NativeClassPtr, 100669016);
			}

			// Token: 0x06002B6D RID: 11117 RVA: 0x000021EC File Offset: 0x000003EC
			public XSOEnumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000EB4 RID: 3764
			// (get) Token: 0x06002B6E RID: 11118 RVA: 0x000E8AC4 File Offset: 0x000E6CC4
			// (set) Token: 0x06002B6F RID: 11119 RVA: 0x000E8AF8 File Offset: 0x000E6CF8
			public unsafe List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_entries);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<XmlSchemaObjectTable.XmlSchemaObjectEntry>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_entries), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000EB5 RID: 3765
			// (get) Token: 0x06002B70 RID: 11120 RVA: 0x000E8B20 File Offset: 0x000E6D20
			// (set) Token: 0x06002B71 RID: 11121 RVA: 0x000E8B48 File Offset: 0x000E6D48
			public unsafe XmlSchemaObjectTable.EnumeratorType enumType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_enumType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_enumType)) = value;
				}
			}

			// Token: 0x17000EB6 RID: 3766
			// (get) Token: 0x06002B72 RID: 11122 RVA: 0x000E8B6C File Offset: 0x000E6D6C
			// (set) Token: 0x06002B73 RID: 11123 RVA: 0x000E8B94 File Offset: 0x000E6D94
			public unsafe int currentIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_currentIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_currentIndex)) = value;
				}
			}

			// Token: 0x17000EB7 RID: 3767
			// (get) Token: 0x06002B74 RID: 11124 RVA: 0x000E8BB8 File Offset: 0x000E6DB8
			// (set) Token: 0x06002B75 RID: 11125 RVA: 0x000E8BE0 File Offset: 0x000E6DE0
			public unsafe int size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x17000EB8 RID: 3768
			// (get) Token: 0x06002B76 RID: 11126 RVA: 0x000E8C04 File Offset: 0x000E6E04
			// (set) Token: 0x06002B77 RID: 11127 RVA: 0x000E8C38 File Offset: 0x000E6E38
			public unsafe XmlQualifiedName currentKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_currentKey);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_currentKey), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000EB9 RID: 3769
			// (get) Token: 0x06002B78 RID: 11128 RVA: 0x000E8C60 File Offset: 0x000E6E60
			// (set) Token: 0x06002B79 RID: 11129 RVA: 0x000E8C94 File Offset: 0x000E6E94
			public unsafe XmlSchemaObject currentValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_currentValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaObjectTable.XSOEnumerator.NativeFieldInfoPtr_currentValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040021E1 RID: 8673
			private static readonly IntPtr NativeFieldInfoPtr_entries;

			// Token: 0x040021E2 RID: 8674
			private static readonly IntPtr NativeFieldInfoPtr_enumType;

			// Token: 0x040021E3 RID: 8675
			private static readonly IntPtr NativeFieldInfoPtr_currentIndex;

			// Token: 0x040021E4 RID: 8676
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x040021E5 RID: 8677
			private static readonly IntPtr NativeFieldInfoPtr_currentKey;

			// Token: 0x040021E6 RID: 8678
			private static readonly IntPtr NativeFieldInfoPtr_currentValue;

			// Token: 0x040021E7 RID: 8679
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_List_1_XmlSchemaObjectEntry_Int32_EnumeratorType_0;

			// Token: 0x040021E8 RID: 8680
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0;

			// Token: 0x040021E9 RID: 8681
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x040021EA RID: 8682
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;
		}

		// Token: 0x0200023B RID: 571
		public class XSODictionaryEnumerator : XmlSchemaObjectTable.XSOEnumerator
		{
			// Token: 0x06002B7A RID: 11130 RVA: 0x000E8CBC File Offset: 0x000E6EBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XSODictionaryEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaObjectTable.XSODictionaryEnumerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(entries);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enumType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.XSODictionaryEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_List_1_XmlSchemaObjectEntry_Int32_EnumeratorType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000EBB RID: 3771
			// (get) Token: 0x06002B7B RID: 11131 RVA: 0x000E8D44 File Offset: 0x000E6F44
			public unsafe virtual DictionaryEntry Entry
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545542, XrefRangeEnd = 545543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.XSODictionaryEnumerator.NativeMethodInfoPtr_get_Entry_Public_Virtual_Final_New_get_DictionaryEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new DictionaryEntry(intPtr);
				}
			}

			// Token: 0x17000EBC RID: 3772
			// (get) Token: 0x06002B7C RID: 11132 RVA: 0x000E8D90 File Offset: 0x000E6F90
			public unsafe virtual Object Key
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.XSODictionaryEnumerator.NativeMethodInfoPtr_get_Key_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x17000EBD RID: 3773
			// (get) Token: 0x06002B7D RID: 11133 RVA: 0x000E8DE8 File Offset: 0x000E6FE8
			public unsafe virtual Object Value
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaObjectTable.XSODictionaryEnumerator.NativeMethodInfoPtr_get_Value_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002B7E RID: 11134 RVA: 0x000E8E40 File Offset: 0x000E7040
			// Note: this type is marked as 'beforefieldinit'.
			static XSODictionaryEnumerator()
			{
				Il2CppClassPointerStore<XmlSchemaObjectTable.XSODictionaryEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSchemaObjectTable>.NativeClassPtr, "XSODictionaryEnumerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaObjectTable.XSODictionaryEnumerator>.NativeClassPtr);
				XmlSchemaObjectTable.XSODictionaryEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_List_1_XmlSchemaObjectEntry_Int32_EnumeratorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.XSODictionaryEnumerator>.NativeClassPtr, 100669017);
				XmlSchemaObjectTable.XSODictionaryEnumerator.NativeMethodInfoPtr_get_Entry_Public_Virtual_Final_New_get_DictionaryEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.XSODictionaryEnumerator>.NativeClassPtr, 100669018);
				XmlSchemaObjectTable.XSODictionaryEnumerator.NativeMethodInfoPtr_get_Key_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.XSODictionaryEnumerator>.NativeClassPtr, 100669019);
				XmlSchemaObjectTable.XSODictionaryEnumerator.NativeMethodInfoPtr_get_Value_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaObjectTable.XSODictionaryEnumerator>.NativeClassPtr, 100669020);
			}

			// Token: 0x06002B7F RID: 11135 RVA: 0x000E8EBB File Offset: 0x000E70BB
			public XSODictionaryEnumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040021EB RID: 8683
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_List_1_XmlSchemaObjectEntry_Int32_EnumeratorType_0;

			// Token: 0x040021EC RID: 8684
			private static readonly IntPtr NativeMethodInfoPtr_get_Entry_Public_Virtual_Final_New_get_DictionaryEntry_0;

			// Token: 0x040021ED RID: 8685
			private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_Virtual_Final_New_get_Object_0;

			// Token: 0x040021EE RID: 8686
			private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_Final_New_get_Object_0;
		}
	}
}
