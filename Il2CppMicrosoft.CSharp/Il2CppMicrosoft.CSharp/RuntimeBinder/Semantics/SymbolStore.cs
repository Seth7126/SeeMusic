using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000091 RID: 145
	public static class SymbolStore : Object
	{
		// Token: 0x060006EE RID: 1774 RVA: 0x0002AAC4 File Offset: 0x00028CC4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 973048, RefRangeEnd = 973056, XrefRangeStart = 973036, XrefRangeEnd = 973048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Symbol LookupSym(Name name, ParentSymbol parent, symbmask_t kindmask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kindmask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolStore.NativeMethodInfoPtr_LookupSym_Public_Static_Symbol_Name_ParentSymbol_symbmask_t_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr3) : null;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0002AB50 File Offset: 0x00028D50
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 973077, RefRangeEnd = 973086, XrefRangeStart = 973056, XrefRangeEnd = 973077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertChild(ParentSymbol parent, Symbol child)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(child);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolStore.NativeMethodInfoPtr_InsertChild_Public_Static_Void_ParentSymbol_Symbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0002ABB4 File Offset: 0x00028DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973086, XrefRangeEnd = 973103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InsertChildNoGrow(Symbol child)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolStore.NativeMethodInfoPtr_InsertChildNoGrow_Private_Static_Void_Symbol_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0002AC00 File Offset: 0x00028E00
		[CallerCount(0)]
		public unsafe static Symbol FindCorrectKind(Symbol sym, symbmask_t kindmask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kindmask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolStore.NativeMethodInfoPtr_FindCorrectKind_Private_Static_Symbol_Symbol_symbmask_t_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr3) : null;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0002AC74 File Offset: 0x00028E74
		// Note: this type is marked as 'beforefieldinit'.
		static SymbolStore()
		{
			Il2CppClassPointerStore<SymbolStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "SymbolStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolStore>.NativeClassPtr);
			SymbolStore.NativeFieldInfoPtr_s_dictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolStore>.NativeClassPtr, "s_dictionary");
			SymbolStore.NativeMethodInfoPtr_LookupSym_Public_Static_Symbol_Name_ParentSymbol_symbmask_t_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolStore>.NativeClassPtr, 100664257);
			SymbolStore.NativeMethodInfoPtr_InsertChild_Public_Static_Void_ParentSymbol_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolStore>.NativeClassPtr, 100664258);
			SymbolStore.NativeMethodInfoPtr_InsertChildNoGrow_Private_Static_Void_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolStore>.NativeClassPtr, 100664259);
			SymbolStore.NativeMethodInfoPtr_FindCorrectKind_Private_Static_Symbol_Symbol_symbmask_t_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolStore>.NativeClassPtr, 100664260);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x000020F4 File Offset: 0x000002F4
		public SymbolStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0002AD08 File Offset: 0x00028F08
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0002AD33 File Offset: 0x00028F33
		public unsafe static Dictionary<SymbolStore.Key, Symbol> s_dictionary
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SymbolStore.NativeFieldInfoPtr_s_dictionary, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<SymbolStore.Key, Symbol>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymbolStore.NativeFieldInfoPtr_s_dictionary, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeFieldInfoPtr_s_dictionary;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeMethodInfoPtr_LookupSym_Public_Static_Symbol_Name_ParentSymbol_symbmask_t_0;

		// Token: 0x0400082A RID: 2090
		private static readonly IntPtr NativeMethodInfoPtr_InsertChild_Public_Static_Void_ParentSymbol_Symbol_0;

		// Token: 0x0400082B RID: 2091
		private static readonly IntPtr NativeMethodInfoPtr_InsertChildNoGrow_Private_Static_Void_Symbol_0;

		// Token: 0x0400082C RID: 2092
		private static readonly IntPtr NativeMethodInfoPtr_FindCorrectKind_Private_Static_Symbol_Symbol_symbmask_t_0;

		// Token: 0x02000092 RID: 146
		public sealed class Key : ValueType
		{
			// Token: 0x060006F6 RID: 1782 RVA: 0x0002AD48 File Offset: 0x00028F48
			[CallerCount(141)]
			[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Key(Name name, ParentSymbol parent)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolStore.Key.NativeMethodInfoPtr__ctor_Public_Void_Name_ParentSymbol_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006F7 RID: 1783 RVA: 0x0002ADC8 File Offset: 0x00028FC8
			[CallerCount(0)]
			public unsafe bool Equals(SymbolStore.Key other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolStore.Key.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Key_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060006F8 RID: 1784 RVA: 0x0002AE3C File Offset: 0x0002903C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973033, XrefRangeEnd = 973036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolStore.Key.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060006F9 RID: 1785 RVA: 0x0002AEA8 File Offset: 0x000290A8
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolStore.Key.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060006FA RID: 1786 RVA: 0x0002AF00 File Offset: 0x00029100
			// Note: this type is marked as 'beforefieldinit'.
			static Key()
			{
				Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SymbolStore>.NativeClassPtr, "Key");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr);
				SymbolStore.Key.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr, "_name");
				SymbolStore.Key.NativeFieldInfoPtr__parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr, "_parent");
				SymbolStore.Key.NativeMethodInfoPtr__ctor_Public_Void_Name_ParentSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr, 100664262);
				SymbolStore.Key.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Key_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr, 100664263);
				SymbolStore.Key.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr, 100664264);
				SymbolStore.Key.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr, 100664265);
			}

			// Token: 0x060006FB RID: 1787 RVA: 0x00002218 File Offset: 0x00000418
			public Key(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006FC RID: 1788 RVA: 0x0002AFA3 File Offset: 0x000291A3
			public Key()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymbolStore.Key>.NativeClassPtr))
			{
			}

			// Token: 0x170001AA RID: 426
			// (get) Token: 0x060006FD RID: 1789 RVA: 0x0002AFB8 File Offset: 0x000291B8
			// (set) Token: 0x060006FE RID: 1790 RVA: 0x0002AFEC File Offset: 0x000291EC
			public unsafe Name _name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolStore.Key.NativeFieldInfoPtr__name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolStore.Key.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AB RID: 427
			// (get) Token: 0x060006FF RID: 1791 RVA: 0x0002B014 File Offset: 0x00029214
			// (set) Token: 0x06000700 RID: 1792 RVA: 0x0002B048 File Offset: 0x00029248
			public unsafe ParentSymbol _parent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolStore.Key.NativeFieldInfoPtr__parent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParentSymbol>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymbolStore.Key.NativeFieldInfoPtr__parent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400082D RID: 2093
			private static readonly IntPtr NativeFieldInfoPtr__name;

			// Token: 0x0400082E RID: 2094
			private static readonly IntPtr NativeFieldInfoPtr__parent;

			// Token: 0x0400082F RID: 2095
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Name_ParentSymbol_0;

			// Token: 0x04000830 RID: 2096
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Key_0;

			// Token: 0x04000831 RID: 2097
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x04000832 RID: 2098
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
		}
	}
}
