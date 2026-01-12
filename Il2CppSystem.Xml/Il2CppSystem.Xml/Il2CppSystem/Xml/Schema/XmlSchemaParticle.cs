using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200023C RID: 572
	public class XmlSchemaParticle : XmlSchemaAnnotated
	{
		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06002B80 RID: 11136 RVA: 0x000E8EC4 File Offset: 0x000E70C4
		// (set) Token: 0x06002B81 RID: 11137 RVA: 0x000E8F10 File Offset: 0x000E7110
		public unsafe string MinOccursString
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 545984, RefRangeEnd = 545993, XrefRangeStart = 545983, XrefRangeEnd = 545984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr_get_MinOccursString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 546002, RefRangeEnd = 546005, XrefRangeStart = 545993, XrefRangeEnd = 546002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr_set_MinOccursString_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x000E8F6C File Offset: 0x000E716C
		// (set) Token: 0x06002B83 RID: 11139 RVA: 0x000E8FB8 File Offset: 0x000E71B8
		public unsafe string MaxOccursString
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 546008, RefRangeEnd = 546015, XrefRangeStart = 546005, XrefRangeEnd = 546008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr_get_MaxOccursString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 546033, RefRangeEnd = 546034, XrefRangeStart = 546015, XrefRangeEnd = 546033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr_set_MaxOccursString_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06002B84 RID: 11140 RVA: 0x000E9014 File Offset: 0x000E7214
		// (set) Token: 0x06002B85 RID: 11141 RVA: 0x000E9064 File Offset: 0x000E7264
		public unsafe Decimal MinOccurs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr_get_MinOccurs_Public_get_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(35)]
			[CachedScanResults(RefRangeStart = 546043, RefRangeEnd = 546078, XrefRangeStart = 546034, XrefRangeEnd = 546043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr_set_MinOccurs_Public_set_Void_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06002B86 RID: 11142 RVA: 0x000E90B8 File Offset: 0x000E72B8
		// (set) Token: 0x06002B87 RID: 11143 RVA: 0x000E9108 File Offset: 0x000E7308
		public unsafe Decimal MaxOccurs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr_get_MaxOccurs_Public_get_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(24)]
			[CachedScanResults(RefRangeStart = 546091, RefRangeEnd = 546115, XrefRangeStart = 546078, XrefRangeEnd = 546091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr_set_MaxOccurs_Public_set_Void_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06002B88 RID: 11144 RVA: 0x000E915C File Offset: 0x000E735C
		public unsafe virtual bool IsEmpty
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 546120, RefRangeEnd = 546122, XrefRangeStart = 546115, XrefRangeEnd = 546120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaParticle.NativeMethodInfoPtr_get_IsEmpty_Internal_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06002B89 RID: 11145 RVA: 0x000E91B8 File Offset: 0x000E73B8
		public unsafe virtual string NameString
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 546122, XrefRangeEnd = 546124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaParticle.NativeMethodInfoPtr_get_NameString_Internal_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x000E9210 File Offset: 0x000E7410
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 546131, RefRangeEnd = 546134, XrefRangeStart = 546124, XrefRangeEnd = 546131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlQualifiedName GetQualifiedName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr_GetQualifiedName_Internal_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x000E9268 File Offset: 0x000E7468
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 546140, RefRangeEnd = 546147, XrefRangeStart = 546134, XrefRangeEnd = 546140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaParticle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x000E92B4 File Offset: 0x000E74B4
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaParticle()
		{
			Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaParticle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr);
			XmlSchemaParticle.NativeFieldInfoPtr_minOccurs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, "minOccurs");
			XmlSchemaParticle.NativeFieldInfoPtr_maxOccurs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, "maxOccurs");
			XmlSchemaParticle.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, "flags");
			XmlSchemaParticle.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, "Empty");
			XmlSchemaParticle.NativeMethodInfoPtr_get_MinOccursString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669021);
			XmlSchemaParticle.NativeMethodInfoPtr_set_MinOccursString_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669022);
			XmlSchemaParticle.NativeMethodInfoPtr_get_MaxOccursString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669023);
			XmlSchemaParticle.NativeMethodInfoPtr_set_MaxOccursString_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669024);
			XmlSchemaParticle.NativeMethodInfoPtr_get_MinOccurs_Public_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669025);
			XmlSchemaParticle.NativeMethodInfoPtr_set_MinOccurs_Public_set_Void_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669026);
			XmlSchemaParticle.NativeMethodInfoPtr_get_MaxOccurs_Public_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669027);
			XmlSchemaParticle.NativeMethodInfoPtr_set_MaxOccurs_Public_set_Void_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669028);
			XmlSchemaParticle.NativeMethodInfoPtr_get_IsEmpty_Internal_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669029);
			XmlSchemaParticle.NativeMethodInfoPtr_get_NameString_Internal_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669030);
			XmlSchemaParticle.NativeMethodInfoPtr_GetQualifiedName_Internal_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669031);
			XmlSchemaParticle.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, 100669032);
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x000D7E10 File Offset: 0x000D6010
		public XmlSchemaParticle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06002B8E RID: 11150 RVA: 0x000E9424 File Offset: 0x000E7624
		// (set) Token: 0x06002B8F RID: 11151 RVA: 0x000E944C File Offset: 0x000E764C
		public unsafe Decimal minOccurs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaParticle.NativeFieldInfoPtr_minOccurs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaParticle.NativeFieldInfoPtr_minOccurs)) = value;
			}
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06002B90 RID: 11152 RVA: 0x000E9470 File Offset: 0x000E7670
		// (set) Token: 0x06002B91 RID: 11153 RVA: 0x000E9498 File Offset: 0x000E7698
		public unsafe Decimal maxOccurs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaParticle.NativeFieldInfoPtr_maxOccurs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaParticle.NativeFieldInfoPtr_maxOccurs)) = value;
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06002B92 RID: 11154 RVA: 0x000E94BC File Offset: 0x000E76BC
		// (set) Token: 0x06002B93 RID: 11155 RVA: 0x000E94E4 File Offset: 0x000E76E4
		public unsafe XmlSchemaParticle.Occurs flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaParticle.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaParticle.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06002B94 RID: 11156 RVA: 0x000E9508 File Offset: 0x000E7708
		// (set) Token: 0x06002B95 RID: 11157 RVA: 0x000E9533 File Offset: 0x000E7733
		public unsafe static XmlSchemaParticle Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaParticle.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaParticle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaParticle.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040021EF RID: 8687
		private static readonly IntPtr NativeFieldInfoPtr_minOccurs;

		// Token: 0x040021F0 RID: 8688
		private static readonly IntPtr NativeFieldInfoPtr_maxOccurs;

		// Token: 0x040021F1 RID: 8689
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x040021F2 RID: 8690
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x040021F3 RID: 8691
		private static readonly IntPtr NativeMethodInfoPtr_get_MinOccursString_Public_get_String_0;

		// Token: 0x040021F4 RID: 8692
		private static readonly IntPtr NativeMethodInfoPtr_set_MinOccursString_Public_set_Void_String_0;

		// Token: 0x040021F5 RID: 8693
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxOccursString_Public_get_String_0;

		// Token: 0x040021F6 RID: 8694
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxOccursString_Public_set_Void_String_0;

		// Token: 0x040021F7 RID: 8695
		private static readonly IntPtr NativeMethodInfoPtr_get_MinOccurs_Public_get_Decimal_0;

		// Token: 0x040021F8 RID: 8696
		private static readonly IntPtr NativeMethodInfoPtr_set_MinOccurs_Public_set_Void_Decimal_0;

		// Token: 0x040021F9 RID: 8697
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxOccurs_Public_get_Decimal_0;

		// Token: 0x040021FA RID: 8698
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxOccurs_Public_set_Void_Decimal_0;

		// Token: 0x040021FB RID: 8699
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmpty_Internal_Virtual_New_get_Boolean_0;

		// Token: 0x040021FC RID: 8700
		private static readonly IntPtr NativeMethodInfoPtr_get_NameString_Internal_Virtual_New_get_String_0;

		// Token: 0x040021FD RID: 8701
		private static readonly IntPtr NativeMethodInfoPtr_GetQualifiedName_Internal_XmlQualifiedName_0;

		// Token: 0x040021FE RID: 8702
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200023D RID: 573
		[Flags]
		public enum Occurs
		{
			// Token: 0x04002200 RID: 8704
			None = 0,
			// Token: 0x04002201 RID: 8705
			Min = 1,
			// Token: 0x04002202 RID: 8706
			Max = 2
		}

		// Token: 0x0200023E RID: 574
		public class EmptyParticle : XmlSchemaParticle
		{
			// Token: 0x17000EC8 RID: 3784
			// (get) Token: 0x06002B96 RID: 11158 RVA: 0x000E9548 File Offset: 0x000E7748
			public unsafe override bool IsEmpty
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaParticle.EmptyParticle.NativeMethodInfoPtr_get_IsEmpty_Internal_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002B97 RID: 11159 RVA: 0x000E95A4 File Offset: 0x000E77A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545974, XrefRangeEnd = 545983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EmptyParticle()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaParticle.EmptyParticle>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaParticle.EmptyParticle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002B98 RID: 11160 RVA: 0x000E95F0 File Offset: 0x000E77F0
			// Note: this type is marked as 'beforefieldinit'.
			static EmptyParticle()
			{
				Il2CppClassPointerStore<XmlSchemaParticle.EmptyParticle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSchemaParticle>.NativeClassPtr, "EmptyParticle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaParticle.EmptyParticle>.NativeClassPtr);
				XmlSchemaParticle.EmptyParticle.NativeMethodInfoPtr_get_IsEmpty_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle.EmptyParticle>.NativeClassPtr, 100669034);
				XmlSchemaParticle.EmptyParticle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaParticle.EmptyParticle>.NativeClassPtr, 100669035);
			}

			// Token: 0x06002B99 RID: 11161 RVA: 0x000D7714 File Offset: 0x000D5914
			public EmptyParticle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04002203 RID: 8707
			private static readonly IntPtr NativeMethodInfoPtr_get_IsEmpty_Internal_Virtual_get_Boolean_0;

			// Token: 0x04002204 RID: 8708
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
