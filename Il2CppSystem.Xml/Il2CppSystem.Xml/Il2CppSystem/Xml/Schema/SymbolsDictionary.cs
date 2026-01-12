using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000161 RID: 353
	public class SymbolsDictionary : Object
	{
		// Token: 0x06001BD1 RID: 7121 RVA: 0x00099C7C File Offset: 0x00097E7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523642, XrefRangeEnd = 523654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SymbolsDictionary()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06001BD2 RID: 7122 RVA: 0x00099CC8 File Offset: 0x00097EC8
		public unsafe int Count
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 523654, RefRangeEnd = 523655, XrefRangeStart = 523654, XrefRangeEnd = 523654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06001BD3 RID: 7123 RVA: 0x00099D18 File Offset: 0x00097F18
		// (set) Token: 0x06001BD4 RID: 7124 RVA: 0x00099D68 File Offset: 0x00097F68
		public unsafe bool IsUpaEnforced
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_get_IsUpaEnforced_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_set_IsUpaEnforced_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x00099DBC File Offset: 0x00097FBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 523658, RefRangeEnd = 523660, XrefRangeStart = 523655, XrefRangeEnd = 523658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddName(XmlQualifiedName name, Object particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_AddName_Public_Int32_XmlQualifiedName_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x00099E3C File Offset: 0x0009803C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 523688, RefRangeEnd = 523689, XrefRangeStart = 523660, XrefRangeEnd = 523688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNamespaceList(NamespaceList list, Object particle, bool allowLocal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowLocal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_AddNamespaceList_Public_Void_NamespaceList_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x00099EC0 File Offset: 0x000980C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 523697, RefRangeEnd = 523700, XrefRangeStart = 523689, XrefRangeEnd = 523697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddWildcard(string wildcard, Object particle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(wildcard);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_AddWildcard_Private_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x00099F34 File Offset: 0x00098134
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 523754, RefRangeEnd = 523755, XrefRangeStart = 523700, XrefRangeEnd = 523754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ICollection GetNamespaceListSymbols(NamespaceList list)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_GetNamespaceListSymbols_Public_ICollection_NamespaceList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000909 RID: 2313
		public unsafe int this[XmlQualifiedName name]
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 523758, RefRangeEnd = 523761, XrefRangeStart = 523755, XrefRangeEnd = 523758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_get_Item_Public_get_Int32_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x0009A00C File Offset: 0x0009820C
		[CallerCount(0)]
		public unsafe bool Exists(XmlQualifiedName name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_Exists_Public_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x0009A074 File Offset: 0x00098274
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 523761, RefRangeEnd = 523763, XrefRangeStart = 523761, XrefRangeEnd = 523761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetParticle(int symbol)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref symbol;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_GetParticle_Public_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x0009A0DC File Offset: 0x000982DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 523809, RefRangeEnd = 523812, XrefRangeStart = 523763, XrefRangeEnd = 523809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string NameOf(int symbol)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref symbol;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolsDictionary.NativeMethodInfoPtr_NameOf_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x0009A13C File Offset: 0x0009833C
		// Note: this type is marked as 'beforefieldinit'.
		static SymbolsDictionary()
		{
			Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "SymbolsDictionary");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr);
			SymbolsDictionary.NativeFieldInfoPtr_last = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, "last");
			SymbolsDictionary.NativeFieldInfoPtr_names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, "names");
			SymbolsDictionary.NativeFieldInfoPtr_wildcards = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, "wildcards");
			SymbolsDictionary.NativeFieldInfoPtr_particles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, "particles");
			SymbolsDictionary.NativeFieldInfoPtr_particleLast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, "particleLast");
			SymbolsDictionary.NativeFieldInfoPtr_isUpaEnforced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, "isUpaEnforced");
			SymbolsDictionary.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667163);
			SymbolsDictionary.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667164);
			SymbolsDictionary.NativeMethodInfoPtr_get_IsUpaEnforced_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667165);
			SymbolsDictionary.NativeMethodInfoPtr_set_IsUpaEnforced_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667166);
			SymbolsDictionary.NativeMethodInfoPtr_AddName_Public_Int32_XmlQualifiedName_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667167);
			SymbolsDictionary.NativeMethodInfoPtr_AddNamespaceList_Public_Void_NamespaceList_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667168);
			SymbolsDictionary.NativeMethodInfoPtr_AddWildcard_Private_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667169);
			SymbolsDictionary.NativeMethodInfoPtr_GetNamespaceListSymbols_Public_ICollection_NamespaceList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667170);
			SymbolsDictionary.NativeMethodInfoPtr_get_Item_Public_get_Int32_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667171);
			SymbolsDictionary.NativeMethodInfoPtr_Exists_Public_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667172);
			SymbolsDictionary.NativeMethodInfoPtr_GetParticle_Public_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667173);
			SymbolsDictionary.NativeMethodInfoPtr_NameOf_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolsDictionary>.NativeClassPtr, 100667174);
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x000021EC File Offset: 0x000003EC
		public SymbolsDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001BDF RID: 7135 RVA: 0x0009A2D4 File Offset: 0x000984D4
		// (set) Token: 0x06001BE0 RID: 7136 RVA: 0x0009A2FC File Offset: 0x000984FC
		public unsafe int last
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_last);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_last)) = value;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x0009A320 File Offset: 0x00098520
		// (set) Token: 0x06001BE2 RID: 7138 RVA: 0x0009A354 File Offset: 0x00098554
		public unsafe Hashtable names
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_names);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_names), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001BE3 RID: 7139 RVA: 0x0009A37C File Offset: 0x0009857C
		// (set) Token: 0x06001BE4 RID: 7140 RVA: 0x0009A3B0 File Offset: 0x000985B0
		public unsafe Hashtable wildcards
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_wildcards);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_wildcards), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x0009A3D8 File Offset: 0x000985D8
		// (set) Token: 0x06001BE6 RID: 7142 RVA: 0x0009A40C File Offset: 0x0009860C
		public unsafe ArrayList particles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_particles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_particles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x0009A434 File Offset: 0x00098634
		// (set) Token: 0x06001BE8 RID: 7144 RVA: 0x0009A468 File Offset: 0x00098668
		public unsafe Object particleLast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_particleLast);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_particleLast), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x0009A490 File Offset: 0x00098690
		// (set) Token: 0x06001BEA RID: 7146 RVA: 0x0009A4B8 File Offset: 0x000986B8
		public unsafe bool isUpaEnforced
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_isUpaEnforced);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolsDictionary.NativeFieldInfoPtr_isUpaEnforced)) = value;
			}
		}

		// Token: 0x04001668 RID: 5736
		private static readonly IntPtr NativeFieldInfoPtr_last;

		// Token: 0x04001669 RID: 5737
		private static readonly IntPtr NativeFieldInfoPtr_names;

		// Token: 0x0400166A RID: 5738
		private static readonly IntPtr NativeFieldInfoPtr_wildcards;

		// Token: 0x0400166B RID: 5739
		private static readonly IntPtr NativeFieldInfoPtr_particles;

		// Token: 0x0400166C RID: 5740
		private static readonly IntPtr NativeFieldInfoPtr_particleLast;

		// Token: 0x0400166D RID: 5741
		private static readonly IntPtr NativeFieldInfoPtr_isUpaEnforced;

		// Token: 0x0400166E RID: 5742
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400166F RID: 5743
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04001670 RID: 5744
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUpaEnforced_Public_get_Boolean_0;

		// Token: 0x04001671 RID: 5745
		private static readonly IntPtr NativeMethodInfoPtr_set_IsUpaEnforced_Public_set_Void_Boolean_0;

		// Token: 0x04001672 RID: 5746
		private static readonly IntPtr NativeMethodInfoPtr_AddName_Public_Int32_XmlQualifiedName_Object_0;

		// Token: 0x04001673 RID: 5747
		private static readonly IntPtr NativeMethodInfoPtr_AddNamespaceList_Public_Void_NamespaceList_Object_Boolean_0;

		// Token: 0x04001674 RID: 5748
		private static readonly IntPtr NativeMethodInfoPtr_AddWildcard_Private_Void_String_Object_0;

		// Token: 0x04001675 RID: 5749
		private static readonly IntPtr NativeMethodInfoPtr_GetNamespaceListSymbols_Public_ICollection_NamespaceList_0;

		// Token: 0x04001676 RID: 5750
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Int32_XmlQualifiedName_0;

		// Token: 0x04001677 RID: 5751
		private static readonly IntPtr NativeMethodInfoPtr_Exists_Public_Boolean_XmlQualifiedName_0;

		// Token: 0x04001678 RID: 5752
		private static readonly IntPtr NativeMethodInfoPtr_GetParticle_Public_Object_Int32_0;

		// Token: 0x04001679 RID: 5753
		private static readonly IntPtr NativeMethodInfoPtr_NameOf_Public_String_Int32_0;
	}
}
