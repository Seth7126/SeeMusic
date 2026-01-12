using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x0200001A RID: 26
	public sealed class NamespaceResolver : ValueType
	{
		// Token: 0x0600014F RID: 335 RVA: 0x00008D34 File Offset: 0x00006F34
		[CallerCount(0)]
		public unsafe void PushScope()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceResolver.NativeMethodInfoPtr_PushScope_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00008D7C File Offset: 0x00006F7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1154911, RefRangeEnd = 1154915, XrefRangeStart = 1154908, XrefRangeEnd = 1154911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopScope()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceResolver.NativeMethodInfoPtr_PopScope_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00008DC4 File Offset: 0x00006FC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154926, RefRangeEnd = 1154927, XrefRangeStart = 1154915, XrefRangeEnd = 1154926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(string prefix, XNamespace ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceResolver.NativeMethodInfoPtr_Add_Public_Void_String_XNamespace_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00008E3C File Offset: 0x0000703C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154939, RefRangeEnd = 1154940, XrefRangeStart = 1154927, XrefRangeEnd = 1154939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddFirst(string prefix, XNamespace ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceResolver.NativeMethodInfoPtr_AddFirst_Public_Void_String_XNamespace_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00008EB4 File Offset: 0x000070B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154943, RefRangeEnd = 1154944, XrefRangeStart = 1154940, XrefRangeEnd = 1154943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetPrefixOfNamespace(XNamespace ns, bool allowDefaultNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowDefaultNamespace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceResolver.NativeMethodInfoPtr_GetPrefixOfNamespace_Public_String_XNamespace_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00008F30 File Offset: 0x00007130
		// Note: this type is marked as 'beforefieldinit'.
		static NamespaceResolver()
		{
			Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "NamespaceResolver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr);
			NamespaceResolver.NativeFieldInfoPtr__scope = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, "_scope");
			NamespaceResolver.NativeFieldInfoPtr__declaration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, "_declaration");
			NamespaceResolver.NativeFieldInfoPtr__rover = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, "_rover");
			NamespaceResolver.NativeMethodInfoPtr_PushScope_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, 100663463);
			NamespaceResolver.NativeMethodInfoPtr_PopScope_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, 100663464);
			NamespaceResolver.NativeMethodInfoPtr_Add_Public_Void_String_XNamespace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, 100663465);
			NamespaceResolver.NativeMethodInfoPtr_AddFirst_Public_Void_String_XNamespace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, 100663466);
			NamespaceResolver.NativeMethodInfoPtr_GetPrefixOfNamespace_Public_String_XNamespace_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, 100663467);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000080D2 File Offset: 0x000062D2
		public NamespaceResolver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00009000 File Offset: 0x00007200
		public NamespaceResolver()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr))
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00009014 File Offset: 0x00007214
		// (set) Token: 0x06000158 RID: 344 RVA: 0x0000903C File Offset: 0x0000723C
		public unsafe int _scope
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NativeFieldInfoPtr__scope);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NativeFieldInfoPtr__scope)) = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00009060 File Offset: 0x00007260
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00009094 File Offset: 0x00007294
		public unsafe NamespaceResolver.NamespaceDeclaration _declaration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NativeFieldInfoPtr__declaration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamespaceResolver.NamespaceDeclaration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NativeFieldInfoPtr__declaration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000090BC File Offset: 0x000072BC
		// (set) Token: 0x0600015C RID: 348 RVA: 0x000090F0 File Offset: 0x000072F0
		public unsafe NamespaceResolver.NamespaceDeclaration _rover
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NativeFieldInfoPtr__rover);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamespaceResolver.NamespaceDeclaration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NativeFieldInfoPtr__rover), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr__scope;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr__declaration;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr__rover;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_PushScope_Public_Void_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_PopScope_Public_Void_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_String_XNamespace_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_AddFirst_Public_Void_String_XNamespace_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefixOfNamespace_Public_String_XNamespace_Boolean_0;

		// Token: 0x0200001B RID: 27
		public class NamespaceDeclaration : Object
		{
			// Token: 0x0600015D RID: 349 RVA: 0x00009118 File Offset: 0x00007318
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NamespaceDeclaration()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamespaceResolver.NamespaceDeclaration>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceResolver.NamespaceDeclaration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600015E RID: 350 RVA: 0x00009164 File Offset: 0x00007364
			// Note: this type is marked as 'beforefieldinit'.
			static NamespaceDeclaration()
			{
				Il2CppClassPointerStore<NamespaceResolver.NamespaceDeclaration>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NamespaceResolver>.NativeClassPtr, "NamespaceDeclaration");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamespaceResolver.NamespaceDeclaration>.NativeClassPtr);
				NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceResolver.NamespaceDeclaration>.NativeClassPtr, "prefix");
				NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_ns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceResolver.NamespaceDeclaration>.NativeClassPtr, "ns");
				NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_scope = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceResolver.NamespaceDeclaration>.NativeClassPtr, "scope");
				NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceResolver.NamespaceDeclaration>.NativeClassPtr, "prev");
				NamespaceResolver.NamespaceDeclaration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceResolver.NamespaceDeclaration>.NativeClassPtr, 100663468);
			}

			// Token: 0x0600015F RID: 351 RVA: 0x00002198 File Offset: 0x00000398
			public NamespaceDeclaration(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x06000160 RID: 352 RVA: 0x000091F4 File Offset: 0x000073F4
			// (set) Token: 0x06000161 RID: 353 RVA: 0x0000921D File Offset: 0x0000741D
			public unsafe string prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x06000162 RID: 354 RVA: 0x00009244 File Offset: 0x00007444
			// (set) Token: 0x06000163 RID: 355 RVA: 0x00009278 File Offset: 0x00007478
			public unsafe XNamespace ns
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_ns);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_ns), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x06000164 RID: 356 RVA: 0x000092A0 File Offset: 0x000074A0
			// (set) Token: 0x06000165 RID: 357 RVA: 0x000092C8 File Offset: 0x000074C8
			public unsafe int scope
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_scope);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_scope)) = value;
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x06000166 RID: 358 RVA: 0x000092EC File Offset: 0x000074EC
			// (set) Token: 0x06000167 RID: 359 RVA: 0x00009320 File Offset: 0x00007520
			public unsafe NamespaceResolver.NamespaceDeclaration prev
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_prev);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamespaceResolver.NamespaceDeclaration>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceResolver.NamespaceDeclaration.NativeFieldInfoPtr_prev), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000E9 RID: 233
			private static readonly IntPtr NativeFieldInfoPtr_prefix;

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeFieldInfoPtr_ns;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeFieldInfoPtr_scope;

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeFieldInfoPtr_prev;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
