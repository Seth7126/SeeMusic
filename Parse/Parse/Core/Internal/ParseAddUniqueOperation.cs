using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;

namespace Parse.Core.Internal
{
	// Token: 0x0200013A RID: 314
	public class ParseAddUniqueOperation : Object
	{
		// Token: 0x06000BB2 RID: 2994 RVA: 0x0003D36C File Offset: 0x0003B56C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1026871, RefRangeEnd = 1026872, XrefRangeStart = 1026856, XrefRangeEnd = 1026871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseAddUniqueOperation(IEnumerable<Object> objects)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAddUniqueOperation.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0003D3D0 File Offset: 0x0003B5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026872, XrefRangeEnd = 1026897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAddUniqueOperation.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0003D428 File Offset: 0x0003B628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026897, XrefRangeEnd = 1026917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IParseFieldOperation MergeWithPrevious(IParseFieldOperation previous)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(previous);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAddUniqueOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFieldOperation>(intPtr3) : null;
			}
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0003D498 File Offset: 0x0003B698
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1026989, RefRangeEnd = 1026990, XrefRangeStart = 1026917, XrefRangeEnd = 1026989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Apply(Object oldValue, string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAddUniqueOperation.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0003D520 File Offset: 0x0003B720
		public unsafe IEnumerable<Object> Objects
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAddUniqueOperation.NativeMethodInfoPtr_get_Objects_Public_get_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0003D578 File Offset: 0x0003B778
		// Note: this type is marked as 'beforefieldinit'.
		static ParseAddUniqueOperation()
		{
			Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseAddUniqueOperation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr);
			ParseAddUniqueOperation.NativeFieldInfoPtr_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr, "objects");
			ParseAddUniqueOperation.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr, 100664704);
			ParseAddUniqueOperation.NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr, 100664705);
			ParseAddUniqueOperation.NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr, 100664706);
			ParseAddUniqueOperation.NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr, 100664707);
			ParseAddUniqueOperation.NativeMethodInfoPtr_get_Objects_Public_get_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr, 100664708);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00002409 File Offset: 0x00000609
		public ParseAddUniqueOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0003D620 File Offset: 0x0003B820
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x0003D654 File Offset: 0x0003B854
		public unsafe ReadOnlyCollection<Object> objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAddUniqueOperation.NativeFieldInfoPtr_objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAddUniqueOperation.NativeFieldInfoPtr_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007E9 RID: 2025
		private static readonly IntPtr NativeFieldInfoPtr_objects;

		// Token: 0x040007EA RID: 2026
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Object_0;

		// Token: 0x040007EB RID: 2027
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Virtual_Final_New_Object_0;

		// Token: 0x040007EC RID: 2028
		private static readonly IntPtr NativeMethodInfoPtr_MergeWithPrevious_Public_Virtual_Final_New_IParseFieldOperation_IParseFieldOperation_0;

		// Token: 0x040007ED RID: 2029
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Public_Virtual_Final_New_Object_Object_String_0;

		// Token: 0x040007EE RID: 2030
		private static readonly IntPtr NativeMethodInfoPtr_get_Objects_Public_get_IEnumerable_1_Object_0;

		// Token: 0x0200013B RID: 315
		[ObfuscatedName("Parse.Core.Internal.ParseAddUniqueOperation/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique : Object
		{
			// Token: 0x06000BBB RID: 3003 RVA: 0x0003D67C File Offset: 0x0003B87C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BBC RID: 3004 RVA: 0x0003D6C8 File Offset: 0x0003B8C8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique()
			{
				Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique>.NativeClassPtr);
				ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique.NativeFieldInfoPtr_comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique>.NativeClassPtr, "comparer");
				ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique>.NativeClassPtr, 100664709);
			}

			// Token: 0x06000BBD RID: 3005 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000321 RID: 801
			// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0003D71C File Offset: 0x0003B91C
			// (set) Token: 0x06000BBF RID: 3007 RVA: 0x0003D750 File Offset: 0x0003B950
			public unsafe IEqualityComparer<Object> comparer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique.NativeFieldInfoPtr_comparer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique.NativeFieldInfoPtr_comparer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007EF RID: 2031
			private static readonly IntPtr NativeFieldInfoPtr_comparer;

			// Token: 0x040007F0 RID: 2032
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200013C RID: 316
		[ObfuscatedName("Parse.Core.Internal.ParseAddUniqueOperation/<>c__DisplayClass4_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObobObUnique : Object
		{
			// Token: 0x06000BC0 RID: 3008 RVA: 0x0003D778 File Offset: 0x0003B978
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObobObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BC1 RID: 3009 RVA: 0x0003D7C4 File Offset: 0x0003B9C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1026851, XrefRangeEnd = 1026856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Apply_b__0(Object listObj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(listObj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeMethodInfoPtr__Apply_b__0_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000BC2 RID: 3010 RVA: 0x0003D82C File Offset: 0x0003BA2C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObobObUnique()
			{
				Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseAddUniqueOperation>.NativeClassPtr, "<>c__DisplayClass4_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique>.NativeClassPtr);
				ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeFieldInfoPtr_objToAdd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique>.NativeClassPtr, "objToAdd");
				ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique>.NativeClassPtr, "CS$<>8__locals1");
				ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique>.NativeClassPtr, 100664710);
				ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeMethodInfoPtr__Apply_b__0_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique>.NativeClassPtr, 100664711);
			}

			// Token: 0x06000BC3 RID: 3011 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObobObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000322 RID: 802
			// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x0003D8A8 File Offset: 0x0003BAA8
			// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x0003D8DC File Offset: 0x0003BADC
			public unsafe Object objToAdd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeFieldInfoPtr_objToAdd);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeFieldInfoPtr_objToAdd), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000323 RID: 803
			// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x0003D904 File Offset: 0x0003BB04
			// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x0003D938 File Offset: 0x0003BB38
			public unsafe ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique field_Public_ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAddUniqueOperation.ObjectCompilerGeneratedNPrivateSealedObobObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007F1 RID: 2033
			private static readonly IntPtr NativeFieldInfoPtr_objToAdd;

			// Token: 0x040007F2 RID: 2034
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedIE1ObcoUnique_0;

			// Token: 0x040007F3 RID: 2035
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040007F4 RID: 2036
			private static readonly IntPtr NativeMethodInfoPtr__Apply_b__0_Internal_Boolean_Object_0;
		}
	}
}
