using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Namotion.Reflection;
using NJsonSchema.Generation;

namespace NJsonSchema.Infrastructure
{
	// Token: 0x02000040 RID: 64
	public static class TypeExtensions : Object
	{
		// Token: 0x060002AE RID: 686 RVA: 0x0000E734 File Offset: 0x0000C934
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1072981, RefRangeEnd = 1072982, XrefRangeStart = 1072922, XrefRangeEnd = 1072981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetName(this ContextualAccessorInfo accessorInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_GetName_Internal_Static_String_ContextualAccessorInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000E788 File Offset: 0x0000C988
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1072989, RefRangeEnd = 1072990, XrefRangeStart = 1072982, XrefRangeEnd = 1072989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNameWithoutCache(ContextualAccessorInfo accessorInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_GetNameWithoutCache_Private_Static_String_ContextualAccessorInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000E7DC File Offset: 0x0000C9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072990, XrefRangeEnd = 1073009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDescription(this CachedType type, IXmlDocsSettings xmlDocsSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xmlDocsSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_GetDescription_Public_Static_String_CachedType_IXmlDocsSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000E848 File Offset: 0x0000CA48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1073024, RefRangeEnd = 1073025, XrefRangeStart = 1073009, XrefRangeEnd = 1073024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDescription(this ContextualAccessorInfo accessorInfo, IXmlDocsSettings xmlDocsSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xmlDocsSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_GetDescription_Public_Static_String_ContextualAccessorInfo_IXmlDocsSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000E8B4 File Offset: 0x0000CAB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1073307, RefRangeEnd = 1073310, XrefRangeStart = 1073025, XrefRangeEnd = 1073307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDescription(IEnumerable<Attribute> attributes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_GetDescription_Private_Static_String_IEnumerable_1_Attribute_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000E908 File Offset: 0x0000CB08
		// Note: this type is marked as 'beforefieldinit'.
		static TypeExtensions()
		{
			Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Infrastructure", "TypeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr);
			TypeExtensions.NativeFieldInfoPtr__namesLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, "_namesLock");
			TypeExtensions.NativeFieldInfoPtr__names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, "_names");
			TypeExtensions.NativeMethodInfoPtr_GetName_Internal_Static_String_ContextualAccessorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663587);
			TypeExtensions.NativeMethodInfoPtr_GetNameWithoutCache_Private_Static_String_ContextualAccessorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663588);
			TypeExtensions.NativeMethodInfoPtr_GetDescription_Public_Static_String_CachedType_IXmlDocsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663589);
			TypeExtensions.NativeMethodInfoPtr_GetDescription_Public_Static_String_ContextualAccessorInfo_IXmlDocsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663590);
			TypeExtensions.NativeMethodInfoPtr_GetDescription_Private_Static_String_IEnumerable_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663591);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00002344 File Offset: 0x00000544
		public TypeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000E9C4 File Offset: 0x0000CBC4
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0000E9EF File Offset: 0x0000CBEF
		public unsafe static ReaderWriterLockSlim _namesLock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeExtensions.NativeFieldInfoPtr__namesLock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReaderWriterLockSlim>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeExtensions.NativeFieldInfoPtr__namesLock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000EA04 File Offset: 0x0000CC04
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000EA2F File Offset: 0x0000CC2F
		public unsafe static Dictionary<ContextualMemberInfo, string> _names
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeExtensions.NativeFieldInfoPtr__names, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ContextualMemberInfo, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeExtensions.NativeFieldInfoPtr__names, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeFieldInfoPtr__namesLock;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeFieldInfoPtr__names;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Internal_Static_String_ContextualAccessorInfo_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_GetNameWithoutCache_Private_Static_String_ContextualAccessorInfo_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_GetDescription_Public_Static_String_CachedType_IXmlDocsSettings_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_GetDescription_Public_Static_String_ContextualAccessorInfo_IXmlDocsSettings_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_GetDescription_Private_Static_String_IEnumerable_1_Attribute_0;

		// Token: 0x02000041 RID: 65
		[ObfuscatedName("NJsonSchema.Infrastructure.TypeExtensions/<>o__7")]
		public static class __o__7 : Object
		{
			// Token: 0x060002B9 RID: 697 RVA: 0x0000EA44 File Offset: 0x0000CC44
			// Note: this type is marked as 'beforefieldinit'.
			static __o__7()
			{
				Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, "<>o__7");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr);
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__0");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__1");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__2");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__3");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__4");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__5");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__6");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__7");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__8");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__9");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__10");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__11");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__12");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__13");
				TypeExtensions.__o__7.NativeFieldInfoPtr___p__14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeExtensions.__o__7>.NativeClassPtr, "<>p__14");
			}

			// Token: 0x060002BA RID: 698 RVA: 0x00002344 File Offset: 0x00000544
			public __o__7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x060002BB RID: 699 RVA: 0x0000EB9C File Offset: 0x0000CD9C
			// (set) Token: 0x060002BC RID: 700 RVA: 0x0000EBC7 File Offset: 0x0000CDC7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x060002BD RID: 701 RVA: 0x0000EBDC File Offset: 0x0000CDDC
			// (set) Token: 0x060002BE RID: 702 RVA: 0x0000EC07 File Offset: 0x0000CE07
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x060002BF RID: 703 RVA: 0x0000EC1C File Offset: 0x0000CE1C
			// (set) Token: 0x060002C0 RID: 704 RVA: 0x0000EC47 File Offset: 0x0000CE47
			public unsafe static CallSite<Func<CallSite, Type, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000EC5C File Offset: 0x0000CE5C
			// (set) Token: 0x060002C2 RID: 706 RVA: 0x0000EC87 File Offset: 0x0000CE87
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000EC9C File Offset: 0x0000CE9C
			// (set) Token: 0x060002C4 RID: 708 RVA: 0x0000ECC7 File Offset: 0x0000CEC7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000ECDC File Offset: 0x0000CEDC
			// (set) Token: 0x060002C6 RID: 710 RVA: 0x0000ED07 File Offset: 0x0000CF07
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000ED1C File Offset: 0x0000CF1C
			// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000ED47 File Offset: 0x0000CF47
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000ED5C File Offset: 0x0000CF5C
			// (set) Token: 0x060002CA RID: 714 RVA: 0x0000ED87 File Offset: 0x0000CF87
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x060002CB RID: 715 RVA: 0x0000ED9C File Offset: 0x0000CF9C
			// (set) Token: 0x060002CC RID: 716 RVA: 0x0000EDC7 File Offset: 0x0000CFC7
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x060002CD RID: 717 RVA: 0x0000EDDC File Offset: 0x0000CFDC
			// (set) Token: 0x060002CE RID: 718 RVA: 0x0000EE07 File Offset: 0x0000D007
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x060002CF RID: 719 RVA: 0x0000EE1C File Offset: 0x0000D01C
			// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000EE47 File Offset: 0x0000D047
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000EE5C File Offset: 0x0000D05C
			// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000EE87 File Offset: 0x0000D087
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000EE9C File Offset: 0x0000D09C
			// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000EEC7 File Offset: 0x0000D0C7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000EEDC File Offset: 0x0000D0DC
			// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000EF07 File Offset: 0x0000D107
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000EF1C File Offset: 0x0000D11C
			// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000EF47 File Offset: 0x0000D147
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeExtensions.__o__7.NativeFieldInfoPtr___p__14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001CD RID: 461
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040001CE RID: 462
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040001CF RID: 463
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040001D0 RID: 464
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x040001D1 RID: 465
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x040001D2 RID: 466
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x040001D3 RID: 467
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x040001D4 RID: 468
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x040001D5 RID: 469
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x040001D6 RID: 470
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x040001D7 RID: 471
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x040001D8 RID: 472
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x040001D9 RID: 473
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x040001DA RID: 474
			private static readonly IntPtr NativeFieldInfoPtr___p__13;

			// Token: 0x040001DB RID: 475
			private static readonly IntPtr NativeFieldInfoPtr___p__14;
		}
	}
}
